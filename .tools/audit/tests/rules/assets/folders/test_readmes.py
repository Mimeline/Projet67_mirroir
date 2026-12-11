from core import check_folders

from . import FolderProject


class ReadmesTest(FolderProject):
    def test_missing_readme_fails(self) -> None:
        self.write("Runtime/Mod/A.cs", "class A { }\n")
        found = check_folders(self.root)
        self.assertEqual([violation.rule for violation in found], ["README.md absent"])

    def test_meta_and_readme_are_not_elements(self) -> None:
        self.fill("Runtime/Mod", 5)
        self.write("Runtime/Mod/A.cs.meta")
        self.write("Runtime/Mod/Other.asmdef")
        self.assertEqual(check_folders(self.root), [])
