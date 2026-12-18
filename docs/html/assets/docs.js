/* FoodHub OOSD — Shared Interactive Scripts for HTML Documentation Portal */
(function () {
  "use strict";

  // 1. Mobile Sidebar TOC Toggle
  const tocBtn = document.querySelector("[data-toc-toggle]");
  const sidebar = document.querySelector(".sidebar");
  if (tocBtn && sidebar) {
    tocBtn.addEventListener("click", () => {
      const open = sidebar.classList.toggle("is-open");
      tocBtn.setAttribute("aria-expanded", String(open));
    });
  }

  // 2. Active TOC Highlighting via IntersectionObserver
  const tocLinks = Array.from(document.querySelectorAll(".toc-list a[href^='#']"));
  if (tocLinks.length > 0 && "IntersectionObserver" in window) {
    const sections = tocLinks
      .map((a) => document.querySelector(a.getAttribute("href")))
      .filter(Boolean);

    const observer = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            const id = "#" + entry.target.id;
            tocLinks.forEach((link) => {
              link.classList.toggle("active", link.getAttribute("href") === id);
            });
          }
        });
      },
      { rootMargin: "-76px 0px -65% 0px", threshold: 0.01 }
    );
    sections.forEach((sec) => observer.observe(sec));
  }

  // 3. Copy-to-Clipboard buttons (Code blocks, Commit messages, Mermaid source)
  document.addEventListener("click", async (e) => {
    const btn = e.target.closest("[data-copy]");
    if (!btn) return;

    const targetSelector = btn.getAttribute("data-copy-target");
    let text = btn.getAttribute("data-copy-text") || "";
    if (targetSelector) {
      const target = document.querySelector(targetSelector);
      if (target) text = target.textContent.trim();
    } else if (!text) {
      const block = btn.closest(".code-block");
      const codeEl = block ? block.querySelector("pre") : null;
      if (codeEl) text = codeEl.textContent.trim();
    }

    if (!text) return;
    const original = btn.textContent;
    try {
      await navigator.clipboard.writeText(text);
      btn.textContent = "Đã copy!";
    } catch {
      const ta = document.createElement("textarea");
      ta.value = text;
      ta.style.position = "fixed";
      ta.style.opacity = "0";
      document.body.appendChild(ta);
      ta.select();
      document.execCommand("copy");
      document.body.removeChild(ta);
      btn.textContent = "Đã copy!";
    }
    setTimeout(() => {
      btn.textContent = original;
    }, 1500);
  });

  // 4. Generic Filter + Search Engine for tables/cards
  function bindFilterRoot(root) {
    const id = root.getAttribute("data-filter-root");
    const pills = Array.from(root.querySelectorAll(`[data-filter-group="${id}"]`));
    const searchInput = root.querySelector(`[data-filter-search="${id}"]`);
    const countEl = root.querySelector(`[data-filter-count="${id}"]`);
    let activeFilter = "all";

    function applyFilters() {
      const items = Array.from(root.querySelectorAll(`[data-filter-item="${id}"]`));
      const q = (searchInput ? searchInput.value : "").trim().toLowerCase();
      let shown = 0;

      items.forEach((item) => {
        const tags = (item.getAttribute("data-tags") || "").toLowerCase().split(/\s+/).filter(Boolean);
        const text = item.textContent.toLowerCase();
        const matchesTag = activeFilter === "all" || tags.includes(activeFilter.toLowerCase());
        const matchesQuery = !q || text.includes(q);
        const visible = matchesTag && matchesQuery;
        item.classList.toggle("hidden", !visible);
        if (visible) shown++;
      });

      if (countEl) {
        countEl.textContent = `Hiển thị ${shown} / ${items.length} mục`;
      }
    }

    pills.forEach((pill) => {
      pill.addEventListener("click", () => {
        activeFilter = pill.getAttribute("data-filter-value") || "all";
        pills.forEach((p) => p.setAttribute("aria-pressed", String(p === pill)));
        applyFilters();
      });
    });

    if (searchInput) {
      searchInput.addEventListener("input", applyFilters);
    }

    root.addEventListener("foodhub:refilter", applyFilters);
    applyFilters();
  }

  // 5. Auto-enhance large Reference Tables in bao-cao-foodhub.html (API 67 & Error 45) for fast dev lookup
  function autoEnhanceReportTables() {
    document.querySelectorAll(".table-caption").forEach((cap) => {
      const text = cap.textContent || "";
      const wrap = cap.nextElementSibling;
      if (!wrap || !wrap.classList.contains("table-wrap")) return;
      const rows = Array.from(wrap.querySelectorAll("tbody tr"));
      if (rows.length < 25) return;

      const isApiTable = /67\s*API|hợp đồng.*api|điểm cuối/i.test(text);
      const isErrTable = /mã lỗi/i.test(text);
      if (!isApiTable && !isErrTable) return;

      const rootId = isApiTable ? "report-api" : "report-err";
      const container = document.createElement("div");
      container.setAttribute("data-filter-root", rootId);

      const pillsHtml = isApiTable
        ? `<button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="all" aria-pressed="true">Tất cả (${rows.length})</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="get">GET</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="post">POST</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="put">PUT</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="delete">DELETE</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="admin">Admin</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="customer">Customer</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="owner">Owner</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="shipper">Shipper</button>`
        : `<button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="all" aria-pressed="true">Tất cả (${rows.length})</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="400">400</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="401">401</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="403">403</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="404">404</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="409">409</button>
           <button type="button" class="filter-pill" data-filter-group="${rootId}" data-filter-value="429">429</button>`;

      const placeholder = isApiTable
        ? "Tìm /api/..., voucher, dispute, auth... (nhấn /)"
        : "Tìm mã lỗi (VOUCHER, DISPUTE, LOCKED...)";

      rows.forEach((tr) => {
        const rowText = tr.textContent.toLowerCase();
        const tags = [];
        if (isApiTable) {
          ["get", "post", "put", "delete"].forEach((m) => { if (new RegExp(`\\b${m}\\b`).test(rowText)) tags.push(m); });
          if (rowText.includes("admin")) tags.push("admin");
          if (rowText.includes("customer") || rowText.includes("khách")) tags.push("customer");
          if (rowText.includes("owner") || rowText.includes("quán")) tags.push("owner");
          if (rowText.includes("shipper")) tags.push("shipper");
        } else {
          ["400", "401", "403", "404", "409", "429", "500"].forEach((s) => { if (rowText.includes(s)) tags.push(s); });
        }
        tr.setAttribute("data-filter-item", rootId);
        tr.setAttribute("data-tags", tags.join(" "));
      });

      container.innerHTML = `<div class="toolbar"><div class="filter-group">${pillsHtml}</div><input type="search" class="search-input" data-filter-search="${rootId}" placeholder="${placeholder}" aria-label="Tìm kiếm bảng"></div><p class="result-count" data-filter-count="${rootId}" aria-live="polite"></p>`;
      wrap.parentNode.insertBefore(container, wrap);
      container.appendChild(wrap);
    });
  }

  autoEnhanceReportTables();
  document.querySelectorAll("[data-filter-root]").forEach(bindFilterRoot);

  // 6. Keyboard shortcut "/" focuses first visible search input
  document.addEventListener("keydown", (e) => {
    if (e.key === "/" && !["INPUT", "TEXTAREA", "SELECT"].includes(document.activeElement?.tagName || "")) {
      const search = document.querySelector(".search-input");
      if (search) {
        e.preventDefault();
        search.focus();
      }
    }
  });

  // 7. Copy rich HTML section directly into Microsoft Word
  document.addEventListener("click", async (e) => {
    const btn = e.target.closest("[data-copy-word]");
    if (!btn) return;
    const selector = btn.getAttribute("data-copy-word");
    const target = document.querySelector(selector);
    if (!target) return;

    const original = btn.textContent;
    const clone = target.cloneNode(true);
    clone.querySelectorAll(".diagram-source, .toolbar, .result-count, .copy-btn, .diagram-toolbar button").forEach((el) => el.remove());

    try {
      if (window.ClipboardItem && navigator.clipboard && navigator.clipboard.write) {
        const htmlBlob = new Blob([clone.innerHTML], { type: "text/html" });
        const textBlob = new Blob([clone.innerText], { type: "text/plain" });
        await navigator.clipboard.write([new ClipboardItem({ "text/html": htmlBlob, "text/plain": textBlob })]);
      } else {
        await navigator.clipboard.writeText(clone.innerText);
      }
      btn.textContent = "Đã copy - dán thẳng vào Word!";
    } catch {
      const range = document.createRange();
      range.selectNodeContents(target);
      const sel = window.getSelection();
      sel.removeAllRanges();
      sel.addRange(range);
      document.execCommand("copy");
      sel.removeAllRanges();
      btn.textContent = "Đã copy - dán thẳng vào Word!";
    }
    setTimeout(() => {
      btn.textContent = original;
    }, 2200);
  });

  // 8. Initialize Mermaid if loaded on the page (Monochrome academic UML 2.5 theme)
  if (typeof window.mermaid !== "undefined") {
    window.mermaid.initialize({
      startOnLoad: true,
      theme: "base",
      securityLevel: "loose",
      themeVariables: {
        background: "#ffffff",
        mainBkg: "#ffffff",
        primaryColor: "#ffffff",
        primaryTextColor: "#0f172a",
        primaryBorderColor: "#1e293b",
        lineColor: "#1e293b",
        secondaryColor: "#f8fafc",
        secondaryBorderColor: "#1e293b",
        tertiaryColor: "#f1f5f9",
        tertiaryBorderColor: "#334155",
        clusterBkg: "#f8fafc",
        clusterBorder: "#475569",
        edgeLabelBackground: "#ffffff",
        actorBkg: "#ffffff",
        actorBorder: "#0f172a",
        actorTextColor: "#0f172a",
        actorLineColor: "#334155",
        signalColor: "#0f172a",
        signalTextColor: "#0f172a",
        labelBoxBkgColor: "#f1f5f9",
        labelBoxBorderColor: "#1e293b",
        labelTextColor: "#0f172a",
        loopTextColor: "#0f172a",
        noteBkgColor: "#eef5fb",
        noteBorderColor: "#4682b4",
        noteTextColor: "#0f172a",
        classText: "#0f172a",
        fontFamily: "Inter, Segoe UI, system-ui, sans-serif",
        fontSize: "13.5px",
      },
    });
  }

  // 9. Reading Progress Bar (top bar indicator)
  const progressBar = document.createElement("div");
  progressBar.className = "scroll-progress";
  progressBar.setAttribute("aria-hidden", "true");
  document.body.appendChild(progressBar);

  let ticking = false;
  function updateScrollProgress() {
    const docEl = document.documentElement;
    const maxScroll = docEl.scrollHeight - window.innerHeight;
    const ratio = maxScroll > 0 ? Math.min(1, Math.max(0, window.scrollY / maxScroll)) : 0;
    progressBar.style.transform = `scaleX(${ratio.toFixed(4)})`;
    ticking = false;
  }
  window.addEventListener("scroll", () => {
    if (!ticking) {
      ticking = true;
      window.requestAnimationFrame(updateScrollProgress);
    }
  }, { passive: true });
  updateScrollProgress();

  // 10. Subtle Scroll-Reveal Animations for Below-the-Fold Cards & Diagrams
  const prefersReduced = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  if (!prefersReduced && "IntersectionObserver" in window) {
    const revealTargets = Array.from(document.querySelectorAll(".section-card, .nav-card, .inv-card, .diagram-box, .progress-card"));
    const revealObserver = new IntersectionObserver((entries, obs) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add("fh-revealed");
          obs.unobserve(entry.target);
        }
      });
    }, { rootMargin: "0px 0px -32px 0px", threshold: 0.01 });

    revealTargets.forEach((el) => {
      const rect = el.getBoundingClientRect();
      if (rect.top > window.innerHeight * 0.94) {
        el.classList.add("fh-reveal");
        revealObserver.observe(el);
      }
    });

    // Anchor navigation / hash jump should reveal immediately
    document.addEventListener("click", (e) => {
      if (e.target.closest("a[href^='#']")) {
        document.querySelectorAll(".fh-reveal:not(.fh-revealed)").forEach((el) => el.classList.add("fh-revealed"));
      }
    });
  }
})();
