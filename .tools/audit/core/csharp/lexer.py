import re

PREPROCESSOR = re.compile(r"(?m)^[ \t]*#.*$")


def blank(text: str) -> str:
    return "".join(ch if ch == "\n" else " " for ch in text)


def block_comment_end(text: str, start: int) -> int:
    end = text.find("*/", start + 2)
    return len(text) if end < 0 else end + 2


def char_end(text: str, start: int) -> int:
    index = start + 1
    while index < len(text) and text[index] != "'":
        index += 2 if text[index] == "\\" else 1
    return min(index + 1, len(text))


def string_end(text: str, start: int) -> int:
    if text.startswith('"""', start):
        quotes = len(text[start:]) - len(text[start:].lstrip('"'))
        end = text.find('"' * quotes, start + quotes)
        return len(text) if end < 0 else end + quotes
    verbatim = "@" in text[max(0, start - 2):start]
    index = start + 1
    while index < len(text):
        if verbatim and text.startswith('""', index):
            index += 2
        elif text[index] == "\\" and not verbatim:
            index += 2
        elif text[index] == '"':
            return index + 1
        else:
            index += 1
    return len(text)


def strip(text: str) -> tuple[str, list[int]]:
    out: list[str] = []
    comment_lines: set[int] = set()
    index = 0
    while index < len(text):
        pair = text[index:index + 2]
        if pair == "//" or pair == "/*":
            end = text.find("\n", index) if pair == "//" else block_comment_end(text, index)
            end = len(text) if end < 0 else end
            first = text[:index].count("\n") + 1
            spanned = text[index:end].count("\n")
            comment_lines.update(range(first, first + spanned + 1))
        elif text[index] == '"':
            end = string_end(text, index)
            out.append('"' + blank(text[index + 1:end - 1]) + '"')
            index = end
            continue
        elif text[index] == "'":
            end = char_end(text, index)
            out.append("''" + blank(text[index + 2:end]))
            index = end
            continue
        else:
            out.append(text[index])
            index += 1
            continue
        out.append(blank(text[index:end]))
        index = end
    code = PREPROCESSOR.sub(lambda match: blank(match.group()), "".join(out))
    return (
        code,
        sorted(comment_lines),
    )
