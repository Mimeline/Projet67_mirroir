from pathlib import Path

from csharp.functions import find_functions
from csharp.lexer import strip
from rules.collect import Violation, read, relative, source_files

MAX_LINES = 200
MAX_FUNCTIONS = 5
MAX_FUNCTION_LINES = 50


def check_file(root: Path, path: Path) -> list[Violation]:
    name = relative(root, path)
    text = read(path)
    functions = find_functions(strip(text)[0])
    found = []
    total = len(text.splitlines())
    if total > MAX_LINES:
        found.append(Violation(name, MAX_LINES + 1, f"fichier de {total} lignes (maximum {MAX_LINES})"))
    if len(functions) > MAX_FUNCTIONS:
        found.append(Violation(name, 1, f"{len(functions)} fonctions (maximum {MAX_FUNCTIONS})"))
    for function in functions:
        length = function.end - function.start + 1
        if length > MAX_FUNCTION_LINES:
            found.append(Violation(name, function.start, f"fonction de {length} lignes (maximum {MAX_FUNCTION_LINES}) : {function.label}"))
    return found


def check_files(root: Path) -> list[Violation]:
    return [violation for path in source_files(root) for violation in check_file(root, path)]
