from rules.metas import check_metas
from tests.helpers import FakeProject


class MetasTest(FakeProject):
    def test_missing_meta_fails(self) -> None:
        self.write("Runtime/A.cs", "class A { }\n")
        self.write("Runtime.meta")
        self.write("Runtime/A.cs.meta").unlink()
        (self.root / "Assets/_Project.meta").write_text("")
        found = check_metas(self.root)
        self.assertEqual([violation.rule for violation in found], [".meta manquant"])
        self.assertEqual(found[0].path, "Assets/_Project/Runtime/A.cs")

    def test_orphan_meta_fails(self) -> None:
        self.write("Gone.cs.meta")
        (self.root / "Assets/_Project.meta").write_text("")
        found = check_metas(self.root)
        self.assertEqual([violation.rule for violation in found], [".meta orphelin"])

    def test_complete_tree_passes(self) -> None:
        (self.root / "Assets/_Project.meta").write_text("")
        self.write("Runtime/A.cs")
        self.write("Runtime/A.cs.meta")
        self.write("Runtime.meta")
        self.assertEqual(check_metas(self.root), [])

    def test_hidden_files_need_no_meta(self) -> None:
        (self.root / "Assets/_Project.meta").write_text("")
        self.write(".hidden")
        self.write("Backup~/x")
        self.assertEqual(check_metas(self.root), [])
