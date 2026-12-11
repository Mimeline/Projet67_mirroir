from core import check_packed
from tests import FakeProject


class PackedTest(FakeProject):
    def test_packed_call_is_reported_with_its_line(self) -> None:
        self.write("Runtime/A.cs", "class A\n{\n    void B()\n    {\n        Run(a, b, c);\n    }\n}\n")
        found = check_packed(self.root)
        self.assertEqual([violation.line for violation in found], [5])
        self.assertIn("3 arguments", found[0].rule)

    def test_one_violation_per_line(self) -> None:
        self.write("Runtime/A.cs", "class A\n{\n    int[] v = new[] { Run(a, b, c), 2 };\n}\n")
        self.assertEqual(len(check_packed(self.root)), 1)

    def test_unfolded_code_passes(self) -> None:
        self.write("Runtime/A.cs", "class A\n{\n    void B()\n    {\n        Run(\n            a,\n            b,\n            c);\n    }\n}\n")
        self.assertEqual(check_packed(self.root), [])
