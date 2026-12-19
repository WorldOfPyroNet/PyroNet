#!/usr/bin/env python3
"""
TL Schema to C# Code Generator for PyroNet.
Parses Telegram's official mtproto.tl and api.tl schemas (up to latest LAYER)
and generates strongly-typed C# classes, interfaces, functions, and TLRegistry.
"""

from __future__ import annotations

import json
import re
import zlib
from dataclasses import dataclass, field
from pathlib import Path

CS_KEYWORDS = {
    "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char",
    "checked", "class", "const", "continue", "decimal", "default", "delegate",
    "do", "double", "else", "enum", "event", "explicit", "extern", "false",
    "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit",
    "in", "int", "interface", "internal", "is", "lock", "long", "namespace",
    "new", "null", "object", "operator", "out", "override", "params", "private",
    "protected", "public", "readonly", "ref", "return", "sbyte", "sealed",
    "short", "sizeof", "stackalloc", "static", "string", "struct", "switch",
    "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked",
    "unsafe", "ushort", "using", "virtual", "void", "volatile", "while",
}

PRIMITIVE_TYPES = {
    "int", "long", "int128", "int256", "double", "string", "bytes",
    "Bool", "bool", "true", "True", "#", "X", "!X",
}

SKIP_NAMES = {
    "int", "long", "double", "string", "bytes", "vector",
    "boolFalse", "boolTrue", "true", "null",
}


@dataclass
class TLParam:
    name: str
    tl_type: str
    flag_group: str | None = None
    flag_bit: int | None = None

    @property
    def is_flags_field(self) -> bool:
        return self.tl_type == "#"

    @property
    def is_flag_bool(self) -> bool:
        return self.flag_group is not None and self.tl_type == "true"


@dataclass
class TLCombinator:
    name: str
    ctor_id: int
    params: list[TLParam] = field(default_factory=list)
    result_type: str = ""
    is_function: bool = False


def to_pascal(name: str) -> str:
    parts = re.split(r"[._]", name)
    res = "".join(p[:1].upper() + p[1:] for p in parts if p)
    if res and res[0].isdigit():
        res = "_" + res
    return res


def safe_prop_name(raw: str, class_name: str) -> str:
    name = to_pascal(raw)
    if name == class_name:
        name += "Value"
    if name.lower() in CS_KEYWORDS and name[0].islower():
        name = "@" + name
    return name


def safe_var_name(raw: str) -> str:
    parts = re.split(r"[._]", raw)
    name = parts[0] + "".join(p[:1].upper() + p[1:] for p in parts[1:])
    if name in CS_KEYWORDS:
        name = "@" + name
    if name and name[0].isdigit():
        name = "_" + name
    return name


def normalize_tl_line(line: str) -> str:
    return re.sub(r"\s+", " ", line.strip().rstrip(";")).strip()


def parse_tl_files(paths: list[Path]) -> tuple[list[TLCombinator], list[TLCombinator], int]:
    types: list[TLCombinator] = []
    funcs: list[TLCombinator] = []
    layer = 0

    for path in paths:
        text = path.read_text(encoding="utf-8")
        is_func = False
        buffer = ""

        for raw_line in text.splitlines():
            stripped = raw_line.strip()
            m_layer = re.match(r"^//\s*LAYER\s+(\d+)", stripped)
            if m_layer:
                layer = max(layer, int(m_layer.group(1)))
            if not stripped or stripped.startswith("//"):
                continue
            if stripped == "---types---":
                is_func = False
                continue
            if stripped == "---functions---":
                is_func = True
                continue

            buffer = f"{buffer} {stripped}".strip() if buffer else stripped
            if ";" not in buffer:
                continue

            stmt, buffer = buffer.split(";", 1)
            stmt = normalize_tl_line(stmt)
            if not stmt or "=" not in stmt:
                continue

            left, right = [s.strip() for s in stmt.rsplit("=", 1)]
            tokens = left.split()
            if not tokens:
                continue

            head = tokens[0]
            if "#" in head:
                name, hex_id = head.split("#", 1)
                ctor_id = int(hex_id, 16)
            else:
                name = head
                ctor_id = zlib.crc32(stmt.encode("utf-8")) & 0xFFFFFFFF

            if name in SKIP_NAMES:
                continue

            params: list[TLParam] = []
            for tok in tokens[1:]:
                if tok.startswith("{") and tok.endswith("}"):
                    continue
                if ":" not in tok:
                    continue
                p_name, p_type = tok.split(":", 1)
                flag_group = None
                flag_bit = None
                m_flag = re.match(r"^([a-zA-Z0-9_]+)\.(\d+)\?(.+)$", p_type)
                if m_flag:
                    flag_group = m_flag.group(1)
                    flag_bit = int(m_flag.group(2))
                    p_type = m_flag.group(3)
                params.append(TLParam(p_name, p_type, flag_group, flag_bit))

            comb = TLCombinator(name=name, ctor_id=ctor_id, params=params, result_type=right, is_function=is_func)
            (funcs if is_func else types).append(comb)

    return types, funcs, layer


