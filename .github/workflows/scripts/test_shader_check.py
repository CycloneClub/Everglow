import os
import signal
import struct
import unittest

from shader_check import isolated, programs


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

		self.assertIn("SIGTERM", isolated(terminate_worker))
		self.assertIn("invalid shader", isolated(lambda: int("invalid shader")))
		self.assertEqual(isolated(lambda: None), "")


if __name__ == "__main__":
	unittest.main()
