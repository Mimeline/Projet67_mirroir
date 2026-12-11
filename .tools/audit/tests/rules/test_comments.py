from rules.comments import check_comments
from tests.helpers import FakeProject


class CommentsTest(FakeProject):
    def test_three_line_header_passes(self) -> None:
        self.write("Runtime/A.cs", "// a\n// b\n// c\nclass A { }\n")
        self.assertEqual(check_comments(self.root), [])

    def test_fourth_header_line_fails(self) -> None:
        self.write("Runtime/A.cs", "// a\n// b\n// c\n// d\nclass A { }\n")
        self.assertEqual([violation.line for violation in check_comments(self.root)], [4])

    def test_comment_after_code_fails(self) -> None:
        self.write("Runtime/A.cs", "class A\n{\n    int x; // note\n}\n")
        self.assertEqual([violation.line for violation in check_comments(self.root)], [3])

    def test_comment_after_using_is_not_a_header(self) -> None:
        self.write("Runtime/A.cs", "using X;\n// note\nclass A { }\n")
        self.assertEqual([violation.line for violation in check_comments(self.root)], [2])
