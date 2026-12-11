import ast

PACKED_FROM = {
    "dict": 1,
    "list": 2,
    "tuple": 2,
    "set": 2,
    "call": 3,
    "signature": 3,
}
KINDS = {
    ast.Dict: "dict",
    ast.List: "list",
    ast.Tuple: "tuple",
    ast.Set: "set",
    ast.Call: "call",
}
FUNCTIONS = (
    ast.FunctionDef,
    ast.AsyncFunctionDef,
    ast.Lambda,
)
ASSIGNED = (
    ast.List,
    ast.Tuple,
)
IMPLICIT = (
    "self",
    "cls",
)


def size_of(node: ast.AST) -> int:
    if isinstance(node, ast.Dict):
        return len(node.keys)
    if isinstance(node, ast.Call):
        return len(node.args) + len(node.keywords)
    return len(node.elts)


def signature_packed(node: ast.AST) -> bool:
    arguments = [item for item in ast.walk(node.args) if isinstance(item, ast.arg)]
    counted = [item for item in arguments if item.arg not in IMPLICIT]
    on_one_line = all(item.lineno == node.lineno for item in arguments)
    return on_one_line and len(counted) >= PACKED_FROM["signature"]


def is_packed(node: ast.AST) -> bool:
    if isinstance(node, FUNCTIONS):
        return signature_packed(node)
    kind = KINDS.get(type(node))
    if kind is None or (isinstance(node, ASSIGNED) and isinstance(node.ctx, ast.Store)):
        return False
    return node.lineno == node.end_lineno and size_of(node) >= PACKED_FROM[kind]


def python_packed_lines(text: str) -> list[int]:
    tree = ast.parse(text)
    indexes = {id(node.slice) for node in ast.walk(tree) if isinstance(node, ast.Subscript)}
    nodes = [node for node in ast.walk(tree) if id(node) not in indexes and is_packed(node)]
    return sorted({node.lineno for node in nodes})
