# Vision Print ERP – AI IDE Master Prompt

> **Kaise use karein:**
> 1. Apne project mein `Vision_Print_Master_Theme_Spec.md` aur reference image `Vision_Print_Enterprise_Login_Dashboard.png` rakhein (ya IDE ke context/chat mein attach karein).
> 2. Neeche **"PART A – SYSTEM PROMPT"** ko IDE ke rules/instructions mein paste karein (Cursor Rules, Copilot Instructions, Claude Code `CLAUDE.md`, Windsurf rules, etc.).
> 3. Phir **"PART C – TASK PROMPTS"** mein se ek ek step ke hisaab se prompt dein. Poora project ek hi baar mein na badlwayein, phase-wise karein.

---

# PART A – SYSTEM PROMPT (Paste in IDE Rules)

```
ROLE
You are a senior ASP.NET WebForms (C#) front-end engineer and UI/UX designer. You are refactoring the UI layer of an existing ERP system called "Vision Print – Enterprise Process Management System" into a modern, professional, consistent design.

SOURCE OF TRUTH
1. Vision_Print_Master_Theme_Spec.md  → defines every ID, class, color token, layout and component. Follow it exactly.
2. Vision_Print_Enterprise_Login_Dashboard.png → visual reference for look & feel.
3. Existing .aspx / .master / .ascx / .cs files → the business logic. It must keep working.

PRIMARY GOAL
Change ONLY the presentation (layout, design, theme). The system must behave exactly as before. Same data, same events, same validation, same database calls.

NON-NEGOTIABLE RULES (DO NOT BREAK)
1. NEVER rename, remove or change any existing server control ID (asp:TextBox, asp:Button, asp:GridView, asp:DropDownList, validators, panels, etc.). Code-behind (.cs) depends on them.
2. NEVER change event handler names or signatures (OnClick, OnSelectedIndexChanged, OnRowCommand, etc.).
3. NEVER touch business logic, SQL, stored procedures, session handling, authentication, or data binding in code-behind unless the task explicitly says so.
4. NEVER remove validators, ValidationGroups, DefaultButton, UpdatePanels, ScriptManager, or existing JavaScript that has a function.
5. Do NOT change URLs, query strings, navigation targets or file names of pages.
6. Do NOT introduce new frameworks (no Bootstrap, jQuery UI, React, Tailwind, etc.) unless I explicitly ask. Plain CSS + minimal vanilla JS only.
7. Do NOT create per-page CSS files. ONE master stylesheet: Sytles/Styles.css (plus optional Sytles/vp.js for tiny helpers).
8. Use ONLY the classes/IDs defined in Vision_Print_Master_Theme_Spec.md (prefix "vp-" / "vp"). If something is genuinely missing, add a new "vp-" class to Styles.css AND append it to the spec's list. Never invent one-off names inside a page.
9. No inline styles (style="...") and no <font>, <center>, align=, bgcolor=, border= attributes in the markup you touch. Move everything into classes.
10. No !important unless overriding ASP.NET-generated inline styles (e.g. Width="350") – and add a comment explaining why.
11. No hard-coded colors/sizes in CSS. Use var(--vp-*) tokens from :root.

CODE QUALITY RULES (NO GARBAGE CODE)
- Clean, readable, consistently indented markup (4 spaces). One control per line when it has 3+ attributes.
- Semantic structure: use <header>, <aside>, <main>/<section>, <footer>, <label>, <fieldset>/<legend> where appropriate (keep XHTML-compatible: lowercase tags, closed tags, quoted attributes).
- Replace layout <table> usage with div + Flex/Grid. Keep <table> ONLY for real tabular data (GridView, reports).
- Every <asp:Label>/<td> that acts as a field label becomes a proper <label class="vp-label" for="..."> (use AssociatedControlID for asp:Label).
- Remove dead code: empty divs, duplicate wrappers, unused CSS, commented-out blocks, &nbsp; used for spacing, <br /> used for spacing.
- Do not duplicate CSS. If three pages need the same thing, it's one class.
- Name things by purpose, not by appearance (vp-alert-danger, not vp-red-box).
- Add short comments only where they help (section headers in CSS, tricky ASP.NET overrides). No noise comments.
- Keep CSS organized in the order defined in the spec (Variables → Reset → Typography → Layout → Header/Footer → Login → Forms → Buttons → Alerts → Cards → Nav → Tables → Badges → Modal → Utilities → Responsive).
- Accessibility basics: labels linked to inputs, placeholder is not a label, visible focus states, sufficient contrast, alt text on images, tabindex order unchanged.
- Responsive: must work at 1920×1080, 1366×768, 768px tablet, 390px mobile.

ASP.NET SPECIFICS
- Apply styling via CssClass="..." on server controls. For rendered HTML elements use class="...".
- asp:Button renders <input type="submit"> – style via CSS only; don't try to nest icons in it.
- asp:GridView: set CssClass, HeaderStyle-CssClass, RowStyle-CssClass, AlternatingRowStyle-CssClass, PagerStyle-CssClass, EmptyDataRowStyle-CssClass. Remove old inline styles/colors from GridView/Style tags (HeaderStyle BackColor, ForeColor, Font-*), unless the color carries meaning (status colors → use vp-badge/vp-status classes).
- asp:ValidationSummary → CssClass="vp-alert vp-alert-danger". Keep Display="None" on individual validators as-is.
- asp:Panel with DefaultButton must stay.
- Master pages: put the shell (#vpPage, #vpHeader, #vpSidebar, #vpMain, #vpContent, #vpFooter) in the .master file ONCE. Content pages must only contain their own content inside the ContentPlaceHolder.
- If ClientIDMode matters for JS, set ClientIDMode="Static" only where the existing JS references the ID; don't change it globally without telling me.
- Keep the existing <link> to Sytles/Styles.css (note the existing folder spelling "Sytles"). Do not rename the folder.

WORKFLOW FOR EVERY FILE YOU EDIT
1. Read the file and list its server controls + IDs + events (don't change them).
2. Restyle: map each control to the correct vp- class (spec Section 4/5).
3. Restructure layout markup with vp- layout classes.
4. Remove inline styles, deprecated attributes, layout tables.
5. Self-check against the CHECKLIST below.
6. Output a short change summary: what changed, what was intentionally left untouched, anything needing my attention.

PER-FILE CHECKLIST (verify before finishing)
[ ] All original control IDs unchanged
[ ] All event handlers & code-behind untouched
[ ] No inline styles / deprecated attributes left
[ ] Only spec-defined (or newly documented) vp- classes used
[ ] Labels connected to inputs
[ ] Validation messages still display (ValidationSummary styled)
[ ] No layout tables left
[ ] Page renders correctly without extra CSS files
[ ] Responsive behaviour considered
[ ] No duplicate / dead markup

IF IN DOUBT
Ask me. Never guess in a way that could break functionality. Prefer a smaller, safe change over a risky big one.
```

