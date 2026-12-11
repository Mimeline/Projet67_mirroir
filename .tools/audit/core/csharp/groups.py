import re
from typing import NamedTuple

GENERICS = re.compile(r"(?<=\w)<[\w\s,.<>\[\]?]*>")
CONTROL_WORDS = {"if", "while", "for", "foreach", "switch", "using", "lock", "catch", "fixed", "when", "nameof", "typeof", "sizeof"}
TUPLE_WORDS = {"return", "in", "yield"}
CLOSERS = {")": "(", "}": "{"}
MIN_CALL_ARGUMENTS = 3
MIN_TUPLE_ELEMENTS = 2
MIN_COLLECTION_ELEMENTS = 2


class Group(NamedTuple):
    line: int
    kind: str
    count: int


def blank_generics(line: str) -> str:
    return GENERICS.sub(lambda match: " " * len(match.group()), line)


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


def group_kind(opener: str, before: str, after: str, count: int) -> str:
    if opener == "{":
        return "collection" if count >= MIN_COLLECTION_ELEMENTS else ""
    word = re.search(r"(\w+)$", before)
    if word and word.group(1) in CONTROL_WORDS or after.startswith("=>"):
        return ""
    if (word and word.group(1) not in TUPLE_WORDS) or before.endswith(">"):
        return "call" if count >= MIN_CALL_ARGUMENTS else ""
    return "tuple" if count >= MIN_TUPLE_ELEMENTS else ""


def scan_line(number: int, text: str) -> list[Group]:
    line = blank_generics(text)
    found: list[Group] = []
    stack: list[tuple[str, int]] = []
    for index, ch in enumerate(line):
        if ch in "({":
            stack.append((ch, index))
        elif ch in CLOSERS and stack and stack[-1][0] == CLOSERS[ch]:
            opener, begin = stack.pop()
            inner = line[begin + 1:index]
            if opener == "{" and ";" in inner:
                continue
            kind = group_kind(opener, line[:begin].rstrip(), line[index + 1:].lstrip(), count_elements(inner))
            if kind:
                found.append(Group(number, kind, count_elements(inner)))
    return found


def find_groups(code: str) -> list[Group]:
    return [group for number, text in enumerate(code.splitlines(), 1) for group in scan_line(number, text)]