def cs_base_interface(tl_type: str) -> str:
    clean = tl_type.lstrip("%")
    if clean.startswith("Vector<") or clean.startswith("vector<"):
        inner = clean[clean.find("<") + 1 : -1]
        return f"List<{cs_type(inner)}>"
    if clean in ("int",):
        return "int"
    if clean in ("long",):
        return "long"
    if clean in ("double",):
        return "double"
    if clean in ("string",):
        return "string"
    if clean in ("bytes", "int128", "int256"):
        return "byte[]"
    if clean in ("Bool", "bool", "true", "True"):
        return "bool"
    if clean in ("X", "!X"):
        return "ITLObject"
    return "I" + to_pascal(clean)


def cs_type(tl_type: str, nullable: bool = False) -> str:
    clean = tl_type.lstrip("%")
    if clean.startswith("Vector<") or clean.startswith("vector<"):
        inner = clean[clean.find("<") + 1 : -1]
        t = f"List<{cs_type(inner)}>"
        return f"{t}?" if nullable else t
    mapping = {
        "int": "int",
        "long": "long",
        "double": "double",
        "string": "string",
        "bytes": "byte[]",
        "int128": "byte[]",
        "int256": "byte[]",
        "Bool": "bool",
        "bool": "bool",
        "true": "bool",
        "True": "bool",
        "X": "ITLObject",
        "!X": "ITLObject",
    }
    if clean in mapping:
        t = mapping[clean]
    else:
        t = "I" + to_pascal(clean)
    if nullable and t != "bool" and not t.endswith("?"):
        return t + "?"
    if nullable and t == "bool":
        return "bool?"
    return t


def write_expr(var_expr: str, tl_type: str, indent: str = "        ", depth: int = 0) -> list[str]:
    clean = tl_type.lstrip("%")
    if clean.startswith("Vector<") or clean.startswith("vector<"):
        inner = clean[clean.find("<") + 1 : -1]
        item_var = f"item_{depth}"
        lines = [
            f"{indent}writer.WriteUInt32(0x1cb5c415u);",
            f"{indent}writer.WriteInt32({var_expr}.Count);",
            f"{indent}foreach (var {item_var} in {var_expr})",
            f"{indent}{{",
        ]
        lines.extend(write_expr(item_var, inner, indent + "    ", depth + 1))
        lines.append(f"{indent}}}")
        return lines
    if clean == "int":
        return [f"{indent}writer.WriteInt32({var_expr});"]
    if clean == "long":
        return [f"{indent}writer.WriteInt64({var_expr});"]
    if clean == "double":
        return [f"{indent}writer.WriteDouble({var_expr});"]
    if clean == "string":
        return [f"{indent}writer.WriteString({var_expr});"]
    if clean == "bytes":
        return [f"{indent}writer.WriteBytes({var_expr});"]
    if clean in ("int128", "int256"):
        return [f"{indent}writer.WriteRaw({var_expr});"]
    if clean in ("Bool", "bool"):
        return [f"{indent}writer.WriteBool({var_expr});"]
    return [f"{indent}{var_expr}.Write(writer);"]