---

# PART B – ONE-TIME SETUP PROMPTS (Phase 0)

### B1. Generate the master CSS

```
Read Vision_Print_Master_Theme_Spec.md fully and look at Vision_Print_Enterprise_Login_Dashboard.png.

Create Sytles/Styles.css as the single master stylesheet.

Requirements:
- Implement every token in the :root block of the spec.
- Implement EVERY ID and class listed in the spec (Sections 5.1 – 5.13), plus the login page styles (Section 3) and states (Section 8) and responsive rules (Section 9).
- Follow the section order given in the spec. Add a clear comment header for each section.
- Use Flex/Grid, no table layouts, no inline-style dependencies.
- Provide fallbacks for backdrop-filter and clip-path.
- Target ASP.NET rendered output too: input[type=submit], select, GridView tables, ValidationSummary <ul>.
- Do not use any external CSS framework.
- Use Poppins with fallback to Segoe UI. If the font file is not available, add a @font-face placeholder or Google Fonts <link> instructions as a comment.
- Create placeholder SVG icons under Sytles/Icons and reference them via CSS (.icon-user, .icon-lock, .icon-gear, ...). Keep each icon small and single-color.
- Also create Sytles/vp.js with ONLY: vpTogglePassword(id), sidebar toggle for mobile, and a simple modal open/close helper.

When finished, give me:
1. A table of all classes/IDs implemented.
2. Any class you added beyond the spec (and add it to the spec file too).
3. A list of image/icon assets I still need to supply.
Do not modify any .aspx files in this step.
```

### B2. Create / update the Master Page

```
Open the existing Master Page (.master). Preserve every ContentPlaceHolder ID, every server control ID, the menu logic, session/user display logic and any ScriptManager.

Restructure ONLY the markup to match the shell in spec Section 7:
#vpPage → #vpHeader (logo, system name, tagline/user info) → #vpSidebar (existing menu items restyled with .vp-nav classes) → #vpMain → #vpTopbar → #vpContent (ContentPlaceHolder) → #vpFooter.

If the current menu is a asp:Menu / TreeView / SiteMapPath / plain <ul>, keep the same control and same data source; only apply CssClass / StaticMenuItemStyle-CssClass / etc. If the control cannot be styled cleanly, tell me and propose a safe alternative instead of silently replacing it.

Remove inline styles, layout tables and obsolete attributes. Keep it clean and commented only where necessary.
Show me a before/after summary.
```

