from pathlib import Path

from core.project import Violation, project_of, relative


def is_unity_ignored(name: str) -> bool:
    return name.startswith(".") or name.endswith("~")


def assets_of(root: Path) -> list[Path]:
    project = project_of(root)
    return [project] + [
        path
        for path in project.rglob("*")
        if not path.name.endswith(".meta")
        and not any(is_unity_ignored(part) for part in path.relative_to(project).parts)
    ]


def check_metas(root: Path) -> list[Violation]:
    found = []
    for asset in assets_of(root):
        if not Path(str(asset) + ".meta").is_file():
            found.append(
                Violation(
                    relative(root, asset),
                    1,
                    ".meta manquant",
                )
            )
    for meta in project_of(root).rglob("*.meta"):
        if not Path(str(meta)[:-5]).exists():
            found.append(
                Violation(
                    relative(root, meta),
                    1,
                    ".meta orphelin",
                )
            )
    return found
