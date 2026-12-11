from pathlib import Path

from rules.collect import Violation
from rules.comments import check_comments
from rules.files import check_files
from rules.folders import check_folders
from rules.metas import check_metas


def audit(root: Path) -> list[Violation]:
    found = check_files(root) + check_comments(root) + check_folders(root) + check_metas(root)
    return sorted(found)


def main(arguments: list[str]) -> int:
    root = Path(arguments[0]) if arguments else Path(__file__).resolve().parents[2]
    found = audit(root)
    for violation in found:
        print(f"{violation.path}:{violation.line}: {violation.rule}")
    print(f"{len(found)} dépassement(s)")
    return 1 if found else 0
