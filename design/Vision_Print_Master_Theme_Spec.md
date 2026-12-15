# Vision Print ERP – Master Theme Specification

**Purpose:** Yeh document ek AI ya developer ko dene ke liye hai taake woh ek single `Master.css` (`Sytles/Styles.css`) bana sakay jis se poora ERP system (ASP.NET WebForms `.aspx`) isi Login Dashboard image ke look & feel mein aa jaye.

**Reference:** `Vision_Print_Enterprise_Login_Dashboard.png` (1672 × 941, 16:9)
**Existing page:** `Login.aspx` (ASP.NET WebForms, XHTML 1.0 Transitional, `Sytles/Styles.css`)

> **Rule #1:** Neeche diye gaye IDs aur Classes *final contract* hain. HTML/ASPX pages sirf yehi names call karenge. CSS file inhi names ko style karegi. Naam change nahi hone chahiye.

---

## 1. Brand Overview

| Item | Value |
|---|---|
| Brand | **VISION PRINT** – Printing & Packaging House |
| System name | Enterprise Process Management System |
| Tagline (top right) | Streamline · Automate · Grow |
| Tagline (footer right) | Building a Smarter Enterprise |
| Headline | Smart Printing Process for a **More Productive** Business |
| Sub headline | Manage, Track and Optimize Your Printing Operations with Ease and Efficiency. |
| Style | Modern corporate, glassmorphism card, blue → magenta gradient accents, soft light-blue background, navy header/footer with curved magenta swooshes |

---

## 2. Design Tokens (CSS Variables)

Sab colors/sizes `:root` mein variables ki shakal mein hon. Pages mein kahin hard-coded color nahi.

```css
:root {
  /* Brand colors */
  --vp-blue:          #1E88E5;   /* logo top / button left */
  --vp-blue-dark:     #0A4FA8;
  --vp-navy:          #0B2A6B;   /* header/footer bar */
  --vp-navy-deep:     #08205A;
  --vp-magenta:       #E6197A;   /* logo bottom / button right */
  --vp-magenta-dark:  #C2185B;
  --vp-purple-mid:    #6A3FB5;   /* gradient midpoint */

  /* Gradients */
  --vp-gradient:        linear-gradient(90deg, #1E88E5 0%, #6A3FB5 55%, #E6197A 100%);
  --vp-gradient-vert:   linear-gradient(180deg, #1E88E5 0%, #E6197A 100%);
  --vp-gradient-navy:   linear-gradient(90deg, #0B2A6B 0%, #0A3C93 100%);

  /* Text */
  --vp-text-heading:  #0F1F4B;
  --vp-text-body:     #2B3A5C;
  --vp-text-muted:    #7A869E;   /* placeholders */
  --vp-text-on-dark:  #FFFFFF;

  /* Surfaces */
  --vp-bg-page:       #EEF3FB;   /* light bluish white */
  --vp-bg-card:       rgba(255,255,255,0.88);
  --vp-bg-input:      #F7F9FD;
  --vp-border:        #C9D6EC;
  --vp-border-focus:  #1E88E5;

  /* Status */
  --vp-success:       #1FA97A;
  --vp-warning:       #F5A623;
  --vp-danger:        #D0021B;
  --vp-danger-bg:     #FDE3E9;
  --vp-danger-border: #F6B8C6;
  --vp-info:          #1E88E5;

  /* Shape & depth */
  --vp-radius-sm:     8px;
  --vp-radius-md:     12px;
  --vp-radius-lg:     20px;
  --vp-radius-xl:     32px;      /* login card */
  --vp-radius-pill:   999px;
  --vp-shadow-sm:     0 2px 6px rgba(11,42,107,.08);
  --vp-shadow-md:     0 8px 24px rgba(11,42,107,.12);
  --vp-shadow-lg:     0 20px 50px rgba(11,42,107,.18);
  --vp-shadow-btn:    0 8px 20px rgba(230,25,122,.30);

  /* Typography */
  --vp-font:          "Poppins","Segoe UI",Tahoma,Arial,sans-serif;
  --vp-fs-xs: 12px;  --vp-fs-sm: 13px;  --vp-fs-md: 15px;
  --vp-fs-lg: 18px;  --vp-fs-xl: 24px;  --vp-fs-xxl: 34px;  --vp-fs-hero: 44px;

  /* Layout */
  --vp-header-h:      95px;
  --vp-footer-h:      75px;
  --vp-sidebar-w:     250px;
  --vp-input-h:       50px;
  --vp-btn-h:         60px;
}
```

**Font:** Poppins / Montserrat jaisa geometric sans. Weights: 400 body, 500 labels, 600 sub-headings, 700 headings.
(Google Fonts link ya local font file – dono chalega; fallback `Segoe UI`.)

