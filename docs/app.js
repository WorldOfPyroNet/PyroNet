function escapeHtml(str) {
  return str.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
}

function highlightCSharp(raw) {
  let code = escapeHtml(raw);
  const tokens = [];
  const stash = (html) => {
    const id = `\u0000${tokens.length}\u0000`;
    tokens.push(html);
    return id;
  };

  // Comments & strings first
  code = code.replace(/\/\/[^\n]*/g, (m) => stash(`<span class="tok-cmt">${m}</span>`));
  code = code.replace(/\/\*[\s\S]*?\*\//g, (m) => stash(`<span class="tok-cmt">${m}</span>`));
  code = code.replace(/"(?:\\.|[^"\\])*"/g, (m) => stash(`<span class="tok-str">${m}</span>`));

  // Keywords
  code = code.replace(
    /\b(await|async|using|var|new|string|int|long|bool|byte|default|null|true|false|return|public|private|static|void|class)\b/g,
    '<span class="tok-kw">$1</span>'
  );

  // PascalCase types
  code = code.replace(/\b([A-Z][A-Za-z0-9_]*)\b/g, '<span class="tok-type">$1</span>');

  return code.replace(/\u0000(\d+)\u0000/g, (_, idx) => tokens[Number(idx)]);
}

function enhanceCodeBlocks(root = document) {
  root.querySelectorAll("pre").forEach((pre) => {
    const codeEl = pre.querySelector("code");
    if (codeEl && !codeEl.dataset.hl) {
      codeEl.innerHTML = highlightCSharp(codeEl.textContent ?? "");
      codeEl.dataset.hl = "1";
    }
    if (!pre.querySelector(".copy-btn")) {
      const btn = document.createElement("button");
      btn.className = "copy-btn";
      btn.textContent = "Copy";
      btn.addEventListener("click", async () => {
        const text = codeEl?.textContent ?? "";
        await navigator.clipboard.writeText(text);
        btn.textContent = "Copied";
        setTimeout(() => (btn.textContent = "Copy"), 1200);
      });
      pre.appendChild(btn);
    }
  });
}

enhanceCodeBlocks();

// Telegram Bot API style left TOC SVG rail + smooth active indicator
const tocWrap = document.getElementById("toc-wrap");
const tocLinks = Array.from(document.querySelectorAll("#toc-list a"));
const tocRail = document.getElementById("toc-rail");
const tocActive = document.getElementById("toc-active");
const tocSvg = document.getElementById("toc-svg");

let tocItems = [];

function buildTocRail() {
  if (!tocWrap || !tocRail || !tocSvg) return;
  const wrapRect = tocWrap.getBoundingClientRect();
  const points = [];
  tocItems = [];

  tocLinks.forEach((a) => {
    const id = a.getAttribute("href")?.slice(1);
    const target = id ? document.getElementById(id) : null;
    if (!target) return;

    const r = a.getBoundingClientRect();
    const isNested = a.closest("ul")?.parentElement?.tagName === "LI";
    const x = isNested ? 14 : 4;
    const top = r.top - wrapRect.top + 3;
    const bottom = r.bottom - wrapRect.top - 3;
    points.push({ x, top, bottom, a, target });
    tocItems.push({ x, top, bottom, a, target });
  });

  if (points.length === 0) return;

  let d = `M ${points[0].x} ${points[0].top}`;
  for (let i = 0; i < points.length; i++) {
    const p = points[i];
    if (i > 0 && points[i - 1].x !== p.x) {
      d += ` L ${p.x} ${p.top}`;
    }
    d += ` L ${p.x} ${p.bottom}`;
  }

  tocSvg.setAttribute("height", String(tocWrap.scrollHeight));
  tocRail.setAttribute("d", d);
  updateActiveToc();
}

let activeRaf = 0;

function updateActiveToc() {
  activeRaf = 0;
  if (tocItems.length === 0 || !tocActive) return;
  const atBottom = window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 4;
  let current = atBottom ? tocItems[tocItems.length - 1] : tocItems[0];

  if (!atBottom) {
    const scrollY = window.scrollY + 95;
    for (const item of tocItems) {
      const top = item.target.getBoundingClientRect().top + window.scrollY;
      if (top <= scrollY) {
        current = item;
      }
    }
  }

  tocItems.forEach((item) => item.a.classList.toggle("active", item === current));
  tocActive.setAttribute("d", `M ${current.x} ${current.top} L ${current.x} ${current.bottom}`);
}

function scheduleActiveToc() {
  if (!activeRaf) activeRaf = requestAnimationFrame(updateActiveToc);
}

window.addEventListener("scroll", scheduleActiveToc, { passive: true });
window.addEventListener("hashchange", updateActiveToc);
window.addEventListener("resize", buildTocRail);
window.addEventListener("load", buildTocRail);
buildTocRail();

// Live schema explorer for Available types & Available methods
let schemaData = null;
let typesPage = 1;
let funcsPage = 1;
const PAGE_SIZE = 12;

const typesSearch = document.getElementById("types-search");
const typesList = document.getElementById("types-list");
const typesPageEl = document.getElementById("types-page");
const typesPrev = document.getElementById("types-prev");
const typesNext = document.getElementById("types-next");

