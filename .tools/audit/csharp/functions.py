import bisect
import re
from typing import NamedTuple

from csharp.blocks import classify, header_start, is_accessor

COMPARISONS = re.compile(r"==|<=|>=|!=")


class Function(NamedTuple):
    label: str
    start: int
    end: int


def expression_end(code: str, start: int) -> int:
    depth = 0
    for index in range(start, len(code)):
        if code[index] in "({[":
            depth += 1
        elif code[index] in ")}]":
            depth -= 1
        elif code[index] == ";" and depth <= 0:
            return index
    return len(code)


def is_expression_body(header: str, top: str) -> bool:
    if "=" in COMPARISONS.sub("", header) or top == "other" and not is_accessor(header):
        return False
    return top == "type" or "(" in header or is_accessor(header)


def find_functions(code: str) -> list[Function]:
    newlines = [index for index, ch in enumerate(code) if ch == "\n"]
    line = lambda offset: bisect.bisect_left(newlines, offset) + 1
    found: list[Function] = []
    stack: list[tuple[str, int, str]] = []
    start = 0
    parens = 0
    for index, ch in enumerate(code):
        if ch == "(":
            parens += 1
        elif ch == ")":
            parens -= 1
        elif ch == ";" and parens <= 0:
            start = index + 1
        elif ch == "{":
            raw = code[start:index]
            header = " ".join(raw[header_start(raw):].split())
            first = start + header_start(raw) + len(raw[header_start(raw):]) - len(raw[header_start(raw):].lstrip())
            stack.append((classify(header, parens > 0), line(first), header[:60]))
            start = index + 1
        elif ch == "}" and stack:
            kind, first, label = stack.pop()
            if kind == "func":
                found.append(Function(label, first, line(index)))
            start = index + 1
        elif code.startswith("=>", index) and parens <= 0 and not code[index + 2:].lstrip().startswith("{"):
            raw = code[start:index]
            header = " ".join(raw.split())
            if is_expression_body(header, stack[-1][0] if stack else "type"):
                first = start + len(raw) - len(raw.lstrip())
                found.append(Function(header[:60], line(first), line(expression_end(code, index))))
    return sorted(found, key=lambda function: (function.start, function.end))
