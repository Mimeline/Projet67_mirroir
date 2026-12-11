import unittest

from csharp.functions import find_functions
from csharp.lexer import strip


def labels(source: str) -> list[str]:
    return [function.label for function in find_functions(strip(source)[0])]


class FunctionsTest(unittest.TestCase):
    def test_method_and_constructor_are_counted(self) -> None:
        found = labels("class A\n{\n    public A(int x)\n    {\n    }\n    void B()\n    {\n    }\n}\n")
        self.assertEqual(len(found), 2)

    def test_types_control_blocks_and_initializers_are_not_functions(self) -> None:
        source = (
            "namespace N\n{\nclass A\n{\n    int[] v = new int[] { 1 };\n    void B()\n    {\n"
            "        if (x) { y(); }\n        foreach (var a in b) { }\n"
            "        var c = new C { D = 1 };\n        var e = f switch { 1 => 2, _ => 3 };\n    }\n}\n}\n"
        )
        self.assertEqual(len(labels(source)), 1)

    def test_accessors_with_body_count_but_auto_properties_do_not(self) -> None:
        source = "class A\n{\n    int P { get; set; }\n    int Q { get { return 1; } }\n}\n"
        self.assertEqual(labels(source), ["get"])

    def test_expression_bodied_members_count(self) -> None:
        source = "class A\n{\n    int P => 3;\n    int M(int x) => x + 1;\n    int f = 4;\n}\n"
        self.assertEqual(len(labels(source)), 2)

    def test_local_function_and_multiline_lambda_count(self) -> None:
        source = (
            "class A\n{\n    void B()\n    {\n        int Local() { return 1; }\n"
            "        Call(x =>\n        {\n            Run();\n        });\n        Call(y => y);\n    }\n}\n"
        )
        self.assertEqual(len(labels(source)), 3)

    def test_length_runs_from_header_to_closing_brace(self) -> None:
        source = "class A\n{\n    [Attr]\n    void B()\n    {\n        Run();\n    }\n}\n"
        function = find_functions(strip(source)[0])[0]
        self.assertEqual((function.start, function.end), (4, 7))
