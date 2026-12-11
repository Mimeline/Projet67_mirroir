from tests import FakeProject


class FolderProject(FakeProject):
    def setUp(self) -> None:
        super().setUp()
        self.write("README.md")
        self.write("Runtime/README.md")

    def fill(self, folder: str, count: int) -> None:
        self.write(f"{folder}/README.md")
        for number in range(count):
            self.write(f"{folder}/F{number}.cs", "class F { }\n")
