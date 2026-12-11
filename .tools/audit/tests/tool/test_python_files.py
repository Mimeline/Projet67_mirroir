import ast
import io
import tokenize
import unittest

from core import MAX_FUNCTION_LINES, MAX_FUNCTIONS, MAX_LINES, python_packed_lines

from .sources import python_files


class PythonFilesTest(unittest.TestCase):
    def test_no_comment_at_all(self) -> None:
        for path in python_files():
            tokens = tokenize.generate_tokens(io.StringIO(path.read_text(encoding="utf-8")).readline)
            comments = [token.start for token in tokens if token.type == tokenize.COMMENT]
            with self.subTest(path=path):
                self.assertEqual(comments, [])

    def test_files_stay_within_the_size_limits(self) -> None:
        for path in python_files():
            text = path.read_text(encoding="utf-8")
            functions = [node for node in ast.walk(ast.parse(text)) if isinstance(node, ast.FunctionDef)]
            lines = len(text.splitlines())
            with self.subTest(path=path):
                self.assertLessEqual(lines, MAX_LINES)
                self.assertLessEqual(len(functions), MAX_FUNCTIONS)
            for function in functions:
                length = function.end_lineno - function.lineno + 1
                with self.subTest(path=path, function=function.name):
                    self.assertLessEqual(length, MAX_FUNCTION_LINES)

    def test_no_named_lambda(self) -> None:
        for path in python_files():
            for node in ast.walk(ast.parse(path.read_text(encoding="utf-8"))):
                named = isinstance(node, ast.Assign) and isinstance(node.value, ast.Lambda)
                with self.subTest(path=path):
                    self.assertFalse(named)

    def test_no_packed_definition(self) -> None:
        for path in python_files():
            text = path.read_text(encoding="utf-8")
            with self.subTest(path=path):
                self.assertEqual(python_packed_lines(text), [])
