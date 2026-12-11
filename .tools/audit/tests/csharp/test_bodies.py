import unittest

from core import find_functions, strip


class BodiesTest(unittest.TestCase):
    def test_length_runs_from_header_to_closing_brace(self) -> None:
        source = "class A\n{\n    [Attr]\n    void B()\n    {\n        Run();\n    }\n}\n"
        function = find_functions(strip(source)[0])[0]
        self.assertEqual(function.start, 4)
        self.assertEqual(function.end, 7)

    def test_expression_member_with_default_parameter_counts(self) -> None:
        source = "class A\n{\n    public int A(int x = 1) => x;\n}\n"
        self.assertEqual(len(find_functions(strip(source)[0])), 1)

    def test_expression_member_with_several_defaults_and_calls_counts(self) -> None:
        source = "class A\n{\n    int B(int x = 1, string y = \"a\", int z = Make(2)) => x;\n}\n"
        self.assertEqual(len(find_functions(strip(source)[0])), 1)

    def test_field_assigned_a_lambda_is_not_a_member(self) -> None:
        source = "class A\n{\n    System.Func<int, int> f = (int x) => x;\n    int g = Make(1);\n}\n"
        self.assertEqual(len(find_functions(strip(source)[0])), 0)
