"""Convert compiled XNA shaders with the target tML library and validate each output."""

import argparse
import base64
import csv
import ctypes as c
import json
import os
import platform
import re
import resource
import shutil
import signal
import struct
import subprocess
import sys
from pathlib import Path


# The bundled x64 Linux library also has MojoShader's HLSL emitter.
COMMON_PROFILES = ("glsles", "glsl", "glsl120", "spirv", "glspirv")
PLATFORMS = {
	"linux-x64": ("Linux", "x86_64", "Linux"),
	"linux-arm64": ("Linux", "aarch64", "Linux-arm64"),
	"macos-x64": ("Darwin", "x86_64", "OSX"),
	"macos-arm64": ("Darwin", "arm64", "OSX"),
}


def target_config(target):
	system, machine, directory = PLATFORMS[target]
	if (platform.system(), platform.machine()) != (system, machine):
		raise ValueError(f"Expected {system} {machine}, got {platform.system()} {platform.machine()}")
	profiles = COMMON_PROFILES + (("hlsl",) if target == "linux-x64" else ())
	return directory, profiles


def programs(source, data):
	"""Pair compile directives with XNA records by technique, pass and shader model."""
	if (len(data) < 10 or data[:5] != b"XNBw\x05" or data[5] & 0x80
			or struct.unpack_from("<I", data, 6)[0] != len(data)):
		raise ValueError("Expected an uncompressed Windows XNB v5")

	source = re.sub(r"/\*.*?\*/|//[^\r\n]*", "", source, flags=re.S)
	declarations = {}
	tech = shader_pass = -1
	for kind, name, model, entry in re.findall(
		r"\b(technique|pass)\s*(\w*)\s*\{|\bcompile\s+(\w+)\s+(\w+)\s*\(", source, re.I
	):
		if kind.lower() == "technique":
			tech += 1
			tech_name = name or str(tech)
			shader_pass = -1
		elif kind.lower() == "pass":
			shader_pass += 1
			pass_name = name or str(shader_pass)
		else:
			key = (tech, shader_pass, model.lower())
			if tech < 0 or shader_pass < 0 or key in declarations:
				raise ValueError(f"Ambiguous compile directive for {entry} at {key}")
			declarations[key] = (tech_name, pass_name, model.lower(), entry)
	if not declarations:
		raise ValueError("No compile directives found")

	# XNA emits length-prefixed D3D9 token streams, often in reverse source order.
	# Check both the version token and END token before treating a hit as a stage.
	for match in re.finditer(rb"\x00[\x02\x03][\xfe\xff]\xff", data):
		start = match.start()
		if start < 24:
			continue
		tech, shader_pass, size = struct.unpack_from("<II12xI", data, start - 24)
		end = start + size
		if size < 8 or size % 4 or end > len(data) or data[end-4:end] != b"\xff\xff\x00\x00":
			continue
		stage = "vs" if data[start+2] == 0xfe else "ps"
		key = (tech, shader_pass, f"{stage}_{data[start+1]}_0")
		if key not in declarations:
			raise ValueError(f"Unexpected XNB stage {key} at byte {start}")
		yield declarations.pop(key), data[start:end]
	if declarations:
		raise ValueError(f"Missing XNB stages for {list(declarations.values())}")


class ParseData(c.Structure):
	# Prefix of MOJOSHADER_parseData, through output_len.
	_fields_ = [
		("error_count", c.c_int), ("errors", c.POINTER(c.c_char_p)),
		("profile", c.c_char_p), ("output", c.c_void_p), ("output_len", c.c_int),
	]


def load_library(directory):
	if directory.name == "OSX":
		sdl, fna = "libSDL2-2.0.0.dylib", "libFNA3D.0.dylib"
	else:
		sdl, fna = "libSDL2-2.0.so.0", "libFNA3D.so.0"
	c.CDLL(str(directory / sdl), mode=c.RTLD_GLOBAL)
	lib = c.CDLL(str(directory / fna))
	lib.MOJOSHADER_parse.restype = c.POINTER(ParseData)
	lib.MOJOSHADER_parse.argtypes = [
		c.c_char_p, c.c_char_p, c.c_char_p, c.c_uint,
		c.c_void_p, c.c_uint, c.c_void_p, c.c_uint, c.c_void_p, c.c_void_p, c.c_void_p,
	]
	lib.MOJOSHADER_freeParseData.argtypes = [c.POINTER(ParseData)]
	lib.MOJOSHADER_freeParseData.restype = None
	return lib


def convert(lib, profile, code):
	ptr = lib.MOJOSHADER_parse(profile.encode(), None, code, len(code), None, 0, None, 0, None, None, None)
	try:
		result = ptr.contents
		if result.error_count:
			raise ValueError(result.errors[0].decode(errors="replace"))
		if not result.output or result.output_len <= 0:
			raise ValueError("Empty shader output")
		return c.string_at(result.output, result.output_len)
	finally:
		lib.MOJOSHADER_freeParseData(ptr)


