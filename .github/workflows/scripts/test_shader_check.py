import os
import shutil
import signal
import struct
import unittest
from unittest.mock import patch

from shader_check import isolated, programs, spirv_module, target_config, validate


def xnb(*stages):
	# Only the XNB header and XNA shader records are relevant to the extractor.
	data = bytearray(b"XNBw\x05\x01" + bytes(4))
	for technique, shader_pass, code in stages:
		data += struct.pack("<6I", technique, shader_pass, 0, 0, 0, len(code)) + code
	struct.pack_into("<I", data, 6, len(data))
	return bytes(data)


class ShaderCheckTests(unittest.TestCase):
	def test_matches_technique_pass_and_stage_even_when_records_are_reversed(self):
		source = """
			// compile ps_2_0 Ignored();
			technique A {
				pass First { VertexShader = compile vs_2_0 V(); PixelShader = compile ps_3_0 P(); }
				pass Second { PixelShader = compile ps_3_0 Q(); }
			}
			technique B { pass Third { PixelShader = compile ps_3_0 P(); } }
		"""
		vs = struct.pack("<2I", 0xfffe0200, 0xffff)
		ps = struct.pack("<2I", 0xffff0300, 0xffff)
		q = struct.pack("<3I", 0xffff0300, 0, 0xffff)
		data = xnb((1, 0, ps), (0, 1, q), (0, 0, ps), (0, 0, vs))
		self.assertEqual(dict(programs(source, data)), {
			("A", "First", "vs_2_0", "V"): vs,
			("A", "First", "ps_3_0", "P"): ps,
			("A", "Second", "ps_3_0", "Q"): q,
			("B", "Third", "ps_3_0", "P"): ps,
		})

	def test_missing_extra_and_corrupt_stages_fail(self):
		source = "technique T { pass P { PixelShader = compile ps_3_0 Main(); } }"
		stage = (0, 0, struct.pack("<2I", 0xffff0300, 0xffff))
		for data in (xnb(), xnb(stage, stage), xnb(stage)[:-1], xnb((0, 1, stage[2]))):
			with self.subTest(data=data), self.assertRaises(ValueError):
				list(programs(source, data))

	def test_worker_failure_does_not_stop_later_conversions(self):
		parent = os.getpid()

		def terminate_worker():
			if os.getpid() != parent:
				signal.raise_signal(signal.SIGTERM)

		with self.assertRaisesRegex(ValueError, "SIGTERM"):
			isolated(terminate_worker)
		with self.assertRaisesRegex(ValueError, "invalid shader"):
			isolated(lambda: int("invalid shader"))
		# More than a pipe buffer must survive a crash in the preceding case.
		data = b"01234567" * 65536
		self.assertEqual(isolated(lambda: data), data)

	def test_supported_profiles_and_native_architectures(self):
		for target, system, arch, directory in (
			("linux-x64", "Linux", "x86_64", "Linux"),
			("linux-arm64", "Linux", "aarch64", "Linux-arm64"),
			("macos-x64", "Darwin", "x86_64", "OSX"),
			("macos-arm64", "Darwin", "arm64", "OSX"),
		):
			with self.subTest(target=target), patch("platform.system", return_value=system), patch("platform.machine", return_value=arch):
				native, profiles = target_config(target)
				self.assertEqual(native, directory)
				self.assertEqual("hlsl" in profiles, target == "linux-x64")
				self.assertTrue({"glsl", "glsles", "glsl120", "spirv", "glspirv"}.issubset(profiles))
				with self.assertRaisesRegex(ValueError, "Expected"):
					target_config("macos-x64" if target == "linux-x64" else "linux-x64")

	def test_spirv_patch_table_is_only_removed_after_function_end(self):
		end = struct.pack("<I", 0x10038)
		module = struct.pack("<5I", 0x07230203, 0x10000, 0, 2, 0) + end
		self.assertEqual(spirv_module(module), module)
		self.assertEqual(spirv_module(module + bytes(287 * 4)), module)
		for bad in (b"", module[:-1], module + bytes(4), module[:-4] + bytes(287 * 4)):
			with self.assertRaises(ValueError):
				spirv_module(bad)

	def test_real_validators_reject_marked_but_invalid_outputs(self):
		# Exercise the installed tools. A recognizable entry point or magic alone is insufficient.
		glslang = shutil.which("glslangValidator") or shutil.which("glslang")
		validate("glsl120", "vs_3_0", b"#version 120\nvoid main(){gl_Position=vec4(0.0);}", glslang, False)
		with self.assertRaisesRegex(ValueError, "exited"):
			validate("glsles", "ps_3_0", b"#version 100\nvoid main(){invalid;}", glslang, False)
		with self.assertRaisesRegex(ValueError, "exited"):
			validate("spirv", "vs_3_0", struct.pack("<6I", 0x07230203, 0x10000, 0, 2, 0, 0x10038), glslang, False)

	def test_metal_translation_checks_stage_and_validates_binary_first(self):
		module = struct.pack("<6I", 0x07230203, 0x10000, 0, 2, 0, 0x10038)
		with patch("shader_check.run_tool", side_effect=[b"", b"fragment Result main0()"]) as run:
			validate("spirv", "ps_3_0", module, None, True)
			self.assertEqual([c.args[0][0] for c in run.call_args_list], ["spirv-val", "spirv-cross"])
		with patch("shader_check.run_tool", side_effect=[b"", b"fragment Result main0()"]):
			with self.assertRaisesRegex(ValueError, "Metal"):
				validate("spirv", "vs_3_0", module, None, True)


if __name__ == "__main__":
	unittest.main()