const nsFilter = document.getElementById("ns-filter");
const funcsSearch = document.getElementById("funcs-search");
const funcsList = document.getElementById("funcs-list");
const funcsPageEl = document.getElementById("funcs-page");
const funcsPrev = document.getElementById("funcs-prev");
const funcsNext = document.getElementById("funcs-next");

function placeholderForType(type) {
  if (type === "string") return '""';
  if (type === "int" || type === "long") return "0";
  if (type === "bool") return "false";
  if (type === "byte[]") return "[]";
  if (type.startsWith("List<")) return "[]";
  return "default!";
}

function renderTypes() {
  if (!schemaData) return;
  const q = (typesSearch?.value ?? "").trim().toLowerCase();
  const priority = new Set(["User", "Chat", "Message", "InputPeerUser", "InputPeerChannel", "KeyboardInlineButton", "ReplyInlineMarkup"]);

  const items = schemaData.types
    .filter((t) => !q || t.name.toLowerCase().includes(q) || t.rawName.toLowerCase().includes(q) || t.iface.toLowerCase().includes(q))
    .sort((a, b) => (priority.has(b.name) ? 1 : 0) - (priority.has(a.name) ? 1 : 0));

  const totalPages = Math.max(1, Math.ceil(items.length / PAGE_SIZE));
  typesPage = Math.min(Math.max(1, typesPage), totalPages);
  const slice = items.slice((typesPage - 1) * PAGE_SIZE, typesPage * PAGE_SIZE);

  typesPageEl.textContent = `${typesPage} / ${totalPages}`;
  typesPrev.disabled = typesPage <= 1;
  typesNext.disabled = typesPage >= totalPages;

  typesList.innerHTML = slice.map((t) => {
    const shownFields = t.fields.slice(0, 5);
    const codeBody = shownFields.length
      ? `new ${t.name}\n{\n${shownFields.map((f) => `    ${f.name} = ${placeholderForType(f.type)},`).join("\n")}\n};`
      : `new ${t.name}();`;

    const tableRows = t.fields.slice(0, 8).map(
      (f) => `<tr><td><code>${escapeHtml(f.name)}</code></td><td><code>${escapeHtml(f.type)}</code></td></tr>`
    ).join("");

    const table = t.fields.length
      ? `<table class="schema-table"><thead><tr><th>Field</th><th>Type</th></tr></thead><tbody>${tableRows}</tbody></table>`
      : "";

    return `<div class="api-row">
      <div class="api-row-head">
        <span class="api-row-name">${escapeHtml(t.name)}</span>
        <span class="api-row-meta">${escapeHtml(t.iface)}</span>
      </div>
      ${table}
      <pre><code>${escapeHtml(codeBody)}</code></pre>
    </div>`;
  }).join("");

  enhanceCodeBlocks(typesList);
}

function renderFuncs() {
  if (!schemaData) return;
  const q = (funcsSearch?.value ?? "").trim().toLowerCase();
  const ns = nsFilter?.value ?? "";
  const items = schemaData.functions.filter(
    (f) => (!ns || f.ns === ns) && (!q || f.method.toLowerCase().includes(q) || f.rawName.toLowerCase().includes(q))
  );

  const totalPages = Math.max(1, Math.ceil(items.length / PAGE_SIZE));
  funcsPage = Math.min(Math.max(1, funcsPage), totalPages);
  const slice = items.slice((funcsPage - 1) * PAGE_SIZE, funcsPage * PAGE_SIZE);

  funcsPageEl.textContent = `${funcsPage} / ${totalPages}`;
  funcsPrev.disabled = funcsPage <= 1;
  funcsNext.disabled = funcsPage >= totalPages;

  funcsList.innerHTML = slice.map((f) => {
    const reqParams = f.params.filter((p) => !p.optional);
    const target = f.ns === "Root" ? `client.Api.${f.method}` : `client.Api.${f.ns}.${f.method}`;
    const codeBody = reqParams.length > 2
      ? `var result = await ${target}(\n${reqParams.map((p) => `    ${p.name}: ${placeholderForType(p.type)}`).join(",\n")}\n);`
      : `var result = await ${target}(${reqParams.map((p) => `${p.name}: ${placeholderForType(p.type)}`).join(", ")});`;

    const tableRows = f.params.slice(0, 8).map(
      (p) => `<tr><td><code>${escapeHtml(p.name)}</code></td><td><code>${escapeHtml(p.type)}</code></td><td>${p.optional ? "Optional" : "Required"}</td></tr>`
    ).join("");

    const table = f.params.length
      ? `<table class="schema-table"><thead><tr><th>Parameter</th><th>Type</th><th>Required</th></tr></thead><tbody>${tableRows}</tbody></table>`
      : "";

    return `<div class="api-row">
      <div class="api-row-head">
        <span class="api-row-name">${escapeHtml(f.ns)}.${escapeHtml(f.method)}</span>
        <span class="api-row-meta">Returns ${escapeHtml(f.ret)}</span>
      </div>
      ${table}
      <pre><code>${escapeHtml(codeBody)}</code></pre>
    </div>`;
  }).join("");

  enhanceCodeBlocks(funcsList);
}

