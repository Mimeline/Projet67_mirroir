from rules.files import check_files
from tests.helpers import FakeProject, class_with, method


class FilesTest(FakeProject):
    def test_clean_file_passes(self) -> None:
        self.write("Runtime/A.cs", class_with(method("One")))
        self.assertEqual(check_files(self.root), [])

    def test_file_over_200_lines_fails(self) -> None:
        self.write("Runtime/A.cs", class_with(method("One", 200)))
        self.assertTrue(any("lignes (maximum 200)" in rule for rule in self.rules_of(check_files(self.root))))

    def test_file_of_200_lines_passes(self) -> None:
        text = class_with(*["    int field;\n"] * 197)
        self.assertEqual(len(text.splitlines()), 200)
        self.write("Runtime/A.cs", text)
        self.assertEqual(check_files(self.root), [])

    def test_six_functions_fail_and_five_pass(self) -> None:
        names = ["A", "B", "C", "D", "E"]
        self.write("Runtime/Five.cs", class_with(*[method(name) for name in names]))
        self.write("Runtime/Six.cs", class_with(*[method(name) for name in names + ["F"]]))
        found = check_files(self.root)
        self.assertEqual([violation.path for violation in found], ["Assets/_Project/Runtime/Six.cs"])
        self.assertIn("6 fonctions", found[0].rule)

    def test_function_over_50_lines_fails_with_its_line(self) -> None:
        self.write("Runtime/A.cs", class_with(method("Long", 49)))
        found = check_files(self.root)
        self.assertEqual(len(found), 1)
        self.assertEqual(found[0].line, 3)
        self.assertIn("fonction de 52 lignes", found[0].rule)

    def test_function_of_50_lines_passes(self) -> None:
        self.write("Runtime/A.cs", class_with(method("Edge", 47)))
        self.assertEqual(check_files(self.root), [])
