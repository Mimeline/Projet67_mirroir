import re

ATTRIBUTES = re.compile(r"^(\s*\[[^\]]*\])*\s*")
TYPE = re.compile(r"^(?:\w+\s+)*?(class|struct|interface|enum|namespace|record)\s+\w")
CONTROL = re.compile(r"^(if|else|for|foreach|while|switch|do|try|catch|finally|using|lock|unsafe|checked|unchecked|fixed)\b")
ACCESSOR = re.compile(r"^((public|private|protected|internal)\s+)*(get|set|init|add|remove)$")
INITIALIZER = re.compile(r"=\s*new\b|=$|\bswitch$|\bnew\s+[\w.<>\[\]]*(\s*\([^()]*\))?$")


def header_start(text: str) -> int:
    return ATTRIBUTES.match(text).end()


def is_accessor(header: str) -> bool:
    return ACCESSOR.match(header) is not None


def classify(header: str, inside_parens: bool) -> str:
    if header.endswith("=>"):
        return "func"
    if CONTROL.match(header):
        return "other"
    if is_accessor(header):
        return "func"
    if inside_parens:
        return "func" if header.startswith("delegate") else "other"
    if TYPE.match(header):
        return "type"
    if INITIALIZER.search(header):
        return "other"
    return "func" if "(" in header else "other"
