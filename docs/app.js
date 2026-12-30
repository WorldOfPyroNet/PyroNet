function escapeHtml(str) {
  return str.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
}

function highlightCSharp(raw) {
  const tokenRe = /\/\/[^\n]*|\/\*[\s\S]*?\*\/|"(?:\\.|[^"\\])*"|\b(?:await|async|using|var|new|string|int|long|bool|byte|default|null|true|false|return|public|private|static|void|class|try|catch|when)\b|\b\d+\b|\b[A-Z][A-Za-z0-9_]*\b/g;
  let out = "";
  let last = 0;
  for (const m of raw.matchAll(tokenRe)) {
    const idx = m.index ?? 0;
    if (idx > last) out += escapeHtml(raw.slice(last, idx));
    const tok = m[0];
    const esc = escapeHtml(tok);
    if (tok.startsWith("//") || tok.startsWith("/*")) {
      out += `<span class="tok-cmt">${esc}</span>`;
    } else if (tok.startsWith('"')) {
      out += `<span class="tok-str">${esc}</span>`;
    } else if (/^\d+$/.test(tok)) {
      out += `<span class="tok-num">${esc}</span>`;
    } else if (/^(await|async|using|var|new|string|int|long|bool|byte|default|null|true|false|return|public|private|static|void|class|try|catch|when)$/.test(tok)) {
      out += `<span class="tok-kw">${esc}</span>`;
    } else {
      out += `<span class="tok-type">${esc}</span>`;
    }
    last = idx + tok.length;
  }
  if (last < raw.length) out += escapeHtml(raw.slice(last));
  return out;
}

function highlightBash(raw) {
  return raw
    .split("\n")
    .map((line) => {
      const escaped = escapeHtml(line);
      if (escaped.trim().startsWith("#")) {
        return `<span class="tok-cmt">${escaped}</span>`;
      }
      return escaped
        .replace(/^(dotnet)\b/, '<span class="tok-cmd">$1</span>')
        .replace(/(\s--?[A-Za-z0-9-]+)/g, '<span class="tok-flag">$1</span>')
        .replace(/\b(PyroNet|Release)\b/g, '<span class="tok-type">$1</span>');
    })
    .join("\n");
}

function enhanceCodeBlocks(root = document) {
  root.querySelectorAll("pre").forEach((pre) => {
    const codeEl = pre.querySelector("code");
    if (codeEl && !codeEl.dataset.hl) {
      const text = codeEl.textContent ?? "";
      const isBash = codeEl.classList.contains("language-bash");
      codeEl.innerHTML = isBash ? highlightBash(text) : highlightCSharp(text);
      codeEl.dataset.hl = "1";
    }
    let wrap = pre.parentElement;
    if (!wrap || !wrap.classList.contains("code-wrap")) {
      wrap = document.createElement("div");
      wrap.className = "code-wrap";
      pre.parentNode?.insertBefore(wrap, pre);
      wrap.appendChild(pre);
    }
    if (!wrap.querySelector(".copy-btn")) {
      const btn = document.createElement("button");
      btn.type = "button";
      btn.className = "copy-btn";
      btn.innerHTML = '<svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="9" y="9" width="13" height="13" rx="2"/><path d="M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1"/></svg><span>Copy</span>';
      btn.addEventListener("click", async () => {
        const text = codeEl?.textContent ?? "";
        await navigator.clipboard.writeText(text);
        const label = btn.querySelector("span");
        if (label) label.textContent = "Copied";
        setTimeout(() => {
          if (label) label.textContent = "Copy";
        }, 1200);
      });
      wrap.appendChild(btn);
    }
  });
}

enhanceCodeBlocks();

// Theme toggle (light / dark)
const themeToggle = document.getElementById("theme-toggle");
themeToggle?.addEventListener("click", () => {
  const isDark = document.documentElement.getAttribute("data-theme") === "dark";
  if (isDark) {
    document.documentElement.removeAttribute("data-theme");
    localStorage.setItem("pyronet-theme", "light");
  } else {
    document.documentElement.setAttribute("data-theme", "dark");
    localStorage.setItem("pyronet-theme", "dark");
  }
});

// Mobile sidebar drawer
const menuToggle = document.getElementById("menu-toggle");
const sidebar = document.getElementById("sidebar");
const backdrop = document.getElementById("sidebar-backdrop");

function setDrawer(open) {
  sidebar?.classList.toggle("open", open);
  backdrop?.classList.toggle("open", open);
  menuToggle?.setAttribute("aria-expanded", String(open));
}

menuToggle?.addEventListener("click", () => {
  setDrawer(!sidebar?.classList.contains("open"));
});
backdrop?.addEventListener("click", () => setDrawer(false));

// Active sidebar link tracking
const navLinks = Array.from(document.querySelectorAll("#toc-list a[href^='#']"));
const navTargets = navLinks
  .map((a) => ({ a, target: document.getElementById(a.getAttribute("href").slice(1)) }))
  .filter((x) => x.target);

navLinks.forEach((a) => {
  a.addEventListener("click", () => {
    navTargets.forEach((item) => item.a.classList.toggle("active", item.a === a));
    if (window.innerWidth <= 900) setDrawer(false);
  });
});

function updateActiveNav() {
  if (navTargets.length === 0) return;
  const scrollY = window.scrollY + 110;
  let current = navTargets[0];
  for (const item of navTargets) {
    const top = item.target.getBoundingClientRect().top + window.scrollY;
    if (top <= scrollY) current = item;
  }
  navTargets.forEach((item) => item.a.classList.toggle("active", item === current));
}

window.addEventListener("scroll", updateActiveNav, { passive: true });
window.addEventListener("load", updateActiveNav);
updateActiveNav();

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
const schemaBadge = document.getElementById("schema-badge");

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
      <pre><code class="language-csharp">${escapeHtml(codeBody)}</code></pre>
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
      <pre><code class="language-csharp">${escapeHtml(codeBody)}</code></pre>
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
    if (schemaBadge && data.layer) {
      schemaBadge.textContent = `Layer ${data.layer} · ${data.typeCount} types · ${data.functionCount} methods`;
    }

    const namespaces = [...new Set(data.functions.map((f) => f.ns))].sort();
    namespaces.forEach((n) => {
      const opt = document.createElement("option");
      opt.value = n;
      opt.textContent = n;
      nsFilter.appendChild(opt);
    });

    renderTypes();
    renderFuncs();
  });