---

## 3. Login Page Layout (exact as image)

Canvas 16:9. Teen horizontal zones:

```
┌───────────────────────────────────────────────────────────────┐
│ HEADER  (95px)  [Logo | VISION PRINT | System Name]  [Tagline]│  ← white-ish left, navy slanted right
├───────────────────────────────────────┬───────────────────────┤
│ HERO (left ~58%)                      │ LOGIN CARD (right ~38%)│
│  Headline (2 lines)                   │  Logo circle (overlap) │
│  Gradient underline                   │  Welcome Back          │
│  Sub text                             │  Sign in to continue.. │
│  4 feature chips (arc)                │  ─ gradient line ─     │
│  Printer image / factory background   │  Service  [dropdown]   │
│                                       │  Login ID [input]      │
│                                       │  Password [input + 👁] │
│                                       │  [error alert]         │
│                                       │  [ Sign In ] gradient  │
│                                       │  🔒 Secure enterprise  │
├───────────────────────────────────────┴───────────────────────┤
│ FOOTER (75px) navy: 🛡 Secure & Reliable | ⚡ High Performance |│
│                 🎧 Dedicated Support        Building a Smarter..│
└───────────────────────────────────────────────────────────────┘
```

### Zone details

**Page background:** blurred bright factory photo with white/blue wash overlay (`rgba(238,243,251,.85)`). Image file: `Sytles/Images/login-bg.jpg`.

**Header**
- Height 95px, left side transparent/white-ish, right side navy with diagonal slant (`clip-path` or SVG) and a magenta curved swoosh stripe between them.
- Left: circular logo (≈105px, blue→magenta gradient circle with white "VP"), vertical divider line, brand text `VISION PRINT` (bold, 36px, navy) with sub-line `Printing & Packaging House` (20px), second divider, italic system name.
- Right: italic white tagline with `·` separators + small bar-chart icon.

**Hero (left)**
- Headline 44px, weight 700, color `--vp-text-heading`; second line contains `<em class="vp-highlight">More Productive</em>` → italic, bold, magenta (`--vp-magenta`).
- Under headline: 140px × 4px gradient bar (`--vp-gradient`).
- Sub text 20px, `--vp-text-body`.
- 4 floating feature chips (white rounded square ≈ 120×95, radius 18px, soft shadow, icon in blue on top + label below): **Track Orders, Print Jobs, Production, Reports**. Chips are connected by a thin gradient arc line (blue → purple → magenta).
- Printer hero image bottom-left (`Sytles/Images/printer-hero.png`, transparent PNG).
- Bottom-left & bottom-right corners have blue/magenta curved swoosh shapes (decorative, use `::before/::after` or SVG).

**Login Card (right)**
- Width ≈ 625px (max), radius 32px (`--vp-radius-xl`), glass white (`--vp-bg-card`), `backdrop-filter: blur(12px)`, shadow `--vp-shadow-lg`, padding 40px 48px.
- Round logo (≈105px) overlaps top edge of card (negative top margin ≈ -60px) with white ring.
- Title `Welcome Back` 42px/700 navy, centered. Subtitle `Sign in to continue to your workspace` 24px, `--vp-text-body`, centered.
- Gradient line (3px) below subtitle.
- Each field: label row (icon + bold label 20px) above control.
- Controls: height 50px, radius 12px, border 1.5px `--vp-border`, bg `--vp-bg-input`, left icon inside (user icon), placeholder color `--vp-text-muted`, focus → border `--vp-border-focus` + soft blue glow.
- Dropdown: same style, custom chevron on right.
- Password: eye toggle icon on right inside input.
- Error alert: bg `--vp-danger-bg`, border `--vp-danger-border`, radius 10px, red warning triangle icon + red text.
- **Sign In button:** full width, height 60px, radius 14px, `--vp-gradient` (blue → magenta), white bold 24px text with login-arrow icon, shadow `--vp-shadow-btn`. Hover: brightness 1.08 + translateY(-1px). Active: translateY(0).
- Footer of card: horizontal lines both sides + 🔒 `Secure enterprise access` (14px muted).

**Footer bar**
- Navy `--vp-gradient-navy`, height 75px, white text 18px, 3 items with icon + divider lines; right side italic `Building a Smarter Enterprise`; magenta/blue swoosh on far right.

---

## 4. ASP.NET Control → Class Mapping (Current Login.aspx)

Aapke existing IDs **same rahenge**. Bas `CssClass` add hoga aur wrapper `div`s change honge.