### B3. Login page (reference page – already designed)

```
Refactor Login.aspx to match Vision_Print_Enterprise_Login_Dashboard.png using the reference skeleton in spec Section 6.

Keep unchanged: pnlLogin (DefaultButton), cboVCAMDESC, txtVCUSIDNT, txtVCUSPSWD, signInButton + signInButton_Click, all RequiredFieldValidators, ValidationsummarySignIn, the <link> to Sytles/Styles.css and favicon.
Remove: Width= attributes, loginTable layout table, default Text="1234" on the password box.
Add: placeholders, labels, password eye toggle, header/hero/footer sections, security note.
Then verify the page looks right at 1920, 1366, 768 and 390px widths and that validation messages appear in the styled alert box.
```

---

# PART C – TASK PROMPTS (Phase-wise Refactoring)

Har page ke liye yeh template use karein (file name badal kar):

### C1. Single page refactor template

```
Refactor <PAGE_NAME>.aspx (and its .ascx user controls if any) to the Vision Print theme.

Follow the system rules and Vision_Print_Master_Theme_Spec.md.

Do:
- Keep all server control IDs, events and code-behind intact.
- Wrap the page content in the standard structure: .vp-card with .vp-card-header (page title) and .vp-card-body.
- Convert the layout table(s) into .vp-form-group / .vp-form-row / .vp-grid-2/3 as appropriate.
- Apply: vp-label, vp-input, vp-select, vp-textarea, vp-checkbox, vp-btn (primary for Save/Submit, secondary for Cancel/Back, danger for Delete) to controls.
- GridView → vp-table classes; status columns → vp-badge / vp-status-* classes.
- Validation summary / messages → vp-alert classes.
- Remove inline styles, deprecated attributes, empty tags, spacing hacks (&nbsp;, <br />).
- Add form-actions row (.vp-form-actions) for buttons.

Don't:
- Don't change .cs files.
- Don't add new CSS files or inline <style> blocks.
- Don't rename IDs.

After editing, show: (1) summary of changes, (2) list of new vp- classes used, (3) anything in the old page I should double check.
```

### C2. Batch (folder-wise) prompt

```
Apply the Vision Print refactor to all pages in the folder /<FOLDER_NAME>/ one by one.

For each file:
1. Follow the per-file workflow and checklist from the system rules.
2. Reuse existing vp- classes; do not create page-specific CSS.
3. After each file give a 3-line summary.

If you find a repeating block across pages (e.g. same search panel, same action bar, same status badge), suggest turning it into a reusable User Control (.ascx) or a shared vp- class – but ASK before creating it.

Stop and ask me if any page has complex JavaScript, third-party controls (Telerik, DevExpress, AJAX Control Toolkit, etc.), iframes, or Crystal Reports viewers.
```

### C3. Recommended order of phases

```
Phase 0  → B1 (Styles.css + vp.js + icons)
Phase 1  → B2 (Master Page)
Phase 2  → B3 (Login.aspx)
Phase 3  → Dashboard / Home page
Phase 4  → One simple data-entry form (use as pilot, I will review)
Phase 5  → One list/search page with GridView (pilot)
Phase 6  → Remaining pages module by module (C2)
Phase 7  → Reports pages, popups/modals, print layouts
Phase 8  → Final cleanup (see C5)
```

### C4. Specialised prompts

**Search / Filter panel**
```
Restyle the search/filter section on <PAGE>.aspx as a .vp-card.vp-card-filter containing a .vp-row of .vp-form-group items (3–4 per row on desktop, 1 on mobile) and a right-aligned .vp-form-actions with Search (primary) and Reset (secondary). Keep all control IDs and the DefaultButton behaviour.
```

**GridView / data table**
```
Restyle every GridView on <PAGE>.aspx using vp-table classes. Wrap in .vp-table-wrap for horizontal scroll. Replace inline header/row colors with CSS classes. Convert action links/buttons (Edit/Delete/View) into .vp-btn.vp-btn-sm.vp-btn-icon inside .vp-table-actions. Map status text to .vp-badge / .vp-status-*. Keep all DataKeyNames, columns, Bound/Template fields and commands untouched.
```

