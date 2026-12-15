/* ==========================================================================
   Vision Print ERP – vp.js
   Small vanilla-JS helpers only. No dependencies.
   Include once per page:  <script src="Sytles/vp.js"></script>
   ========================================================================== */

/* Password show/hide toggle.
   Usage: <span class="vp-eye-toggle" onclick="vpTogglePassword('<%= txtVCUSPSWD.ClientID %>')"></span>
   or with ClientIDMode="Static": vpTogglePassword('txtVCUSPSWD')            */
function vpTogglePassword(id) {
    var el = document.getElementById(id);
    if (!el) { return; }
    el.type = (el.type === "password") ? "text" : "password";
}

/* Mobile sidebar drawer toggle.
   Toggles .open on #vpSideMenu (and .vp-sidebar-open on <body> for overlays).
   CSS hook: .vp-sidebar.open { left: 0 }  (see Styles.css responsive section) */
function vpSidebarToggle() {
    var sb = document.getElementById("vpSideMenu");
    if (sb) { sb.classList.toggle("open"); }
    document.body.classList.toggle("vp-sidebar-open");
}

/* Shell nav toggle (vp-erp-shell pattern): toggles .vpNavOpen on <body>,
   which the shell CSS uses to slide .vpSidebar in and show .vpOverlay. */
function vpToggleNav() {
    document.body.classList.toggle("vpNavOpen");
    var sb = document.getElementById("vpSideMenu");
    if (sb) { sb.classList.toggle("open"); }
    document.body.classList.toggle("vp-sidebar-open");
}

/* Simple modal helpers.
   Markup: <div class="vp-modal-overlay" id="myModal" style="display:none">…</div>
   Open:   vpModalOpen('myModal')   Close: vpModalClose('myModal')          */
function vpModalOpen(id) {
    var el = document.getElementById(id);
    if (el) { el.style.display = "flex"; }
}
function vpModalClose(id) {
    var el = document.getElementById(id);
    if (el) { el.style.display = "none"; }
}

/* Marks .vp-amount cells containing a negative value with .vp-amount-negative.
   Usage: vpAmountNegatives()  (call after DOM ready / grid render)         */
function vpAmountNegatives() {
    var cells = document.querySelectorAll(".vp-amount");
    for (var i = 0; i < cells.length; i++) {
        if (cells[i].textContent.indexOf("-") !== -1) {
            cells[i].classList.add("vp-amount-negative");
        }
    }
}

/* Status pills: wraps whole-cell status text in .vp-pill .vp-status-*.
   Display-only – cell text/values are not altered. Runs on DOM ready;
   call again after RadAjax grid updates if needed.                  */
var VP_STATUS_MAP = {
    "entered":     "vp-status-inprogress",
    "completed":   "vp-status-completed",
    "complete":    "vp-status-completed",
    "printing":    "vp-status-printing",
    "print":       "vp-status-printing",
    "on hold":     "vp-status-cancelled",
    "hold":        "vp-status-cancelled",
    "reversed":    "vp-status-cancelled",
    "cancelled":   "vp-status-cancelled",
    "canceled":    "vp-status-cancelled",
    "pending":     "vp-status-pending",
    "active":      "vp-status-inprogress",
    "inactive":    "vp-status-onhold",
    "closed":      "vp-status-onhold"
};
function vpStatusPills() {
    var cells = document.querySelectorAll("#vpContent .RadGrid .rgRow td, #vpContent .RadGrid .rgAltRow td");
    for (var i = 0; i < cells.length; i++) {
        var td = cells[i];
        if (td.querySelector(".vp-pill") || td.children.length > 1) { continue; }
        var text = td.textContent.replace(/\s+/g, " ").trim().toLowerCase();
        var cls = VP_STATUS_MAP[text];
        if (!cls) { continue; }
        td.innerHTML = '<span class="vp-pill ' + cls + '">' +
            td.textContent.replace(/</g, "&lt;").trim() + "</span>";
    }
}

/* Sidebar title: shows the top-level module that contains the selected node.
   RadTreeView renders each depth as a nested <table>; depth = ancestor table
   count inside #vpSideMenu. The module is the last depth-0 node before the
   selected node in document order. */
function vpTreeDepth(el, boundary) {
    var d = 0, n = el;
    while (n && n !== boundary) {
        if (n.tagName === "TABLE") { d++; }
        n = n.parentElement;
    }
    return d;
}
function vpUpdateSideTitle(side) {
    var t = document.getElementById("vpSideTitle");
    if (!t || !side) { return; }
    var sel = side.querySelector(".rtSelected .rtTxt") || side.querySelector(".rtIn.rtSelected .rtTxt");
    if (!sel) { t.textContent = "Modules"; return; }
    var all = side.querySelectorAll(".rtTxt");
    var idx = -1, minDepth = Infinity;
    for (var i = 0; i < all.length; i++) {
        var d = vpTreeDepth(all[i], side);
        if (d < minDepth) { minDepth = d; }
        if (all[i] === sel) { idx = i; }
    }
    if (idx < 0) { t.textContent = sel.textContent.trim(); return; }
    var module = null;
    for (var j = idx; j >= 0; j--) {
        if (vpTreeDepth(all[j], side) === minDepth) { module = all[j]; break; }
    }
    t.textContent = module ? module.textContent.replace(/\s+/g, " ").trim() : "Modules";
}

