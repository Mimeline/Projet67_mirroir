from pathlib import Path

from core.project import Violation, project_of, read, relative
from .documents import classes_of, components_of
from .scripts import script_fields

GAME_OBJECT = 1
ANY_OBJECT_TYPES = {"GameObject", "Object", "UnityEngine.Object"}
ASSET_SUFFIXES = {".prefab", ".unity"}


def check_file(root: Path, path: Path, scripts: dict[str, dict[str, str]]) -> list[Violation]:
    text = read(path)
    classes = classes_of(text)
    found = []
    for component in components_of(text):
        declared = scripts.get(component.guid, {})
        for reference in component.references:
            kind = declared.get(reference.field)
            if kind and kind not in ANY_OBJECT_TYPES and classes.get(reference.target) == GAME_OBJECT:
                found.append(Violation(relative(root, path), reference.line, f"champ {reference.field} de type {kind} vise un GameObject"))
    return found


def check_references(root: Path) -> list[Violation]:
    scripts = script_fields(root)
    assets = sorted(path for path in project_of(root).rglob("*") if path.suffix in ASSET_SUFFIXES)
    return [violation for path in assets for violation in check_file(root, path, scripts)]
