from pathlib import Path

from core.csharp import strip
from core.project import Violation, read, relative, source_files

MAX_HEADER_LINES = 3


def header_length(comment_lines: list[int]) -> int:
    length = 0
    while length < len(comment_lines) and comment_lines[length] == length + 1:
        length += 1
    return length


def check_comments(root: Path) -> list[Violation]:
    found = []
    for path in source_files(root):
        lines = strip(read(path))[1]
        header = min(header_length(lines), MAX_HEADER_LINES)
        for line in lines[header:]:
            found.append(
                Violation(
                    relative(root, path),
                    line,
                    "commentaire hors de l'en-tête de 3 lignes",
                )
            )
    return found