/* Breadcrumb: "Home › <selected tree node>" (vpCrumbs markup).
   Reads the selected RadTreeView node text from #vpSideMenu on DOM ready.
   Node clicks cause a postback, so the crumb refreshes automatically.   */
function vpUpdateBreadcrumb() {
    var bc = document.getElementById("vpBreadcrumb");
    var side = document.getElementById("vpSideMenu");
    vpUpdateSideTitle(side);
    if (!bc) { return; }
    var sel = side ? (side.querySelector(".rtSelected .rtTxt")
           || side.querySelector(".rtIn.rtSelected .rtTxt")
           || side.querySelector(".rtTxt")) : null;
    var node = sel ? sel.textContent.replace(/\s+/g, " ").trim() : "";
    bc.innerHTML = "";
    var home = document.createElement("a");
    home.className = "vp-breadcrumb-home";
    home.textContent = "Home";
    bc.appendChild(home);
    if (node) {
        var sep = document.createElement("span");
        sep.className = "vp-breadcrumb-sep vpCrumbs__sep";
        sep.innerHTML = "&rsaquo;";
        var cur = document.createElement("span");
        cur.className = "vp-breadcrumb-current vpCrumbs__now";
        cur.textContent = node;
        bc.appendChild(sep);
        bc.appendChild(cur);
    }
}
/* Dashboard: builds the KPI cards + period banner from the rendered summary
   grid (PARTICULARS / AMOUNT rows produced by spDashboard). Display-only –
   reads cell text, never alters data or logic. No-ops off the Dashboard.  */
function vpDashboard() {
    var grid = document.getElementById("oRadGrid");
    if (!grid) { return; }

    var hero = document.getElementById("vpDashHero");
    if (hero) {
        var now = new Date();
        var first = new Date(now.getFullYear(), now.getMonth(), 1);
        var last = new Date(now.getFullYear(), now.getMonth() + 1, 0);
        var work = 0;
        for (var d = new Date(first); d <= last; d.setDate(d.getDate() + 1)) {
            var wd = d.getDay();
            if (wd !== 0 && wd !== 6) { work++; }
        }
        var fmt = function (x) {
            return x.getDate() + " " + x.toLocaleString("en", { month: "short" }) + " " + x.getFullYear();
        };
        hero.innerHTML = '<span class="vp-dash-hero-label">Dashboard</span>' +
            '<span class="vp-dash-hero-period">From ' + fmt(first) +
            ' To ' + fmt(last) + " · " + work + " Working Days</span>";
    }

    var host = document.getElementById("vpKpiRow");
    if (!host) { return; }

    var items = [];
    var rows = grid.getElementsByTagName("tr");
    for (var i = 0; i < rows.length; i++) {
        var tds = rows[i].getElementsByTagName("td");
        if (tds.length < 3) { continue; }
        var p = tds[1].textContent.replace(/\s+/g, " ").trim();
        var n = parseFloat(tds[2].textContent.replace(/[^\d.\-]/g, ""));
        if (p && !isNaN(n)) { items.push({ name: p, value: n }); }
    }
    if (!items.length) { return; }

    var find = function (re) {
        for (var j = 0; j < items.length; j++) {
            if (re.test(items[j].name)) { return items[j]; }
        }
        return null;
    };
    var num = function (x) {
        return x.toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    };
    var card = function (label, value) {
        return '<div class="vp-kpi"><span class="vp-kpi-label">' + label + '</span>' +
            '<span class="vp-kpi-value' + (value < 0 ? ' vp-kpi-neg' : '') + '">' +
            num(value) + "</span></div>";
    };

    var inc = find(/income/i), exp = find(/expense/i),
        rec = find(/receivable/i), pay = find(/payable/i),
        dif = find(/difference|net\s*(profit|loss)?|profit/i);

    var html = "";
    if (inc) { html += card("Income", inc.value); }
    if (exp) { html += card("Expense", exp.value); }
    var dVal = dif ? dif.value : ((inc ? inc.value : 0) - (exp ? exp.value : 0));
    html += card("Difference", dVal);
    var bal = rec || pay;
    if (bal) { html += card(bal === rec ? "Receivable" : "Payable", bal.value); }
    host.innerHTML = html;
}
if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", function () {
        vpUpdateBreadcrumb();
        vpStatusPills();
        vpDashboard();
    });
} else {
    vpUpdateBreadcrumb();
    vpStatusPills();
    vpDashboard();
}
if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        vpDashboard();
    });
}