| Existing control | Existing ID | New CssClass |
|---|---|---|
| `asp:Panel` | `pnlLogin` | `vp-login-panel` |
| `asp:DropDownList` | `cboVCAMDESC` | `vp-select` |
| `asp:TextBox` (Login ID) | `txtVCUSIDNT` | `vp-input vp-input-user` |
| `asp:TextBox` (Password) | `txtVCUSPSWD` | `vp-input vp-input-password` |
| `asp:Button` | `signInButton` | `vp-btn vp-btn-primary vp-btn-block vp-btn-lg` |
| `asp:ValidationSummary` | `ValidationsummarySignIn` | `vp-alert vp-alert-danger` |
| `div` | `abc` | `vp-login-title` (ya remove) |
| `div` | `heading` | `vp-login-body` |
| `form` | `form1` | – (class `vp-form` optional) |

**Notes for ASP.NET:**
1. `Width="350"` jaisi inline widths **hata dein**; width CSS se aayegi.
2. `<table class="loginTable">` ki jagah `div.vp-form-group` use karein (table layout nahi).
3. Validators `display="None"` hi rahenge; sirf ValidationSummary dikhega.
4. `ValidationSummary` render hota hai `<div class="...">` + `<ul><li>`; CSS mein `.vp-alert ul{list-style:none;margin:0;padding:0}` handle karein.
5. `asp:Button` render hota hai `<input type="submit">` – icon `background-image` se lagayein (button mein `<i>` nahi ja sakta).
6. Static IDs chahiyen to Web.config / page mein `ClientIDMode="Static"` set karein, warna master page mein IDs prefix ho jate hain.
7. Password default `Text="1234"` hata dein (security) aur `placeholder` attribute set karein: `placeholder="Enter your Password"`.

---

## 5. Master Layout IDs & Classes (All ERP Pages)

### 5.1 Page Shell IDs (Master Page / every page)

| ID | Purpose |
|---|---|
| `#vpPage` | Root wrapper of whole page (min-height 100vh, bg) |
| `#vpHeader` | Top header bar |
| `#vpHeaderLogo` | Logo + brand block in header |
| `#vpHeaderTagline` | Right side tagline / user info area |
| `#vpSidebar` | Left navigation (inner pages) |
| `#vpTopbar` | Inner page top bar (breadcrumb, user menu) |
| `#vpMain` | Main content area |
| `#vpContent` | Content inner container (padding, max-width) |
| `#vpFooter` | Footer bar |
| `#vpLoginWrap` | Login page full wrapper |
| `#vpHero` | Login left hero section |
| `#vpLoginCard` | Login right card |
| `#vpLoginLogo` | Round logo overlapping card top |
| `#vpFeatureArc` | Container of the 4 floating chips |
| `#vpPrinterImage` | Printer hero image |
| `#vpOverlay` | Loading / modal overlay |

### 5.2 Layout Classes

```
.vp-container          max-width container, centered
.vp-container-fluid    full width with padding
.vp-row                flex row, wrap, gap
.vp-col                flex:1
.vp-col-1 … .vp-col-12 12-column grid widths
.vp-flex               display:flex
.vp-flex-center        flex, align+justify center
.vp-flex-between       flex, space-between
.vp-grid-2 / -3 / -4   CSS grid columns
.vp-gap-sm/md/lg       gaps (8 / 16 / 24px)
.vp-hide / .vp-show    visibility helpers
.vp-text-left / center / right
.vp-mt-0…5, .vp-mb-0…5, .vp-p-0…5   spacing helpers (0,4,8,16,24,32px)
```

### 5.3 Header / Footer Classes

```
.vp-header, .vp-header-left, .vp-header-right
.vp-brand, .vp-brand-logo, .vp-brand-name, .vp-brand-sub
.vp-divider-v                       vertical divider line
.vp-system-name                     italic system title
.vp-tagline                         italic white tagline
.vp-footer, .vp-footer-item, .vp-footer-icon, .vp-footer-text
.vp-swoosh, .vp-swoosh-left, .vp-swoosh-right    decorative curves
```

### 5.4 Login Page Classes

```
.vp-login-wrap       .vp-login-hero      .vp-login-card
.vp-login-logo       .vp-login-title     .vp-login-subtitle
.vp-login-line       gradient separator under subtitle
.vp-login-body       .vp-login-secure    "Secure enterprise access" row
.vp-hero-title       .vp-hero-sub        .vp-highlight   (magenta italic)
.vp-hero-bar         gradient underline bar
.vp-chip, .vp-chip-icon, .vp-chip-label   feature chip
.vp-chip-arc         connecting arc line
```

### 5.5 Form Classes

