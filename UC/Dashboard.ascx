<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Dashboard.ascx.cs" Inherits="UC_Dashboard" %>

<div class="vp-uc-wrap">
    <telerik:RadCodeBlock ID="oRadCodeBlock" runat="server">
        <script type="text/javascript">
            function RowDblClick(sender, eventArgs) {
                sender.get_masterTableView().editItem(eventArgs.get_itemIndexHierarchical());
            }
        </script>
    </telerik:RadCodeBlock>
    <telerik:RadAjaxManager ID="ramUC" runat="server">
    </telerik:RadAjaxManager>
    <div id="divMsg" runat="server" visible="false" class="vp-alert">
    </div>
    <div class="vp-mb-1">
        <telerik:RadWindowManager ID="oRadWindowManager" runat="server" Skin="Sunset">
        </telerik:RadWindowManager>
        <div class="vp-card vpCard">
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Dashboard</h3></div>
            <div class="vp-card-body vpCard__body">
        <div id="vpDashHero" class="vp-dash-hero"></div>
        <div id="vpKpiRow" class="vp-kpi-row"></div>
        <div class="vp-mb-1 vp-grid-wrap">
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset" CssClass="vp-summary-table"
                Height="450px" Width="100%" PageSize="50"
                AllowPaging="false"
                ShowStatusBar="false"
                PagerStyle-AlwaysVisible="true"
                OnItemDataBound="oRadGrid_ItemDataBound"
                OnPreRender="oRadGrid_PreRender"
                OnNeedDataSource="oRadGrid_NeedDataSource"
                OnItemCommand="oRadGrid_ItemCommand" 
                >

                <GroupingSettings CaseSensitive="false" />
                <ClientSettings>
                    <Selecting AllowRowSelect="false" />
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                </ClientSettings>
                <MasterTableView>

                    <CommandItemSettings ShowAddNewRecordButton="false" ShowRefreshButton="false" />
                    <Columns>
                        <telerik:GridBoundColumn UniqueName="CODE" HeaderText="CODE" Display="false" DataField="CODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PARTICULARS" HeaderText="PARTICULARS" DataField="PARTICULARS">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="AMOUNT" HeaderText="AMOUNT" DataField="AMOUNT" ItemStyle-CssClass="vp-amount">
                        </telerik:GridBoundColumn>

                    </Columns>

                </MasterTableView>

            </telerik:RadGrid>
            <script type="text/javascript" src="<%= ResolveUrl("~/Sytles/vp.js") %>"></script>
            <script type="text/javascript">vpAmountNegatives(); vpDashboard();</script>


        </div>
            </div>
        </div>
    </div>
    <div class="vp-spacer-38"></div>
</div>