def isolated(check, *args):
	"""Isolate only the native emitter. Drain the pipe before waiting for large modules."""
	reader, writer = os.pipe()
	child = os.fork()
	if child == 0:
		os.close(reader)
		signal.alarm(10)
		with os.fdopen(writer, "wb") as stream:
			try:
				stream.write(check(*args))
			except Exception as error:
				stream.write(str(error).encode()[:1024])
				stream.flush()
				os._exit(1)
		os._exit(0)

	os.close(writer)
	with os.fdopen(reader, "rb") as stream:
		output = stream.read()
	_, status = os.waitpid(child, 0)
	if os.WIFSIGNALED(status):
		raise ValueError(signal.Signals(os.WTERMSIG(status)).name)
	if status:
		raise ValueError(output.decode(errors="replace") or f"Worker exited with {os.waitstatus_to_exitcode(status)}")
	return output


def spirv_module(output):
	# tML's MojoShader appends a SpirvPatchTable (287 uint32 words) for linking.
	# Strip only this known layout after OpFunctionEnd. Fail closed on format changes.
	end = struct.pack("<I", (1 << 16) | 56)
	if len(output) % 4 or not output.startswith(b"\x03\x02\x23\x07"):
		raise ValueError("Invalid SPIR-V header or word alignment")
	module = output[:-(287 * 4)]
	if module.endswith(end):
		return module
	if output.endswith(end):
		return output
	raise ValueError("Invalid SPIR-V end or unknown MojoShader patch table")


def run_tool(command, data):
	try:
		result = subprocess.run(command, input=data, capture_output=True, timeout=15)
	except subprocess.TimeoutExpired as error:
		raise ValueError(f"{command[0]} timed out") from error
	if result.returncode:
		details = (result.stderr + result.stdout).decode(errors="replace").strip()
		raise ValueError(f"{command[0]} exited {result.returncode}: {' | '.join(details[:1024].splitlines())}")
	return result.stdout


def validate(profile, model, output, glslang, metal):
	stage = "vert" if model.startswith("vs_") else "frag"
	if profile in ("spirv", "glspirv"):
		module = spirv_module(output)
		run_tool(["spirv-val", "-"], module)
		if metal and profile == "spirv":
			msl = run_tool(["spirv-cross", "-", "--msl"], module)
			entry = b"vertex" if stage == "vert" else b"fragment"
			if not re.search(rb"\b" + entry + rb"\s+\w+\s+\w+\s*\(", msl):
				raise ValueError("Missing Metal entry point")
		return

	command = [glslang, "--stdin", "-S", stage]
	if profile == "hlsl":
		if not re.search(rb"\bmain\s*\(", output):
			raise ValueError("Missing HLSL main function")
		command += ["-D", "-e", "main", "-V", "-o", os.devnull]
	elif not re.search(rb"\bvoid\s+main\s*\(", output):
		raise ValueError("Missing GLSL main function")
	run_tool(command, output)


def main():
	parser = argparse.ArgumentParser(description=__doc__)
	parser.add_argument("inputs", type=Path)
	parser.add_argument("target", type=str.lower, choices=PLATFORMS)
	parser.add_argument("report", type=Path)
	args = parser.parse_args()
	directory, profiles = target_config(args.target)
	metal = directory == "OSX"
	glslang = shutil.which("glslangValidator") or shutil.which("glslang")
	if not glslang or not shutil.which("spirv-val") or (metal and not shutil.which("spirv-cross")):
		parser.error("Require glslangValidator or glslang, spirv-val and (on macOS) spirv-cross")
	resource.setrlimit(resource.RLIMIT_CORE, (0, 0))
	lib = load_library(args.inputs / directory)
	effects = json.loads((args.inputs / "effects.json").read_text(encoding="utf-8"))
	print(f"Profiles: {', '.join(profiles)}. Metal translation: {metal}", flush=True)
	print(f"{args.target} FNA3D {lib.FNA3D_LinkedVersion()}, {len(effects)} effects", flush=True)
	checks = failures = 0
	with args.report.open("w", encoding="utf-8", newline="") as report:
		rows = csv.writer(report)
		rows.writerow(["File", "Technique", "Pass", "Model", "Entry", "Profile", "Result"])
		for effect in effects:
			path = effect["path"]
			try:
				stages = list(programs(effect["source"], base64.b64decode(effect["xnb"], validate=True)))
			except ValueError as error:
				failures += 1
				rows.writerow([path, "", "", "", "", "", str(error)])
				print(f"{path}: {error}", file=sys.stderr)
				continue
			for stage, code in stages:
				for profile in profiles:
					checks += 1
					error = ""
					try:
						output = isolated(convert, lib, profile, code)
						validate(profile, stage[2], output, glslang, metal)
					except ValueError as failure:
						error = str(failure) or "Unknown conversion failure"
					rows.writerow([path, *stage, profile, error or "PASS"])
					if error:
						failures += 1
						print(f"{path} {'/'.join(stage)} {profile}: {error}", file=sys.stderr)
			report.flush()
	print(f"{args.target}: {checks} conversions, {failures} failures")
	return 1 if failures or not checks else 0


if __name__ == "__main__":
	sys.exit(main())