def read_expr(tl_type: str) -> str:
    clean = tl_type.lstrip("%")
    if clean == "int":
        return "reader.ReadInt32()"
    if clean == "long":
        return "reader.ReadInt64()"
    if clean == "double":
        return "reader.ReadDouble()"
    if clean == "string":
        return "reader.ReadString()"
    if clean == "bytes":
        return "reader.ReadBytes()"
    if clean == "int128":
        return "reader.ReadRaw(16)"
    if clean == "int256":
        return "reader.ReadRaw(32)"
    if clean in ("Bool", "bool"):
        return "reader.ReadBool()"
    if clean in ("X", "!X"):
        return "TLRegistry.Read(reader)"
    return f"({cs_base_interface(clean)})TLRegistry.Read(reader)"


def read_lines_for_param(target: str, tl_type: str, indent: str = "        ", depth: int = 0) -> list[str]:
    clean = tl_type.lstrip("%")
    if clean.startswith("Vector<") or clean.startswith("vector<"):
        inner = clean[clean.find("<") + 1 : -1]
        uid = f"{depth}_{abs(hash(target)) % 100000}"
        idx = f"i_{uid}"
        lines = [
            f"{indent}_ = reader.ReadUInt32();",
            f"{indent}var count_{uid} = reader.ReadInt32();",
            f"{indent}var list_{uid} = new {cs_type(clean)}(count_{uid});",
            f"{indent}for (var {idx} = 0; {idx} < count_{uid}; {idx}++)",
            f"{indent}{{",
        ]
        if inner.lstrip("%").startswith(("Vector<", "vector<")):
            elem_var = f"elem_{uid}"
            lines.append(f"{indent}    {cs_type(inner)} {elem_var};")
            lines.extend(read_lines_for_param(elem_var, inner, indent + "    ", depth + 1))
            lines.append(f"{indent}    list_{uid}.Add({elem_var});")
        else:
            lines.append(f"{indent}    list_{uid}.Add({read_expr(inner)});")
        lines.append(f"{indent}}}")
        lines.append(f"{indent}{target} = list_{uid};")
        return lines
    return [f"{indent}{target} = {read_expr(clean)};"]