```
.vp-form-group       wrapper of label + control (margin-bottom 18px)
.vp-label            bold label (with optional icon)
.vp-label-icon       icon before label
.vp-label-required   adds red * after label
.vp-input            text input base
.vp-input-icon       wrapper with left icon  (use: <div class="vp-input-icon">…)
.vp-input-user       user icon background
.vp-input-password   lock icon background
.vp-input-search     search icon background
.vp-select           dropdown with custom chevron
.vp-textarea         multiline
.vp-checkbox, .vp-radio, .vp-switch
.vp-input-sm / -lg   size variants
.vp-input-error      red border state
.vp-input-success    green border state
.vp-help-text        small muted text under control
.vp-eye-toggle       password show/hide button
.vp-form-row         two controls in one row
.vp-form-actions     button row (right aligned)
```

### 5.6 Button Classes

```
.vp-btn                base
.vp-btn-primary        blue→magenta gradient
.vp-btn-secondary      white bg, blue border/text
.vp-btn-success / -warning / -danger / -info
.vp-btn-outline        transparent + gradient border
.vp-btn-link           text-only
.vp-btn-sm / -md / -lg
.vp-btn-block          100% width
.vp-btn-icon           square icon-only button
.vp-btn-disabled       (and :disabled)
.vp-btn-signin         arrow icon variant (login)
```

### 5.7 Alert / Message Classes

```
.vp-alert
.vp-alert-danger       pink bg, red text, warning icon   (validation summary)
.vp-alert-success      .vp-alert-warning      .vp-alert-info
.vp-alert-icon         .vp-alert-close
.vp-toast, .vp-toast-container   floating notifications
```

### 5.8 Card / Panel Classes

```
.vp-card               white glass card, radius 20, shadow-md
.vp-card-header        .vp-card-title     .vp-card-body     .vp-card-footer
.vp-card-glass         blur background variant
.vp-panel              flat bordered panel
.vp-stat-card          dashboard KPI card (number + label + icon)
.vp-stat-value         .vp-stat-label     .vp-stat-trend (up/down)
```

### 5.9 Navigation Classes (Inner Pages)

```
.vp-sidebar            navy gradient vertical menu
.vp-nav, .vp-nav-item, .vp-nav-link, .vp-nav-icon, .vp-nav-text
.vp-nav-item.active    gradient highlight on left edge
.vp-nav-group          collapsible group title
.vp-topbar, .vp-breadcrumb, .vp-user-menu, .vp-avatar
.vp-tabs, .vp-tab, .vp-tab.active
.vp-pagination, .vp-page-link, .vp-page-link.active
```

### 5.10 Table / GridView Classes

(ASP.NET `GridView` ke `CssClass`, `HeaderStyle-CssClass`, `RowStyle-CssClass`, `AlternatingRowStyle-CssClass`, `PagerStyle-CssClass` mein dein)

```
.vp-table              base (width 100%, collapsed, radius 12)
.vp-table-header       navy/gradient header row, white text
.vp-table-row          .vp-table-row-alt  (zebra #F4F7FD)
.vp-table-hover        hover highlight
.vp-table-pager        pager row
.vp-table-empty        "no data" row
.vp-table-wrap         scroll wrapper (overflow-x:auto)
.vp-table-actions      action icons column
```

### 5.11 Badge / Status Classes (Print Jobs, Orders)

```
.vp-badge
.vp-badge-primary  .vp-badge-success  .vp-badge-warning  .vp-badge-danger  .vp-badge-info  .vp-badge-muted
.vp-status-pending  .vp-status-inprogress  .vp-status-printing
.vp-status-completed  .vp-status-cancelled  .vp-status-onhold
```

### 5.12 Modal / Popup / Loader

```
.vp-modal-overlay      .vp-modal       .vp-modal-header
.vp-modal-body         .vp-modal-footer  .vp-modal-close
.vp-loader             spinner (gradient ring)
.vp-loader-overlay     full-screen loading
.vp-tooltip
```

### 5.13 Utility / Typography

```
.vp-h1 … .vp-h6
.vp-text-muted  .vp-text-primary  .vp-text-danger  .vp-text-success
.vp-bold  .vp-italic  .vp-uppercase
.vp-bg-gradient  .vp-bg-navy  .vp-bg-light
.vp-shadow-sm / -md / -lg
.vp-rounded-sm / -md / -lg / -pill
.vp-w-100  .vp-h-100  .vp-clearfix
.vp-gradient-text      gradient-filled text
.vp-gradient-line      3px gradient divider
```

---

## 6. Reference HTML Skeleton – Login Page

Yeh structure follow hoga (ASP IDs unchanged):

