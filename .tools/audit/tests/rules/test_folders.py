from rules.folders import check_folders
from tests.helpers import FakeProject


class FoldersTest(FakeProject):
    def setUp(self) -> None:
        super().setUp()
        self.write("README.md")
        self.write("Runtime/README.md")

    def fill(self, folder: str, count: int) -> None:
        self.write(f"{folder}/README.md")
        for number in range(count):
            self.write(f"{folder}/F{number}.cs", "class F { }\n")

    def test_five_elements_pass_and_six_fail(self) -> None:
        self.fill("Runtime/Five", 5)
        self.fill("Runtime/Six", 6)
        found = check_folders(self.root)
        self.assertEqual([violation.path for violation in found], ["Assets/_Project/Runtime/Six"])

    def test_subfolder_with_code_counts_as_element(self) -> None:
        self.fill("Runtime/Mod", 5)
        self.fill("Runtime/Mod/Sub", 1)
        self.assertEqual(len(check_folders(self.root)), 1)

    def test_assembly_root_is_exempt_from_the_limit(self) -> None:
        self.fill("Runtime", 8)
        self.assertEqual(check_folders(self.root), [])

    def test_editor_root_is_not_exempt(self) -> None:
        self.fill("Editor", 6)
        self.assertEqual(len(check_folders(self.root)), 1)

    def test_missing_readme_fails(self) -> None:
        self.write("Runtime/Mod/A.cs", "class A { }\n")
        found = check_folders(self.root)
        self.assertEqual([violation.rule for violation in found], ["README.md absent"])

    def test_meta_and_readme_are_not_elements(self) -> None:
        self.fill("Runtime/Mod", 5)
        self.write("Runtime/Mod/A.cs.meta")
        self.write("Runtime/Mod/Other.asmdef")
        self.assertEqual(check_folders(self.root), [])
