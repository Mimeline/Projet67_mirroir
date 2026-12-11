import unittest

from core import find_groups, strip


class GroupsTest(unittest.TestCase):
    def kinds(self, source: str) -> list[str]:
        return [group.kind for group in find_groups(strip(source)[0])]

    def test_call_with_three_arguments_is_packed_and_two_is_not(self) -> None:
        self.assertEqual(self.kinds("Run(a, b, c);\n"), ["call"])
        self.assertEqual(self.kinds("Run(a, b);\n"), [])
        self.assertEqual(self.kinds("void Run(int a, int b, int c)\n"), ["call"])

    def test_collection_of_two_elements_is_packed_and_one_is_not(self) -> None:
        self.assertEqual(self.kinds("var v = new[] { 1, 2 };\n"), ["collection"])
        self.assertEqual(self.kinds("var v = new[] { 1 };\n"), [])

    def test_tuple_of_two_is_packed_but_not_a_lambda_or_a_condition(self) -> None:
        self.assertEqual(self.kinds("return (a, b);\n"), ["tuple"])
        self.assertEqual(self.kinds("Run((a, b) => a);\n"), [])
        self.assertEqual(self.kinds("if (a && b) { }\n"), [])

    def test_group_spread_over_lines_is_not_packed(self) -> None:
        self.assertEqual(self.kinds("Run(\n    a,\n    b,\n    c);\n"), [])
        self.assertEqual(self.kinds("Dictionary<string, int> d = null;\nRun(x, \"a, b, c\");\n"), [])