```html
<body>
<form id="form1" runat="server">
<div id="vpPage">

  <!-- HEADER -->
  <header id="vpHeader" class="vp-header">
    <div id="vpHeaderLogo" class="vp-header-left vp-brand">
      <img class="vp-brand-logo" src="Sytles/Images/logo.png" alt="VP" />
      <span class="vp-divider-v"></span>
      <div>
        <div class="vp-brand-name">VISION PRINT</div>
        <div class="vp-brand-sub">Printing &amp; Packaging House</div>
      </div>
      <span class="vp-divider-v"></span>
      <span class="vp-system-name">Enterprise Process Management System</span>
    </div>
    <div id="vpHeaderTagline" class="vp-header-right vp-tagline">
      Streamline &middot; Automate &middot; Grow
    </div>
  </header>

  <div id="vpLoginWrap" class="vp-login-wrap">

    <!-- HERO -->
    <section id="vpHero" class="vp-login-hero">
      <h1 class="vp-hero-title">Smart Printing Process<br />
        for a <em class="vp-highlight">More Productive</em> Business</h1>
      <div class="vp-hero-bar"></div>
      <p class="vp-hero-sub">Manage, Track and Optimize Your Printing Operations with Ease and Efficiency.</p>

      <div id="vpFeatureArc" class="vp-chip-arc">
        <div class="vp-chip"><span class="vp-chip-icon icon-orders"></span><span class="vp-chip-label">Track Orders</span></div>
        <div class="vp-chip"><span class="vp-chip-icon icon-print"></span><span class="vp-chip-label">Print Jobs</span></div>
        <div class="vp-chip"><span class="vp-chip-icon icon-production"></span><span class="vp-chip-label">Production</span></div>
        <div class="vp-chip"><span class="vp-chip-icon icon-reports"></span><span class="vp-chip-label">Reports</span></div>
      </div>
      <img id="vpPrinterImage" src="Sytles/Images/printer-hero.png" alt="" />
    </section>

    <!-- LOGIN CARD -->
    <section id="vpLoginCard" class="vp-login-card">
      <img id="vpLoginLogo" class="vp-login-logo" src="Sytles/Images/logo.png" alt="VP" />
      <h2 class="vp-login-title">Welcome Back</h2>
      <p class="vp-login-subtitle">Sign in to continue to your workspace</p>
      <div class="vp-login-line"></div>

      <asp:Panel ID="pnlLogin" runat="server" DefaultButton="signInButton" CssClass="vp-login-panel">
        <div class="vp-login-body">

          <div class="vp-form-group">
            <label class="vp-label"><span class="vp-label-icon icon-gear"></span>Service</label>
            <asp:DropDownList ID="cboVCAMDESC" runat="server" CssClass="vp-select" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidatorVCAMDESC" runat="server"
              ControlToValidate="cboVCAMDESC" InitialValue="0" Display="None"
              ErrorMessage="Please Select a Service!" />
          </div>

          <div class="vp-form-group">
            <label class="vp-label"><span class="vp-label-icon icon-user"></span>Login ID</label>
            <asp:TextBox ID="txtVCUSIDNT" runat="server" CssClass="vp-input vp-input-user"
              placeholder="Enter your Login ID" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidatorVCUSNAME" runat="server"
              ControlToValidate="txtVCUSIDNT" Display="None"
              ErrorMessage="Empty Login ID is not accepted!" />
          </div>

          <div class="vp-form-group">
            <label class="vp-label"><span class="vp-label-icon icon-lock"></span>Password</label>
            <div class="vp-input-icon">
              <asp:TextBox ID="txtVCUSPSWD" runat="server" TextMode="Password"
                CssClass="vp-input vp-input-password" placeholder="Enter your Password" />
              <span class="vp-eye-toggle" onclick="vpTogglePassword('txtVCUSPSWD')"></span>
            </div>
            <asp:RequiredFieldValidator ID="RequiredFieldValidatorVCUSPSWD" runat="server"
              ControlToValidate="txtVCUSPSWD" Display="None"
              ErrorMessage="Empty Password is not accepted!" />
          </div>

          <asp:ValidationSummary ID="ValidationsummarySignIn" runat="server"
            CssClass="vp-alert vp-alert-danger" DisplayMode="BulletList" />

          <asp:Button ID="signInButton" runat="server" Text="Sign In"
            CssClass="vp-btn vp-btn-primary vp-btn-lg vp-btn-block vp-btn-signin"
            OnClick="signInButton_Click" />

          <div class="vp-login-secure"><span class="icon-shield"></span> Secure enterprise access</div>
        </div>
      </asp:Panel>
    </section>
  </div>

  <!-- FOOTER -->
  <footer id="vpFooter" class="vp-footer">
    <div class="vp-footer-item"><span class="vp-footer-icon icon-shield"></span><span class="vp-footer-text">Secure &amp; Reliable</span></div>
    <div class="vp-footer-item"><span class="vp-footer-icon icon-bolt"></span><span class="vp-footer-text">High Performance</span></div>
    <div class="vp-footer-item"><span class="vp-footer-icon icon-support"></span><span class="vp-footer-text">Dedicated Support</span></div>
    <div class="vp-tagline vp-footer-right">Building a Smarter Enterprise</div>
  </footer>

</div>
</form>
</body>
```

