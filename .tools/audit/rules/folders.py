from pathlib import Path

from rules.collect import ASSEMBLY_ROOT, Violation, project_of, relative

MAX_ELEMENTS = 5


def has_code(folder: Path) -> bool:
    return any(folder.rglob("*.cs"))


def code_folders(root: Path) -> list[Path]:
    project = project_of(root)
    inside = [path for path in project.rglob("*") if path.is_dir() and has_code(path)]
    return sorted([project, *inside]) if has_code(project) else []


def elements_of(folder: Path) -> list[str]:
    return sorted(
        entry.name
        for entry in folder.iterdir()
        if (entry.is_file() and entry.suffix == ".cs") or (entry.is_dir() and has_code(entry))
    )


def check_folders(root: Path) -> list[Violation]:
    found = []
    for folder in code_folders(root):
        name = relative(root, folder)
        elements = elements_of(folder)
        if folder != root / ASSEMBLY_ROOT and len(elements) > MAX_ELEMENTS:
            found.append(Violation(name, 1, f"{len(elements)} éléments de code (maximum {MAX_ELEMENTS}) : {', '.join(elements)}"))
        if not (folder / "README.md").is_file():
            found.append(Violation(name, 1, "README.md absent"))
    return found