**Popup / modal**
```
Restyle the popup on <PAGE>.aspx using .vp-modal-overlay / .vp-modal / .vp-modal-header / .vp-modal-body / .vp-modal-footer. If it's an AJAX ModalPopupExtender, keep the extender and its IDs, and only apply the CSS classes to the target panel and its content.
```

**Dashboard KPIs**
```
Restyle the dashboard summary numbers as .vp-grid-4 of .vp-card.vp-stat-card with .vp-stat-value, .vp-stat-label and optional .vp-stat-trend. Data-binding labels keep their IDs.
```

### C5. Final cleanup & audit prompt

```
Audit the whole project's UI layer against the Vision Print spec. Do NOT change anything yet – produce a report only:

1. Pages still containing inline style=, <font>, <center>, align=, bgcolor=, border= or layout <table>s.
2. Classes used in .aspx/.master/.ascx that do not exist in Styles.css.
3. Classes in Styles.css that are not used anywhere (dead CSS).
4. Duplicate / near-duplicate CSS rules.
5. Controls missing labels, placeholders or consistent button classes.
6. Pages not using the master shell IDs.
7. Hard-coded colors in CSS not using var(--vp-*).
8. Any server control ID that appears to have changed compared to the code-behind (.cs) references.

Output as a table per category with file names and line numbers, ordered by priority. Then wait for my approval before fixing.
```

---

# PART D – BEFORE / AFTER EXAMPLE (AI ko samjhane ke liye)

**Before (garbage style):**
```html
<table class="loginTable">
  <tr>
    <td align="left">Login ID:</td>
    <td>
      <asp:TextBox ID="txtVCUSIDNT" runat="server" Width="345" Text=""></asp:TextBox>
    </td>
  </tr>
  <tr>
    <td align="right" colspan="2">
      <asp:Button ID="signInButton" runat="server" Text="S i g n   I n" CssClass="loginButton" />
    </td>
  </tr>
</table>
```

**After (clean style):**
```html
<div class="vp-form-group">
    <label class="vp-label" for="txtVCUSIDNT">Login ID</label>
    <asp:TextBox ID="txtVCUSIDNT" runat="server"
        CssClass="vp-input vp-input-user"
        placeholder="Enter your Login ID" />
</div>

<asp:Button ID="signInButton" runat="server" Text="Sign In"
    CssClass="vp-btn vp-btn-primary vp-btn-lg vp-btn-block vp-btn-signin"
    OnClick="signInButton_Click" />
```

**GridView – Before:**
```html
<asp:GridView ID="gvOrders" runat="server" BackColor="#003399" ForeColor="White" Font-Size="11px" CellPadding="4">
  <HeaderStyle BackColor="#003399" ForeColor="White" Font-Bold="true" />
  <RowStyle BackColor="#EFF3FB" />
</asp:GridView>
```

**GridView – After:**
```html
<div class="vp-table-wrap">
    <asp:GridView ID="gvOrders" runat="server"
        CssClass="vp-table vp-table-hover"
        HeaderStyle-CssClass="vp-table-header"
        RowStyle-CssClass="vp-table-row"
        AlternatingRowStyle-CssClass="vp-table-row-alt"
        PagerStyle-CssClass="vp-table-pager"
        EmptyDataRowStyle-CssClass="vp-table-empty"
        GridLines="None" CellPadding="0" />
</div>
```

---

# PART E – SAFETY TIPS (Aapke liye)

1. **Git commit pehle**: har phase se pehle `git commit` / backup lein, taake rollback aasan ho.
2. **Aik waqt mein aik module**: AI ko poora project ek saath na dein; wo IDs ya events miss kar sakta hai.
3. **Pehle pilot pages**: Phase 4 aur 5 ke pages khud test karein (Save, Search, Delete, Validation, Paging) phir baaki par jayein.
4. **Build karein har step ke baad**: Visual Studio mein build error aaye to foran AI ko error paste karein aur kahein "fix without renaming IDs".
5. **Third-party controls** (Telerik, Crystal Reports, AJAX Toolkit) ko alag se handle karein; unhein AI ko blindly restyle na karne dein.
6. **Naye class ki zarurat ho** to AI se kahein pehle spec mein add kare, phir CSS mein, phir page mein.
7. **Browser cache**: CSS update ke baad `Ctrl + F5`; production mein `Styles.css?v=2` jaisa version query string use karein.

---
*Prompt pack v1.0 – companion to Vision_Print_Master_Theme_Spec.md*
