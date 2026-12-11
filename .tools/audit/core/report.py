from pathlib import Path

from .project import Violation
from .rules import (
    check_comments,
    check_files,
    check_folders,
    check_metas,
    check_packed,
    list_packed,
    check_references,
)

PACKED_OPTION = "--tassees"


def audit(root: Path) -> list[Violation]:
    found = (
        check_files(root)
        + check_comments(root)
        + check_folders(root)
        + check_metas(root)
        + check_packed(root)
        + check_references(root)
    )
    return sorted(found)


def print_violations(found: list[Violation], label: str) -> None:
    for violation in found:
        print(f"{violation.path}:{violation.line}: {violation.rule}")
    print(f"{len(found)} {label}")


def main(arguments: list[str]) -> int:
    packed = PACKED_OPTION in arguments
    paths = [argument for argument in arguments if argument != PACKED_OPTION]
    root = Path(paths[0]) if paths else Path(__file__).resolve().parents[3]
    if packed:
        print_violations(sorted(list_packed(root)), "définition(s) tassée(s)")
        return 0
    found = audit(root)
    print_violations(found, "dépassement(s)")
    return 1 if found else 0
