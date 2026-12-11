import re
from pathlib import Path

from core.csharp import strip
from core.project import project_of, read

GUID = re.compile(r"^guid:\s*(\w+)", re.MULTILINE)
FIELD = re.compile(
    r"(?:\[SerializeField\]\s*(?:(?:private|public|protected|internal)\s+)?|public\s+)"
    r"([\w.]+(?:<[\w.]+>)?(?:\[\])?)\s+(\w+)\s*(?:=|;)"
)
COLLECTION = re.compile(r"^(?:List<([\w.]+)>|([\w.]+)\[\])$")


def element_type(declared: str) -> str:
    collection = COLLECTION.match(declared)
    return (collection.group(1) or collection.group(2)) if collection else declared


def fields_of(source: str) -> dict[str, str]:
    return {name: element_type(declared) for declared, name in FIELD.findall(strip(source)[0])}


def script_fields(root: Path) -> dict[str, dict[str, str]]:
    scripts = {}
    for meta in project_of(root).rglob("*.cs.meta"):
        guid = GUID.search(read(meta))
        source = Path(str(meta)[:-5])
        if guid and source.is_file():
            scripts[guid.group(1)] = fields_of(read(source))
    return scripts
