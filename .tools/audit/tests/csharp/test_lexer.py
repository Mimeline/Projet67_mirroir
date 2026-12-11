import unittest

from core import strip


class LexerTest(unittest.TestCase):
    def test_line_comment_is_reported_and_removed(self) -> None:
        code, lines = strip("int a;\n// note\nint b;\n")
        self.assertEqual(lines, [2])
        self.assertNotIn("note", code)

    def test_block_comment_reports_each_line(self) -> None:
        _, comment_lines = strip("/* a\nb */\nint c;")
        self.assertEqual(comment_lines, list(range(1, 3)))

    def test_slashes_in_string_are_not_comments(self) -> None:
        code, lines = strip('var url = "http://x/{";\n')
        self.assertEqual(lines, [])
        self.assertNotIn("{", code)

    def test_verbatim_string_and_char_braces_are_blanked(self) -> None:
        code, _ = strip('var a = @"x ""{"" y"; var b = \'{\'; var c = \'\\\'\';')
        self.assertNotIn("{", code)
        self.assertEqual(code.count("\n"), 0)

    def test_preprocessor_lines_are_blanked(self) -> None:
        code, _ = strip("#if UNITY_EDITOR\nint a;\n#endif\n")
        self.assertNotIn("#", code)
