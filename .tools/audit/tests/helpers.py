import tempfile
import unittest
from pathlib import Path

from rules.collect import PROJECT


class FakeProject(unittest.TestCase):
    def setUp(self) -> None:
        self.directory = tempfile.TemporaryDirectory()
        self.addCleanup(self.directory.cleanup)
        self.root = Path(self.directory.name)
        (self.root / PROJECT).mkdir(parents=True)

    def write(self, name: str, text: str = "") -> Path:
        path = self.root / PROJECT / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8")
        return path

    def rules_of(self, violations: list) -> list[str]:
        return [violation.rule for violation in violations]


def method(name: str, body_lines: int = 1) -> str:
    body = "".join("        Run();\n" for _ in range(body_lines))
    return f"    void {name}()\n    {{\n{body}    }}\n"


def class_with(*members: str) -> str:
    return "class Fake\n{\n" + "".join(members) + "}\n"
