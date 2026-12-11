from typing import NamedTuple


class Violation(NamedTuple):
    path: str
    line: int
    rule: str
