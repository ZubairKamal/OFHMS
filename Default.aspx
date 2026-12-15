<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Enterprise Process Management System</title>
    <link href="Sytles/Styles.css" rel="stylesheet" type="text/css" />
    <link href="Sytles/Images/favicon.ico?v=2" rel="shortcut icon" type="image/x-icon" />
    <script src="Sytles/vp.js" type="text/javascript"></script>
    <telerik:RadStyleSheetManager ID="rssmDefault" runat="server" />
    <%-- vp-erp-shell.css must load LAST so it wins over Styles.css and any
         Telerik skin CSS RadStyleSheetManager injects --%>
    <link href="Sytles/vp-erp-shell.css" rel="stylesheet" type="text/css" />
</head>
<body class="vpApp">
    <form id="form1" runat="server">
    <asp:HiddenField ID="hdnEdited" runat="server" />
    <telerik:RadScriptManager ID="rsmDefault" runat="server">
        <Scripts>
            <%--Needed for JavaScript IntelliSense in VS2010--%>
            <%--For VS2008 replace RadScriptManager with ScriptManager--%>
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.Core.js" />
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQuery.js" />
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQueryInclude.js" />
        </Scripts>
    </telerik:RadScriptManager>
    <script type="text/javascript">
        //Put your JavaScript code here.
    </script>
    <telerik:RadAjaxManager ID="ramDefault" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="rtvNavigation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rapContent" LoadingPanelID="ralpDefault" />
                    <telerik:AjaxUpdatedControl ControlID="rtvNavigation" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rtbMenu">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rapOuter" LoadingPanelID="ralpDefault" />
                    <telerik:AjaxUpdatedControl ControlID="divMsg" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>

    <div id="vpPage" class="vp-app vpShell">
        <telerik:RadAjaxPanel ID="rapOuter" runat="server" CssClass="vp-app-body">

            <div id="divMsg" runat="server" visible="false" class="vp-alert"></div>

            <%-- ===== Header: nav toggle | brand | menu | user info | sign out ===== --%>
            <header id="vpHeader" class="vp-header vpHeader">
                <button type="button" class="vpNavToggle" onclick="vpToggleNav()" aria-label="Modules"></button>
                <div id="vpHeaderLogo" class="vp-header-left vp-brand vpHeader__brand">
                    <span class="vpHeader__logo" aria-hidden="true"></span>
                    <div class="vpHeader__title">
                        <div class="vp-brand-name">VISION PRINT</div>
                        <div class="vp-brand-sub">Printing &amp; Packaging House</div>
                    </div>
                    <span class="vp-divider-v"></span>
                    <span class="vp-system-name vpHeader__system">Enterprise Process Management System</span>
                </div>
                <div id="vpHeaderMenu" class="vp-header-menu vpHeader__menu">
                    <telerik:RadToolBar ID="rtbMenu" runat="server"
                        OnButtonClick="rtbMenu_ButtonClick" Skin="Sunset">
                    </telerik:RadToolBar>
                </div>
                <div id="vpUserInfo" class="vp-header-right vpUser">
                    <span class="vp-user-avatar vpUser__avatar"><span class="icon-user"></span></span>
                    <span class="vp-user-meta vpUser__text">
                        <span class="vp-user-name vpUser__name">Mr. <asp:Label ID="lblUser" runat="server" Text="Loggedin User"></asp:Label></span>
                        <span class="vp-user-company vpUser__meta"><asp:Label ID="lblService" runat="server" Text="Service Name"></asp:Label></span>
                    </span>
                    <asp:LinkButton ID="btnSignOut" runat="server" Text="Sign Out" CssClass="vp-btn-signout vpBtn vpBtn--outline" OnClick="btnSignOut_Click" >
                    </asp:LinkButton>
                </div>
            </header>

            <%-- ===== Side menu (module feature tree) + Content ===== --%>
            <div class="vp-body">
                <aside id="vpSideMenu" class="vp-nav-side vpSidebar">
                    <div class="vpSidebar__title" id="vpSideTitle">Modules</div>
                    <telerik:RadTreeView ID="rtvNavigation" runat="server" ForeColor="Black"  ClientIDMode="AutoID"
                        OnNodeClick="rtvNavigation_NodeClick" Skin="Sunset">
                    </telerik:RadTreeView>
                </aside>

                <main id="vpMain">
                    <nav id="vpBreadcrumb" class="vp-breadcrumb vpCrumbs" aria-label="Breadcrumb"></nav>
                    <div id="vpContent" class="vp-content">
                        <telerik:RadAjaxPanel ID="rapContent" runat="server" CssClass="vp-w-100">
                            <asp:PlaceHolder ID="phContent" runat="server"></asp:PlaceHolder>
                        </telerik:RadAjaxPanel>
                    </div>
                </main>
            </div>

            <%-- ===== Footer ===== --%>
            <footer id="vpFooter" class="vp-footer vpFooter">
                <div class="vp-footer-item vpFooter__item"><span class="vp-footer-icon icon-shield"></span><span class="vp-footer-text">Secure &amp; Reliable</span></div>
                <div class="vp-footer-item vpFooter__item"><span class="vp-footer-icon icon-bolt"></span><span class="vp-footer-text">High Performance</span></div>
                <div class="vp-footer-item vpFooter__item"><span class="vp-footer-icon icon-support"></span><span class="vp-footer-text">Dedicated Support</span></div>
                <div class="vp-footer-right vp-tagline vpFooter__tag">Building a Smarter Enterprise</div>
            </footer>

        </telerik:RadAjaxPanel>
    </div>

    <telerik:RadAjaxLoadingPanel ID="ralpDefault" runat="server">
    </telerik:RadAjaxLoadingPanel>
    <div class="vpOverlay" id="vpOverlay" onclick="vpToggleNav()"></div>
    </form>
</body>
</html>
