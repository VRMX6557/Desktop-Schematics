"""Project-local graphify wrapper: read INI/CFG/ISS configuration files.

graphify-local: ini/iss extractor registration

The installed graphify package treats .cfg/.ini/.iss as "no supported
extractor", so those files silently drop out of the graph.  We register a
small deterministic section/key extractor in-process and then run the normal
`graphify update` CLI.  Nothing inside the uv-managed package is modified.
"""
import os
import sys

# graphify-local: ini/iss extractor registration

# PYTHONHASHSEED is read at interpreter startup; setting it here would not
# change this process' hash randomization (and community ids would drift between
# runs).  Re-exec ourselves under the pinned seed BEFORE importing graphify --
# the child then sees the env var and graphify's own re-exec guard is a no-op.
if os.environ.get("PYTHONHASHSEED") != "0":
    import subprocess
    env = dict(os.environ)
    env["PYTHONHASHSEED"] = "0"
    argv = [sys.executable, os.path.abspath(__file__)] + sys.argv[1:]
    raise SystemExit(subprocess.run(argv, env=env).returncode)
os.environ["PYTHONHASHSEED"] = "0"
# With one worker extract() runs sequentially in this process.  Under Windows
# spawn, pool workers would re-import graphify and lose the patched _DISPATCH.
os.environ["GRAPHIFY_MAX_WORKERS"] = "1"

from pathlib import Path

from graphify import detect
from graphify.extract import _DISPATCH
from graphify.extractors.base import _file_stem, _make_id

MARKER = "graphify-local INI extractor"
_MAX_NODES = 400


def extract_ini(path):
    """Extract an INI-style config: file -> [sections] -> keys as nodes."""
    str_path = str(path)
    stem = _file_stem(path)
    try:
        raw = path.read_bytes()
    except OSError as exc:
        return {"nodes": [], "edges": [], "error": str(exc)}
    if raw.startswith(b"\xef\xbb\xbf"):
        raw = raw[3:]
    text = raw.decode("utf-8", errors="replace")

    nodes = []
    edges = []
    seen = set()

    def add_node(nid, label, line, file_type="code"):
        if nid and nid not in seen and len(nodes) < _MAX_NODES:
            seen.add(nid)
            nodes.append({
                "id": nid,
                "label": label,
                "file_type": file_type,
                "source_file": str_path,
                "source_location": "L%d" % line,
            })

    def add_edge(src, tgt, relation, line):
        if not src or not tgt or src == tgt or src not in seen or tgt not in seen:
            return
        edges.append({
            "source": src,
            "target": tgt,
            "relation": relation,
            "confidence": "EXTRACTED",
            "source_file": str_path,
            "source_location": "L%d" % line,
            "weight": 1.0,
        })

    file_nid = _make_id(str_path)
    add_node(file_nid, path.name, 1)
    section_nid = file_nid
    section_name = ""

    for lineno, raw_line in enumerate(text.splitlines(), 1):
        line = raw_line.strip()
        if not line or line.startswith(";") or line.startswith("#"):
            continue
        # Inno Setup [Code] Pascal assignments are not configuration keys.
        if ":=" in line:
            continue
        if line.startswith("[") and line.endswith("]"):
            name = line[1:-1].strip()
            if not name:
                continue
            section_name = name
            section_nid = _make_id(stem, "section", name)
            add_node(section_nid, "[" + name + "]", lineno)
            add_edge(file_nid, section_nid, "contains", lineno)
            continue
        if "=" not in line:
            continue
        key = line.partition("=")[0].strip()
        if not key or not _make_id(key):
            continue
        key_nid = _make_id(stem, section_name or "global", key)
        add_node(key_nid, key, lineno)
        add_edge(section_nid, key_nid, "contains", lineno)

    return {"nodes": nodes, "edges": edges}


# Registration is idempotent: importing the wrapper twice just rebinds the
# same function, and no upstream file is written.
_DISPATCH[".cfg"] = extract_ini
_DISPATCH[".ini"] = extract_ini
_DISPATCH[".iss"] = extract_ini

# Keep these files out of the "no supported extractor" bucket as well.
detect.CODE_EXTENSIONS.update({".cfg", ".ini", ".iss"})


if __name__ == "__main__":
    from graphify.__main__ import main
    main()