def emit_combinator(comb: TLCombinator, base_iface: str | None) -> list[str]:
    cls = to_pascal(comb.name)
    if comb.is_function:
        cls += "Func"
        ret_cs = cs_base_interface(comb.result_type)
        header = f"public sealed class {cls} : ITLMethod<{ret_cs}>"
    else:
        header = f"public sealed class {cls} : {base_iface}"

    lines = [header, "{", f"    public uint ConstructorId => 0x{comb.ctor_id:08x}u;"]

    used_props: set[str] = {cls, "ConstructorId"}
    prop_map: list[tuple[TLParam, str]] = []

    for p in comb.params:
        if p.is_flags_field:
            continue
        pname = safe_prop_name(p.name, cls)
        while pname in used_props:
            pname += "_"
        used_props.add(pname)
        prop_map.append((p, pname))

        if p.is_flag_bool:
            lines.append(f"    public bool {pname} {{ get; set; }}")
        else:
            nullable = p.flag_group is not None
            ptype = cs_type(p.tl_type, nullable=nullable)
            default = ""
            if not nullable:
                if ptype == "string":
                    default = " = string.Empty;"
                elif ptype == "byte[]":
                    default = " = [];"
                elif ptype.startswith("List<"):
                    default = " = [];"
                elif ptype.startswith("I"):
                    default = " = null!;"
            lines.append(f"    public {ptype} {pname} {{ get; set; }}{default}")

    lines.append("")
    lines.append("    public void Write(TLWriter writer)")
    lines.append("    {")
    lines.append("        writer.WriteUInt32(ConstructorId);")

    flag_groups = [p.name for p in comb.params if p.is_flags_field]
    for fg in flag_groups:
        lines.append(f"        var {fg} = 0;")
        for p, pname in prop_map:
            if p.flag_group == fg:
                if p.is_flag_bool:
                    lines.append(f"        if ({pname}) {fg} |= 1 << {p.flag_bit};")
                else:
                    lines.append(f"        if ({pname} is not null) {fg} |= 1 << {p.flag_bit};")

    for p in comb.params:
        if p.is_flags_field:
            lines.append(f"        writer.WriteInt32({p.name});")
            continue
        pname = next(pn for pp, pn in prop_map if pp is p)
        if p.is_flag_bool:
            continue
        if p.flag_group is not None:
            is_val = cs_type(p.tl_type) in ("int", "long", "double", "bool")
            val_expr = f"{pname}.Value" if is_val else pname
            lines.append(f"        if ({pname} is not null)")
            lines.append("        {")
            lines.extend(write_expr(val_expr, p.tl_type, "            "))
            lines.append("        }")
        else:
            lines.extend(write_expr(pname, p.tl_type, "        "))

    lines.append("    }")

    if not comb.is_function:
        lines.append("")
        lines.append(f"    public static {cls} Read(TLReader reader)")
        lines.append("    {")
        lines.append(f"        var obj = new {cls}();")
        for p in comb.params:
            if p.is_flags_field:
                lines.append(f"        var {p.name} = reader.ReadInt32();")
                continue
            pname = next(pn for pp, pn in prop_map if pp is p)
            if p.is_flag_bool:
                lines.append(f"        obj.{pname} = ({p.flag_group} & (1 << {p.flag_bit})) != 0;")
                continue
            if p.flag_group is not None:
                lines.append(f"        if (({p.flag_group} & (1 << {p.flag_bit})) != 0)")
                lines.append("        {")
                lines.extend(read_lines_for_param(f"obj.{pname}", p.tl_type, "            "))
                lines.append("        }")
            else:
                lines.extend(read_lines_for_param(f"obj.{pname}", p.tl_type, "        "))
        lines.append("        return obj;")
        lines.append("    }")

    lines.append("}")
    lines.append("")
    return lines


