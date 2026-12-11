from core import check_files
from tests import FakeProject, class_with, method


class FunctionLengthTest(FakeProject):
    def test_function_over_50_lines_fails_with_its_line(self) -> None:
        self.write("Runtime/A.cs", class_with(method("Long", 49)))
        found = check_files(self.root)
        self.assertEqual(len(found), 1)
        self.assertEqual(found[0].line, 3)
        self.assertIn("fonction de 52 lignes", found[0].rule)

    def test_function_of_50_lines_passes(self) -> None:
        self.write("Runtime/A.cs", class_with(method("Edge", 47)))
        self.assertEqual(check_files(self.root), [])
