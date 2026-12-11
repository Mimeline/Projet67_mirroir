from pathlib import Path

from core.csharp import find_groups, strip
from core.project import Violation, read, relative, source_files

LABELS = {
    "call": "appel ou signature de {count} arguments sur une ligne",
    "tuple": "tuple de {count} éléments sur une ligne",
    "collection": "collection ou initialiseur de {count} éléments sur une ligne",
    "block": "bloc de {count} instructions sur une ligne",
    "arrow": "signature à corps d'expression de {count} paramètres sur une ligne",
}


def list_packed(root: Path) -> list[Violation]:
    found = []
    for path in source_files(root):
        seen: set[int] = set()
        for group in find_groups(strip(read(path))[0]):
            if group.line not in seen:
                seen.add(group.line)
                message = LABELS[group.kind].format(count=group.count)
                found.append(
                    Violation(
                        relative(root, path),
                        group.line,
                        message,
                    )
                )
    return found


def check_packed(root: Path) -> list[Violation]:
    return list_packed(root)