def main() -> None:
    root = Path(__file__).resolve().parent.parent
    schemas = [root / "schemas" / "mtproto.tl", root / "schemas" / "api.tl"]
    out_dir = root / "PyroNet" / "TL" / "Generated"
    out_dir.mkdir(parents=True, exist_ok=True)

    types, funcs, layer = parse_tl_files(schemas)

    # Deduplicate by class name (prefer later definition)
    seen_type_names: dict[str, TLCombinator] = {}
    for t in types:
        seen_type_names[to_pascal(t.name)] = t
    types = list(seen_type_names.values())

    seen_func_names: dict[str, TLCombinator] = {}
    for f in funcs:
        seen_func_names[to_pascal(f.name)] = f
    funcs = list(seen_func_names.values())

    # Collect base interfaces
    interfaces = sorted({
        "I" + to_pascal(t.result_type.lstrip("%"))
        for t in types
        if not t.result_type.startswith("Vector<") and not t.result_type.startswith("vector<")
        and t.result_type.lstrip("%") not in PRIMITIVE_TYPES
    })

    (out_dir / "LayerInfo.g.cs").write_text(
        f"namespace PyroNet.TL.Schema;\n\n"
        f"public static class SchemaLayer\n{{\n"
        f"    public const int Current = {layer};\n"
        f"    public const int TypeCount = {len(types)};\n"
        f"    public const int FunctionCount = {len(funcs)};\n"
        f"}}\n",
        encoding="utf-8",
    )

    type_lines = [
        "using PyroNet.TL;",
        "",
        "namespace PyroNet.TL.Schema;",
        "",
    ]
    for iface in interfaces:
        type_lines.append(f"public interface {iface} : ITLObject {{ }}")
    type_lines.append("")

    for t in types:
        base_iface = cs_base_interface(t.result_type)
        if not base_iface.startswith("I"):
            base_iface = "ITLObject"
        type_lines.extend(emit_combinator(t, base_iface))

    (out_dir / "Types.g.cs").write_text("\n".join(type_lines), encoding="utf-8")

    func_lines = [
        "using PyroNet.TL;",
        "",
        "namespace PyroNet.TL.Schema;",
        "",
    ]
    for f in funcs:
        func_lines.extend(emit_combinator(f, None))

    (out_dir / "Functions.g.cs").write_text("\n".join(func_lines), encoding="utf-8")

    # Deduplicate registry by ctor_id
    by_ctor: dict[int, TLCombinator] = {}
    for t in types:
        by_ctor[t.ctor_id] = t

    reg_lines = [
        "using PyroNet.TL;",
        "",
        "namespace PyroNet.TL.Schema;",
        "",
        "public static class TLRegistry",
        "{",
        "    private static readonly Dictionary<uint, Func<TLReader, ITLObject>> Readers = new()",
        "    {",
    ]
    for ctor_id, t in by_ctor.items():
        cls = to_pascal(t.name)
        reg_lines.append(f"        [0x{ctor_id:08x}u] = static r => {cls}.Read(r),")
    reg_lines.extend([
        "    };",
        "",
        "    public static ITLObject Read(TLReader reader)",
        "    {",
        "        var ctor = reader.ReadUInt32();",
        "        if (Readers.TryGetValue(ctor, out var fn))",
        "            return fn(reader);",
        "        throw new NotSupportedException($\"Unknown TL constructor: 0x{ctor:x8}\");",
        "    }",
        "}",
        "",
    ])
    (out_dir / "TLRegistry.g.cs").write_text("\n".join(reg_lines), encoding="utf-8")

    # Remove old monolithic Api.g.cs if present
    old_api = out_dir / "Api.g.cs"
    if old_api.exists():
        old_api.unlink()

    api_dir = out_dir / "Api"
    api_dir.mkdir(parents=True, exist_ok=True)

    # Generate PyroNetApi + per-namespace partial API classes + 1 file per method
    grouped: dict[str, list[TLCombinator]] = {}
    for f in funcs:
        ns = to_pascal(f.name.split(".", 1)[0]) if "." in f.name else ""
        grouped.setdefault(ns, []).append(f)

    root_lines = [
        "using PyroNet;",
        "using PyroNet.TL;",
        "",
        "namespace PyroNet.TL.Schema;",
        "",
        "public sealed partial class PyroNetApi",
        "{",
        "    private readonly PyroNetClient _client;",
        "",
        "    public PyroNetApi(PyroNetClient client)",
        "    {",
        "        _client = client;",
    ]
    for ns in sorted(k for k in grouped if k):
        root_lines.append(f"        {ns} = new {ns}Api(client);")
    root_lines.append("    }")
    root_lines.append("")
    for ns in sorted(k for k in grouped if k):
        root_lines.append(f"    public {ns}Api {ns} {{ get; }}")
    root_lines.append("}")
    root_lines.append("")

    for ns in sorted(k for k in grouped if k):
        root_lines.extend([
            f"public sealed partial class {ns}Api",
            "{",
            "    private readonly PyroNetClient _client;",
            f"    internal {ns}Api(PyroNetClient client) => _client = client;",
            "}",
            "",
        ])

    (api_dir / "PyroNetApi.g.cs").write_text("\n".join(root_lines), encoding="utf-8")

    def emit_api_method(f: TLCombinator, indent: str = "    ") -> tuple[str, list[str]]:
        cls = to_pascal(f.name) + "Func"
        ret_cs = cs_base_interface(f.result_type)
        short = f.name.split(".", 1)[1] if "." in f.name else f.name
        mname = to_pascal(short) + "Async"

        req_params = [p for p in f.params if not p.is_flags_field and p.flag_group is None]
        opt_params = [p for p in f.params if not p.is_flags_field and p.flag_group is not None]

        sig_parts: list[str] = []
        assigns: list[str] = []
        used_vars = {"ct", "req"}
        used_props = {cls, "ConstructorId"}

        prop_names: dict[int, str] = {}
        for p in f.params:
            if p.is_flags_field:
                continue
            pn = safe_prop_name(p.name, cls)
            while pn in used_props:
                pn += "_"
            used_props.add(pn)
            prop_names[id(p)] = pn

        for p in req_params + opt_params:
            vn = safe_var_name(p.name)
            while vn in used_vars:
                vn += "_"
            used_vars.add(vn)
            pn = prop_names[id(p)]

            if p.is_flag_bool:
                sig_parts.append(f"bool {vn} = false")
            elif p.flag_group is not None:
                sig_parts.append(f"{cs_type(p.tl_type, nullable=True)} {vn} = null")
            else:
                sig_parts.append(f"{cs_type(p.tl_type, nullable=False)} {vn}")
            assigns.append(f"{pn} = {vn}")

        sig_parts.append("CancellationToken ct = default")
        mlines = [
            f"{indent}public Task<{ret_cs}> {mname}({', '.join(sig_parts)})",
            f"{indent}{{",
            f"{indent}    var req = new {cls}",
            f"{indent}    {{",
        ]
        for a in assigns:
            mlines.append(f"{indent}        {a},")
        mlines.extend([
            f"{indent}    }};",
            f"{indent}    return _client.CallAsync(req, ct);",
            f"{indent}}}",
        ])
        return mname, mlines

    for ns, ns_funcs in grouped.items():
        ns_folder = api_dir / (ns if ns else "Root")
        ns_folder.mkdir(parents=True, exist_ok=True)
        cls_name = f"{ns}Api" if ns else "PyroNetApi"
        for f in ns_funcs:
            mname, mlines = emit_api_method(f, "    ")
            file_lines = [
                "using PyroNet;",
                "using PyroNet.TL;",
                "",
                "namespace PyroNet.TL.Schema;",
                "",
                f"public sealed partial class {cls_name}",
                "{",
                *mlines,
                "}",
                "",
            ]
            (ns_folder / f"{mname}.g.cs").write_text("\n".join(file_lines), encoding="utf-8")

    print(f"Generated Layer {layer}: {len(types)} types, {len(funcs)} functions (1 file per method).")

    # Generate docs/data/schema.json for the live documentation explorer
    docs_data_dir = root / "docs" / "data"
    docs_data_dir.mkdir(parents=True, exist_ok=True)
    docs_payload = {
        "layer": layer,
        "typeCount": len(types),
        "functionCount": len(funcs),
        "types": [
            {
                "name": to_pascal(t.name),
                "rawName": t.name,
                "iface": cs_base_interface(t.result_type),
                "ctor": f"0x{t.ctor_id:08x}",
                "fields": [
                    {
                        "name": safe_prop_name(p.name, to_pascal(t.name)),
                        "type": "bool" if p.is_flag_bool else cs_type(p.tl_type, nullable=p.flag_group is not None),
                    }
                    for p in t.params
                    if not p.is_flags_field
                ],
            }
            for t in types
        ],
        "functions": [
            {
                "ns": to_pascal(f.name.split(".", 1)[0]) if "." in f.name else "Root",
                "method": to_pascal(f.name.split(".", 1)[1] if "." in f.name else f.name) + "Async",
                "rawName": f.name,
                "ret": cs_base_interface(f.result_type),
                "ctor": f"0x{f.ctor_id:08x}",
                "params": [
                    {
                        "name": safe_var_name(p.name),
                        "type": "bool" if p.is_flag_bool else cs_type(p.tl_type, nullable=p.flag_group is not None),
                        "optional": p.flag_group is not None,
                    }
                    for p in f.params
                    if not p.is_flags_field
                ],
            }
            for f in funcs
        ],
    }
    (docs_data_dir / "schema.json").write_text(
        json.dumps(docs_payload, separators=(",", ":")),
        encoding="utf-8",
    )


if __name__ == "__main__":
    main()