Password eye toggle ke liye chhota JS (page ya `vp.js` mein):

```js
function vpTogglePassword(id){
  var el = document.getElementById(id);
  el.type = (el.type === "password") ? "text" : "password";
}
```
(ClientIDMode="Static" ho ya `<%= txtVCUSPSWD.ClientID %>` use karein.)

---

## 7. Inner Page Skeleton (Dashboard / Forms / Reports)

```html
<div id="vpPage">
  <aside id="vpSidebar" class="vp-sidebar">
    <div class="vp-brand"> … logo … </div>
    <ul class="vp-nav">
      <li class="vp-nav-item active"><a class="vp-nav-link" href="#"><span class="vp-nav-icon"></span><span class="vp-nav-text">Dashboard</span></a></li>
      <li class="vp-nav-item"><a class="vp-nav-link" href="#">…Orders</a></li>
    </ul>
  </aside>

  <div id="vpMain">
    <div id="vpTopbar" class="vp-topbar">
      <ul class="vp-breadcrumb">…</ul>
      <div class="vp-user-menu"><span class="vp-avatar"></span>User Name</div>
    </div>

    <div id="vpContent" class="vp-container-fluid">
      <div class="vp-grid-4">
        <div class="vp-card vp-stat-card">
          <div class="vp-stat-value">128</div>
          <div class="vp-stat-label">Open Orders</div>
        </div>
        …
      </div>

      <div class="vp-card">
        <div class="vp-card-header"><h3 class="vp-card-title">Print Jobs</h3></div>
        <div class="vp-card-body">
          <div class="vp-table-wrap">
            <asp:GridView ID="gvJobs" runat="server"
              CssClass="vp-table"
              HeaderStyle-CssClass="vp-table-header"
              RowStyle-CssClass="vp-table-row"
              AlternatingRowStyle-CssClass="vp-table-row-alt"
              PagerStyle-CssClass="vp-table-pager" />
          </div>
        </div>
      </div>
    </div>
  </div>
  <footer id="vpFooter" class="vp-footer">…</footer>
</div>
```

Sidebar: navy gradient (`--vp-gradient-navy`), width `--vp-sidebar-w`, white text, active item = left 4px gradient bar + lighter bg `rgba(255,255,255,.12)`. Content area bg = `--vp-bg-page`.

---

## 8. Component Behaviour / States

| Component | Default | Hover | Focus | Disabled / Error |
|---|---|---|---|---|
| `.vp-input`, `.vp-select` | border `--vp-border` | border slightly darker | border `--vp-border-focus` + `0 0 0 3px rgba(30,136,229,.18)` | `.vp-input-error`: border `--vp-danger`, bg `#FFF6F8` |
| `.vp-btn-primary` | gradient + shadow | `filter:brightness(1.08)`, lift 1px | outline 3px blue glow | opacity .55, no pointer |
| `.vp-btn-secondary` | white, 1.5px blue border | light-blue bg | same as primary | opacity .55 |
| `.vp-card` | shadow-md | shadow-lg (optional `.vp-card-hover`) | – | – |
| `.vp-nav-link` | white 85% | bg rgba(255,255,255,.1) | – | – |
| `.vp-chip` | white, shadow-sm | translateY(-4px) + shadow-md | – | – |

Transitions: `all .2s ease` on inputs/buttons/cards.

---

## 9. Responsive Rules

| Breakpoint | Behaviour |
|---|---|
| ≥ 1200px | Exact layout as image (hero left, card right) |
| 992 – 1199px | Hero scaled down (title 34px), chips smaller |
| 768 – 991px | Hero hidden/condensed; login card centered, max-width 520px |
| < 768px | Single column; header shows only logo; footer items stack/hide text; inputs 46px; button 54px; sidebar becomes slide-over drawer |

---

## 10. Assets / Folder Structure

