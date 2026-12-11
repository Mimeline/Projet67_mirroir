from pathlib import Path

PROJECT = Path("Assets/_Project")
ASSEMBLY_ROOT = PROJECT / "Runtime"


def project_of(root: Path) -> Path:
    return root / PROJECT


def source_files(root: Path) -> list[Path]:
    return sorted(project_of(root).rglob("*.cs"))


def relative(root: Path, path: Path) -> str:
    return path.relative_to(root).as_posix()


def read(path: Path) -> str:
    return path.read_text(encoding="utf-8-sig")
