import io
from contextlib import redirect_stdout

from core import check_packed, list_packed, main
from tests import FakeProject

BLOCK = "class A\n{\n    int B\n    {\n        set { Run(); Save(); Apply(); }\n    }\n}\n"
ARROW = "class A\n{\n    int B(int a, int b, int c) => a;\n}\n"
LAMBDA = "class A\n{\n    void B()\n    {\n        Run((a, b, c) => a);\n    }\n}\n"
AUTO = "class A\n{\n    int B { get; set; }\n    int C { get; private set; }\n}\n"
SINGLE = "class A\n{\n    int B\n    {\n        set { Run(); }\n    }\n}\n"

NOT_PACKED = [
    LAMBDA,
    AUTO,
    SINGLE,
]


class CsharpFormsTest(FakeProject):
    def test_block_of_several_statements_is_listed_only(self) -> None:
        self.write("Runtime/A.cs", BLOCK)
        found = list_packed(self.root)
        self.assertEqual([violation.line for violation in found], [5])
        self.assertIn("bloc de 3 instructions", found[0].rule)
        self.assertEqual(check_packed(self.root), [])

    def test_signature_followed_by_arrow_is_listed_only(self) -> None:
        self.write("Runtime/A.cs", ARROW)
        found = list_packed(self.root)
        self.assertEqual([violation.line for violation in found], [3])
        self.assertIn("3 paramètres", found[0].rule)
        self.assertEqual(check_packed(self.root), [])

    def test_lambda_accessors_and_single_statement_are_not_packed(self) -> None:
        for source in NOT_PACKED:
            self.write("Runtime/A.cs", source)
            with self.subTest(source=source):
                self.assertEqual(list_packed(self.root), [])

    def test_option_lists_the_new_forms_and_audit_ignores_them(self) -> None:
        self.write("Runtime/A.cs", BLOCK)
        output = io.StringIO()
        with redirect_stdout(output):
            code = main(
                [
                    str(self.root),
                    "--tassees",
                ]
            )
        self.assertEqual(code, 0)
        self.assertIn("1 définition(s) tassée(s)", output.getvalue())