```
/Sytles
   Styles.css                (master css – to be generated)
   vp.js                     (small helpers – password toggle, sidebar toggle)
   /Images
      logo.png               (VP round logo, transparent)
      logo-white.png         (for navy backgrounds)
      favicon.ico
      login-bg.jpg           (blurred factory background)
      printer-hero.png       (transparent PNG)
      swoosh-left.svg / swoosh-right.svg / swoosh-header.svg
   /Icons                    (SVG, single-color, 24px)
      user.svg  lock.svg  eye.svg  eye-off.svg  gear.svg  shield.svg
      bolt.svg  support.svg  login-arrow.svg  warning.svg  chevron-down.svg
      orders.svg  print.svg  production.svg  reports.svg  chart.svg
```

Icons: SVG use karein (CSS `background-image` ya `mask`) – Font Awesome / Bootstrap Icons bhi chalega agar chahein. Icon classes pattern: `.icon-user`, `.icon-lock`, `.icon-gear`, `.icon-shield`, `.icon-bolt`, `.icon-support`, `.icon-orders`, `.icon-print`, `.icon-production`, `.icon-reports`, `.icon-warning`, `.icon-chevron`.

---

## 11. Rules for the CSS Generator (AI ko instructions)

1. Single file `Styles.css`, sections commented: Variables → Reset → Typography → Layout → Header/Footer → Login → Forms → Buttons → Alerts → Cards → Nav → Tables → Badges → Modal → Utilities → Responsive.
2. Sirf upar diye gaye IDs/classes use karein; naye add karein to `vp-` prefix ke saath aur list ke end mein document karein.
3. Har color/radius/shadow `var(--vp-*)` se.
4. XHTML 1.0 Transitional + IE9+ / Chrome / Edge compatible; `backdrop-filter` aur `clip-path` ke liye fallback (solid white card, plain rectangle header).
5. ASP.NET rendered elements (`input[type=submit]`, `select`, `table` from GridView, `span` from validators) ko bhi target karein; `!important` sirf wahan jahan ASP inline style (`Width=`) override karna ho.
6. Box-sizing global `border-box`; fonts Poppins with fallback.
7. Koi inline style ya table-layout ki zarurat na ho – sab Flex/Grid.
8. Login page 1366×768, 1920×1080 aur mobile (390px) par theek dikhe.
9. Existing control IDs (`cboVCAMDESC`, `txtVCUSIDNT`, `txtVCUSPSWD`, `signInButton`, `ValidationsummarySignIn`, `pnlLogin`) kisi bhi haalat mein rename nahi honge.

---

## 12. Quick Checklist (Aapke liye)

- [ ] Fonts + icons + images folder ready
- [ ] `Styles.css` generate (is spec se)
- [ ] `Login.aspx` mein `CssClass` + wrapper divs update (Section 6 jaisa)
- [ ] Width inline attributes remove, default password `1234` remove
- [ ] Master Page mein `#vpPage / #vpHeader / #vpSidebar / #vpMain / #vpFooter` structure lagayein
- [ ] GridViews par table classes lagayein
- [ ] Buttons / TextBoxes / DropDowns par `vp-btn / vp-input / vp-select` lagayein
- [ ] Mobile test (390px) aur 1366×768 test

---
*Spec version 1.0 – derived from "Vision Print Enterprise Login Dashboard" reference image and existing Login.aspx.*

---

## 13. Implemented Additions (as-built, beyond Sections 4–5)

Ye classes implementation mein use hui hain aur `Sytles/Styles.css` mein defined hain.

### 13.1 App shell (Default.aspx)
`vp-app`, `vp-app-body`, `vp-topbar`, `vp-heading-row`, `vp-page-title`, `vp-user-box`, `vp-btn-link`, `vp-text-muted`, `vp-body`, `vp-nav-side`, `vp-content`, `vp-w-100`, `vp-report`, `vp-uc-wrap`

### 13.2 Login screen (Login.aspx, scoped under `.vp-login` on `<html>`)
`vp-header`, `vp-layer`, `vp-hdr-img`, `vp-logo-head`, `vp-rule`, `vp-rule-1`, `vp-rule-2`, `vp-brand-name`, `vp-brand-sub`, `vp-system-name`, `vp-tagline`, `vp-main`, `vp-main-right`, `vp-stage`, `vp-photo`, `vp-chip-arc-line`, `vp-hero-title`, `vp-highlight`, `vp-hero-bar`, `vp-hero-sub`, `vp-feature-arc`(wrapper id `vpFeatureArc`), `vp-chip`, `vp-chip-orders`, `vp-chip-print`, `vp-chip-production`, `vp-chip-reports`, `vp-chip-icon`, `vp-chip-label`, `vp-login-card`, `vp-bump`, `vp-login-logo`, `vp-login-title`, `vp-login-subtitle`, `vp-login-line`, `vp-field`, `vp-field-service`, `vp-field-loginid`, `vp-field-password`, `vp-label`, `vp-box`, `vp-chev`, `vp-ico`, `vp-lbl-ico`, `vp-in-ico`, `vp-eye`, `vp-btn-wrap`, `vp-btn-ico`, `vp-login-secure`, `vp-footer`, `vp-ft-l`, `vp-ft-r`, `vp-ft-text`, `vp-ft-secure`, `vp-ft-performance`, `vp-ft-support`, `vp-ft-slogan`

