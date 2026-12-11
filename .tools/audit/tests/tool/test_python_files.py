import ast
import io
import tokenize
import unittest

from .sources import python_files

MAX_LINES = 200
MAX_FUNCTIONS = 5
MAX_FUNCTION_LINES = 50


class PythonFilesTest(unittest.TestCase):
    def test_no_comment_at_all(self) -> None:
        for path in python_files():
            tokens = tokenize.generate_tokens(io.StringIO(path.read_text(encoding="utf-8")).readline)
            self.assertEqual([token.start for token in tokens if token.type == tokenize.COMMENT], [], path)

    def test_files_stay_within_the_size_limits(self) -> None:
        for path in python_files():
            text = path.read_text(encoding="utf-8")
            functions = [node for node in ast.walk(ast.parse(text)) if isinstance(node, ast.FunctionDef)]
            self.assertLessEqual(len(text.splitlines()), MAX_LINES, path)
            self.assertLessEqual(len(functions), MAX_FUNCTIONS, path)
            for function in functions:
                self.assertLessEqual(function.end_lineno - function.lineno + 1, MAX_FUNCTION_LINES, f"{path}:{function.name}")

    def test_no_named_lambda(self) -> None:
        for path in python_files():
            for node in ast.walk(ast.parse(path.read_text(encoding="utf-8"))):
                named = isinstance(node, ast.Assign) and isinstance(node.value, ast.Lambda)
                self.assertFalse(named, f"{path}:{getattr(node, 'lineno', 0)}")
