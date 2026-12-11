import re
from typing import NamedTuple

HEADER = re.compile(r"^--- !u!(\d+) &(-?\d+)")
SCRIPT = re.compile(r"^  m_Script: .*guid: (\w+)")
KEY = re.compile(r"^  (\w+):\s*$")
LOCAL_FIELD = re.compile(r"^  (\w+): \{fileID: (-?\d+)\}\s*$")
LOCAL_ITEM = re.compile(r"^  - \{fileID: (-?\d+)\}\s*$")
HEADERS = re.compile(r"^--- !u!(\d+) &(-?\d+)", re.MULTILINE)
MONO_BEHAVIOUR = 114


class Reference(NamedTuple):
    line: int
    field: str
    target: int


class Component(NamedTuple):
    guid: str
    references: list[Reference]


def classes_of(text: str) -> dict[int, int]:
    return {
        int(identifier): int(kind)
        for kind, identifier in HEADERS.findall(text)
    }


def reference_of(
    number: int,
    line: str,
    key: str,
) -> Reference | None:
    field = LOCAL_FIELD.match(line)
    if field and field.group(2) != "0":
        return Reference(
            number,
            field.group(1),
            int(field.group(2)),
        )
    item = LOCAL_ITEM.match(line)
    if item and item.group(1) != "0":
        return Reference(
            number,
            key,
            int(item.group(1)),
        )
    return None


def components_of(text: str) -> list[Component]:
    found: list[Component] = []
    current: list[Reference] = []
    inside = False
    key = ""
    guid = ""
    for number, line in enumerate(text.splitlines(), 1):
        header = HEADER.match(line)
        if header:
            if inside and guid:
                found.append(Component(guid, current))
            inside = int(header.group(1)) == MONO_BEHAVIOUR
            current = []
            guid = ""
            key = ""
            continue
        script = SCRIPT.match(line)
        if script:
            guid = script.group(1)
        named = KEY.match(line)
        key = named.group(1) if named else key
        reference = reference_of(
            number,
            line,
            key,
        )
        if inside and reference:
            current.append(reference)
    if inside and guid:
        found.append(Component(guid, current))
    return found