### 13.3 Forms / edit templates (UC/*.ascx)
`vp-filter-bar`, `vp-filter-row`, `vp-filter-label`, `vp-card-filter`, `vp-toolbar-filters`, `vp-filter-item`, `vp-filter-wide`, `vp-filter-actions`, `vp-report-filters`, `vp-report-filters-2col`, `vp-report-filter-col`, `vp-grid-wrap`, `vp-inline-form`, `vp-inline-form-grid`, `vp-inline-form-actions`, `vp-inline-form-compact`, `vp-readonly`, `vp-report-wrap`, `vp-page-title` (`#vpPageTitleBar`), `vp-summary-table`, `vp-amount`, `vp-amount-negative`, `vp-form-cols`, `vp-form-table`, `vp-form-row-f`, `vp-form-label-f`, `vp-form-control-f`, `vp-edit-form-header`, `vp-edit-form-actions`, `vp-form-info`, `vp-form-info-item`, `vp-help-text`, `vp-text-danger`, `vp-input`, `vp-btn-sm`, `vp-spacer-38`

### 13.4 Utilities
`vp-mb-0`, `vp-mb-1`, `vp-mb-2`, `vp-mb-3`, `vp-p-2`, `vp-p-3`, `vp-text-muted`, `vp-text-danger`

### 13.5 Preserved legacy classes (abhi bhi use ho rahi hain)
`.MyGridClass` (RadGrid CssClass), `.message` (fallback), Telerik `Skin="Sunset"` grids/toolbars/tree. Login page ki saari positioning `.vp-login` scope mein absolute rem values par hai (reference image ke pixel layout ke hisaab se).

### 13.6 Spec-contract completion (CSS-only pass)
Sections 5.1–5.13, 3, 8, 9 ke saare IDs/classes ab `Styles.css` mein implemented hain (spec skeleton ke flex-based variants + shipped `.vp-login` absolute layout dono).

Spec se aageye additions:
- `.icon-search` + `Sytles/Icons/search.svg` – `vp-input-search` ke liye magnifier icon (spec icon list mein search nahi tha).
- `Sytles/vp.js` helpers: `vpTogglePassword(id)` (spec), `vpSidebarToggle()` (mobile drawer, `.vp-sidebar.open` / `body.vp-sidebar-open` toggle karta hai), `vpModalOpen(id)` / `vpModalClose(id)` (overlay ka `display` toggle).
- `#vpOverlay.vp-show` – overlay dikhane ke liye utility state (existing `.vp-show` reuse).
- `.vp-sidebar-toggle` – mobile menu button (hidden ≥992px, `vpSidebarToggle()` se `#vpSideMenu.open` toggle). As-built shell IDs: `#vpHeader` > `#vpHeaderLogo` / `#vpHeaderMenu` (RadToolBar) / `#vpUserInfo`; `#vpSideMenu` (RadTreeView); `#vpContent`; `#vpFooter`.
- Login page ab Section 6 skeleton markup use karta hai (`#vpHeaderLogo`, `#vpHeaderTagline`, `#vpLoginWrap`, `#vpHero`, `#vpPrinterImage`, `#vpLoginCard`, `#vpLoginLogo`, `#vpFeatureArc`, `#vpFooter` items) — lekin `.vp-login` scoped absolute positioning se hi PNG-exact layout aata hai; skeleton classes baaki pages ke liye generic flex contract rehte hain.
- Design-spec §2.2–2.6 token/component sync: `--vp-border-field` (#DCE5F4), `--vp-border-subtle` (#EEF2FA), card radius 32px, card padding 32px/20px-32px, `.vp-page-title`/`.vp-card-header` 3px gradient underline, `.vp-alert-danger` warning-triangle icon, global `.vp-highlight`.
- `Sytles/Fonts/vp-sans-*.woff2` – VP Sans self-hosted on all pages (extracted from Login.aspx base64); `--vp-font` = "VP Sans" first.
- `Sytles/Icons/action-*.svg` – solid 24px action icons (add/edit/delete/refresh/filter/print/cancel/update); blue #1E7CF2, delete #D92D50. Replaced `~/Sytles/Images/*.gif` ImageUrls in all UC/*.ascx. Telerik skin-sprite command buttons handled via `td.MyImageButton` background + `:has(input[alt])` selectors (opacity:0 on the sprite input).
