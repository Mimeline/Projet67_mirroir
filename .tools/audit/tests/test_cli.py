import io
import unittest
from contextlib import redirect_stdout

from report import main
from tests.helpers import FakeProject, class_with, method


class CliTest(FakeProject):
    def run_main(self) -> tuple[int, str]:
        output = io.StringIO()
        with redirect_stdout(output):
            code = main([str(self.root)])
        return code, output.getvalue()

    def test_clean_project_exits_zero(self) -> None:
        self.write("Runtime/A.cs", class_with(method("One")))
        self.write("Runtime/A.cs.meta")
        self.write("Runtime/README.md")
        self.write("Runtime/README.md.meta")
        self.write("README.md")
        self.write("README.md.meta")
        self.write("Runtime.meta")
        (self.root / "Assets/_Project.meta").write_text("")
        code, output = self.run_main()
        self.assertEqual((code, output), (0, "0 dépassement(s)\n"))

    def test_violation_exits_nonzero_with_path_and_line(self) -> None:
        self.write("Runtime/A.cs", "class A\n{\n    int x; // note\n}\n")
        code, output = self.run_main()
        self.assertEqual(code, 1)
        self.assertIn("Assets/_Project/Runtime/A.cs:3: commentaire", output)