typesSearch?.addEventListener("input", () => { typesPage = 1; renderTypes(); });
typesPrev?.addEventListener("click", () => { typesPage--; renderTypes(); });
typesNext?.addEventListener("click", () => { typesPage++; renderTypes(); });

nsFilter?.addEventListener("change", () => { funcsPage = 1; renderFuncs(); });
funcsSearch?.addEventListener("input", () => { funcsPage = 1; renderFuncs(); });
funcsPrev?.addEventListener("click", () => { funcsPage--; renderFuncs(); });
funcsNext?.addEventListener("click", () => { funcsPage++; renderFuncs(); });

fetch("data/schema.json")
  .then((r) => r.json())
  .then((data) => {
    schemaData = data;

    const namespaces = [...new Set(data.functions.map((f) => f.ns))].sort();
    namespaces.forEach((n) => {
      const opt = document.createElement("option");
      opt.value = n;
      opt.textContent = n;
      nsFilter.appendChild(opt);
    });

    renderTypes();
    renderFuncs();
    buildTocRail();
  })
  .catch(() => {
    typesList.textContent = "Unable to load API reference.";
    funcsList.textContent = "Unable to load API reference.";
  });

// Global quick search across sections, TL types, and RPC methods
const docSearch = document.getElementById("doc-search");
const docSearchResults = document.getElementById("doc-search-results");

const sectionEntries = Array.from(document.querySelectorAll(".content h2[id], .content h3[id], .content section[id]"))
  .map((el) => {
    const id = el.id;
    const heading = el.matches("h2, h3") ? el.textContent?.trim() : el.querySelector("h2, h3")?.textContent?.trim();
    const snippet = (el.matches("section") ? el.textContent : el.nextElementSibling?.textContent ?? "")
      ?.replace(/\s+/g, " ")
      .trim()
      .toLowerCase();
    return { id, title: heading || id, snippet: snippet || "" };
  })
  .filter((item, idx, arr) => item.id && arr.findIndex((x) => x.id === item.id) === idx);

function closeDocSearch() {
  if (docSearchResults) docSearchResults.hidden = true;
}

function runDocSearch() {
  if (!docSearch || !docSearchResults) return;
  const q = docSearch.value.trim().toLowerCase();
  if (!q) {
    closeDocSearch();
    return;
  }

  const hits = [];
  for (const s of sectionEntries) {
    if (s.title.toLowerCase().includes(q) || s.snippet.includes(q)) {
      hits.push({ kind: "Section", label: s.title, action: () => { window.location.hash = "#" + s.id; } });
    }
    if (hits.length >= 5) break;
  }

  if (schemaData) {
    let typeCount = 0;
    for (const t of schemaData.types) {
      if (t.name.toLowerCase().includes(q) || t.rawName.toLowerCase().includes(q)) {
        hits.push({
          kind: "Type",
          label: t.name,
          action: () => {
            if (typesSearch) { typesSearch.value = t.name; typesPage = 1; renderTypes(); }
            document.getElementById("available-types")?.scrollIntoView();
          },
        });
        if (++typeCount >= 5) break;
      }
    }

    let funcCount = 0;
    for (const f of schemaData.functions) {
      const full = `${f.ns}.${f.method}`;
      if (full.toLowerCase().includes(q) || f.rawName.toLowerCase().includes(q)) {
        hits.push({
          kind: "Method",
          label: full,
          action: () => {
            if (nsFilter) nsFilter.value = "";
            if (funcsSearch) { funcsSearch.value = f.method; funcsPage = 1; renderFuncs(); }
            document.getElementById("available-methods")?.scrollIntoView();
          },
        });
        if (++funcCount >= 5) break;
      }
    }
  }

  if (hits.length === 0) {
    docSearchResults.innerHTML = '<div class="doc-search-empty">No matching results.</div>';
  } else {
    docSearchResults.innerHTML = hits
      .map((h, i) => `<button type="button" class="doc-search-item" data-idx="${i}"><span class="doc-search-kind">${h.kind}</span>${escapeHtml(h.label)}</button>`)
      .join("");
    docSearchResults.querySelectorAll(".doc-search-item").forEach((btn) => {
      btn.addEventListener("click", () => {
        const hit = hits[Number(btn.getAttribute("data-idx"))];
        hit?.action();
        closeDocSearch();
      });
    });
  }
  docSearchResults.hidden = false;
}

docSearch?.addEventListener("input", runDocSearch);
docSearch?.addEventListener("focus", runDocSearch);
document.addEventListener("keydown", (e) => {
  if ((e.key === "/" || (e.key.toLowerCase() === "k" && (e.ctrlKey || e.metaKey))) && document.activeElement !== docSearch && document.activeElement?.tagName !== "INPUT") {
    e.preventDefault();
    docSearch?.focus();
  } else if (e.key === "Escape") {
    closeDocSearch();
    docSearch?.blur();
  }
});
document.addEventListener("click", (e) => {
  if (!e.target.closest(".doc-search-box")) closeDocSearch();
});
