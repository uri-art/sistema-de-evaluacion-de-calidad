(() => {
    "use strict";
    const shell = document.getElementById("app-shell");
    const sidebar = document.getElementById("sidebar");
    const workspace = document.querySelector(".workspace");
    const toggle = document.getElementById("menu-toggle");
    const backdrop = document.getElementById("sidebar-backdrop");
    const media = window.matchMedia("(max-width: 900px)");
    let collapsed = false;
    let mobileOpen = false;
    try { collapsed = localStorage.getItem("sigec.sidebar.collapsed") === "true"; } catch {}
    function render() {
        const mobile = media.matches;
        shell.classList.toggle("is-collapsed", !mobile && collapsed);
        shell.classList.toggle("is-mobile-open", mobile && mobileOpen);
        backdrop.hidden = !mobile || !mobileOpen;
        document.body.classList.toggle("mobile-lock", mobile && mobileOpen);
        sidebar.inert = mobile && !mobileOpen;
        workspace.inert = mobile && mobileOpen;
        toggle.setAttribute("aria-expanded", String(mobile ? mobileOpen : !collapsed));
        toggle.setAttribute("aria-label", mobile ? "Abrir menú" : collapsed ? "Expandir menú" : "Contraer menú");
    }
    function closeMobile(restoreFocus = true) {
        mobileOpen = false;
        render();
        if (restoreFocus) toggle.focus();
    }
    toggle.addEventListener("click", () => {
        if (media.matches) {
            mobileOpen = !mobileOpen;
            render();
            if (mobileOpen) sidebar.querySelector("a").focus();
        } else {
            collapsed = !collapsed;
            try { localStorage.setItem("sigec.sidebar.collapsed", String(collapsed)); } catch {}
            render();
        }
    });
    backdrop.addEventListener("click", () => closeMobile());
    media.addEventListener("change", () => { mobileOpen = false; render(); });
    document.addEventListener("keydown", e => {
        if (e.key === "Escape") {
            if (mobileOpen) closeMobile();
            else document.querySelectorAll(".header-popover[open]").forEach(p => { p.open = false; p.querySelector("summary").focus(); });
        }
        if (e.key === "Tab" && mobileOpen) {
            const links = [...sidebar.querySelectorAll("a"), backdrop];
            if (e.shiftKey && document.activeElement === links[0]) { e.preventDefault(); links.at(-1).focus(); }
            else if (!e.shiftKey && document.activeElement === links.at(-1)) { e.preventDefault(); links[0].focus(); }
        }
    });
    document.querySelectorAll(".header-popover").forEach(pop => pop.addEventListener("toggle", () => {
        if (pop.open) document.querySelectorAll(".header-popover[open]").forEach(other => { if (other !== pop) other.open = false; });
    }));
    document.addEventListener("click", e => document.querySelectorAll(".header-popover[open]").forEach(p => { if (!p.contains(e.target)) p.open = false; }));
    render();

    const test = document.getElementById("connection-test");
    const status = document.getElementById("connection-message");
    if (test && status) {
        test.addEventListener("click", async () => {
            test.disabled = true;
            status.classList.remove("connection-ok", "connection-error");
            status.textContent = "Comprobando conexión…";
            const controller = new AbortController();
            const timeout = setTimeout(() => controller.abort(), 15000);
            try {
                const response = await fetch(test.dataset.url, { cache: "no-store", headers: { Accept: "application/json" }, signal: controller.signal });
                if (!response.ok) throw new Error("HTTP");
                const data = await response.json();
                const connected = data.conectado === true;
                status.textContent = connected ? "SQL Server conectado." : (typeof data.mensaje === "string" ? data.mensaje : "No se pudo conectar.");
                status.classList.add(connected ? "connection-ok" : "connection-error");
            } catch {
                status.textContent = "No se pudo comprobar la conexión. Revisa SQL Server y User Secrets.";
                status.classList.add("connection-error");
            } finally {
                clearTimeout(timeout);
                test.disabled = false;
            }
        });
    }
})();
