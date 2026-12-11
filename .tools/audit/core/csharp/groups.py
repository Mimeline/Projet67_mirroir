import re
from typing import NamedTuple

GENERICS = re.compile(r"(?<=\w)<[\w\s,.<>\[\]?]*>")
CONTROL_WORDS = {
    "if",
    "while",
    "for",
    "foreach",
    "switch",
    "using",
    "lock",
    "catch",
    "fixed",
    "when",
    "nameof",
    "typeof",
    "sizeof",
}
TUPLE_WORDS = {
    "return",
    "in",
    "yield",
}
CLOSERS = {
    ")": "(",
    "}": "{",
}
LAMBDA_WORDS = TUPLE_WORDS | {"async"}
ACCESSORS = {
    "get",
    "set",
    "init",
}
MIN_BLOCK_STATEMENTS = 2
MIN_CALL_ARGUMENTS = 3
MIN_TUPLE_ELEMENTS = 2
MIN_COLLECTION_ELEMENTS = 2


class Group(NamedTuple):
    line: int
    kind: str
    count: int


def is_packed_block(inner: str) -> bool:
    statements = [part.split() for part in inner.split(";")[:-1]]
    accessors = all(part and part[-1] in ACCESSORS for part in statements)
    return len(statements) >= MIN_BLOCK_STATEMENTS and not accessors


def count_elements(inner: str) -> int:
    depth = 0
    elements = 0
    pending = False
    for ch in inner:
        if ch in "({[":
            depth += 1
        elif ch in ")}]":
            depth -= 1
        if ch == "," and depth == 0:
            elements += pending
            pending = False
        elif not ch.isspace():
            pending = True
    return elements + pending


def group_kind(
    opener: str,
    before: str,
    after: str,
    inner: str,
) -> str:
    count = count_elements(inner)
    if opener == "{":
        if ";" in inner:
            return "block" if is_packed_block(inner) else ""
        return "collection" if count >= MIN_COLLECTION_ELEMENTS else ""
    word = re.search(r"(\w+)$", before)
    if word and word.group(1) in CONTROL_WORDS:
        return ""
    if after.startswith("=>") and (not word or word.group(1) in LAMBDA_WORDS):
        return ""
    if after.startswith("=>"):
        return "arrow" if count >= MIN_CALL_ARGUMENTS else ""
    if (word and word.group(1) not in TUPLE_WORDS) or before.endswith(">"):
        return "call" if count >= MIN_CALL_ARGUMENTS else ""
    return "tuple" if count >= MIN_TUPLE_ELEMENTS else ""


def scan_line(number: int, text: str) -> list[Group]:
    line = GENERICS.sub(lambda match: " " * len(match.group()), text)
    found: list[Group] = []
    stack: list[tuple[str, int]] = []
    for index, ch in enumerate(line):
        if ch in "({":
            stack.append(
                (
                    ch,
                    index,
                )
            )
        elif ch in CLOSERS and stack and stack[-1][0] == CLOSERS[ch]:
            opener, begin = stack.pop()
            inner = line[begin + 1:index]
            kind = group_kind(
                opener,
                line[:begin].rstrip(),
                line[index + 1:].lstrip(),
                inner,
            )
            if kind:
                found.append(
                    Group(
                        number,
                        kind,
                        inner.count(";") if kind == "block" else count_elements(inner),
                    )
                )
    return found


def find_groups(code: str) -> list[Group]:
    return [group for number, text in enumerate(code.splitlines(), 1) for group in scan_line(number, text)]
