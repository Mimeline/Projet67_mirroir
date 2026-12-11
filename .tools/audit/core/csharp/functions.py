import bisect
from typing import NamedTuple

from .blocks import classify, header_start, is_expression_body

Opened = tuple[str, int, str]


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


def line_of(newlines: list[int], offset: int) -> int:
    return bisect.bisect_left(newlines, offset) + 1


def open_block(
    code: str,
    newlines: list[int],
    start: int,
    index: int,
    inside_parens: bool,
) -> Opened:
    raw = code[start:index]
    begin = header_start(raw)
    header = " ".join(raw[begin:].split())
    first = start + begin + len(raw[begin:]) - len(raw[begin:].lstrip())
    return (
        classify(header, inside_parens),
        line_of(newlines, first),
        header[:60],
    )


def expression_function(
    code: str,
    newlines: list[int],
    start: int,
    index: int,
    top: str,
) -> Function | None:
    raw = code[start:index]
    header = " ".join(raw.split())
    if not is_expression_body(header, top):
        return None
    first = start + len(raw) - len(raw.lstrip())
    return Function(
        header[:60],
        line_of(newlines, first),
        line_of(newlines, expression_end(code, index)),
    )


def find_functions(code: str) -> list[Function]:
    newlines = [index for index, ch in enumerate(code) if ch == "\n"]
    found: list[Function] = []
    stack: list[Opened] = []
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
            opened = open_block(
                code,
                newlines,
                start,
                index,
                parens > 0,
            )
            stack.append(opened)
            start = index + 1
        elif ch == "}" and stack:
            kind, first, label = stack.pop()
            if kind == "func":
                found.append(
                    Function(
                        label,
                        first,
                        line_of(newlines, index),
                    )
                )
            start = index + 1
        elif code.startswith("=>", index) and parens <= 0 and not code[index + 2:].lstrip().startswith("{"):
            top = stack[-1][0] if stack else "type"
            body = expression_function(
                code,
                newlines,
                start,
                index,
                top,
            )
            if body:
                found.append(body)
    return sorted(found, key=lambda function: function[1:])
