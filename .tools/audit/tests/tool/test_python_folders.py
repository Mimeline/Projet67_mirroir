import ast
import unittest
from pathlib import Path

from core import MAX_ELEMENTS

from .sources import AUDIT_ROOT, python_files, python_folders


def elements_of(folder: Path) -> list[Path]:
    return [entry for entry in folder.iterdir() if entry in python_files() or entry in python_folders()]


def reaches_an_index(path: Path, node: ast.ImportFrom) -> bool:
    base = path.parent if node.level == 0 else path.parents[node.level - 1]
    base = AUDIT_ROOT if node.level == 0 else base
    target = base / (node.module or "").replace(".", "/")
    if "." in (node.module or ""):
        return False
    return (target / "__init__.py").is_file() or (node.level == 1 and target.with_suffix(".py").is_file())


class PythonFoldersTest(unittest.TestCase):
    def test_every_folder_has_a_readme_and_an_index(self) -> None:
        for folder in python_folders():
            self.assertTrue((folder / "README.md").is_file(), folder)
            self.assertTrue((folder / "__init__.py").is_file(), folder)

    def test_folders_hold_five_elements_at_most(self) -> None:
        for folder in python_folders():
            count = len(elements_of(folder))
            with self.subTest(folder=folder):
                self.assertLessEqual(count, MAX_ELEMENTS)

    def test_folders_reach_each_other_through_their_index_only(self) -> None:
        for path in python_files():
            for node in ast.walk(ast.parse(path.read_text(encoding="utf-8"))):
                local = isinstance(node, ast.ImportFrom) and (node.level > 0 or (AUDIT_ROOT / (node.module or "x")).exists())
                if local:
                    self.assertTrue(reaches_an_index(path, node), f"{path}:{node.lineno}")
