from pathlib import Path

AUDIT_ROOT = Path(__file__).resolve().parents[2]


def python_files() -> list[Path]:
    return sorted(path for path in AUDIT_ROOT.rglob("*.py") if "__pycache__" not in path.parts)


def python_folders() -> list[Path]:
    return sorted({path.parent for path in python_files()})
