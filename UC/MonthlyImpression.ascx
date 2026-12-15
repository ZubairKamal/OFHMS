<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MonthlyImpression.ascx.cs" Inherits="UC_MonthlyImpression" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Monthly Impression</h3></div>
            <div class="vp-card-body vpCard__body">
        <div class="vp-mb-1 vp-grid-wrap">
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset"  
                Height="400px" Width="100%" PageSize="50"
                OnItemDataBound="oRadGrid_ItemDataBound"
                OnPreRender="oRadGrid_PreRender"
                OnNeedDataSource="oRadGrid_NeedDataSource"
                OnItemCommand="oRadGrid_ItemCommand" 
                >

                <GroupingSettings CaseSensitive="false" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                </ClientSettings>
                <MasterTableView>


                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>
                    <Columns>
                        <telerik:GridBoundColumn UniqueName="VCJCDATE" HeaderText="Date" DataField="VCJCDATE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCJCDAYN" HeaderText="Day" DataField="VCJCDAYN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="SORKIM" HeaderText="SORK Impr." DataField="SORKIM">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="SORKAM" HeaderText="SORK Amnt" DataField="SORKAM">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="SORMIM" HeaderText="SORM Impr." DataField="SORMIM">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="SORMAM" HeaderText="SORM Amnt" DataField="SORMAM">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="TOTALI" HeaderText="Ttl Impr." DataField="TOTALI">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="TOTALA" HeaderText="Ttl Amnt" DataField="TOTALA">
                        </telerik:GridBoundColumn>

                    </Columns>

                </MasterTableView>

            </telerik:RadGrid>


        </div>
            </div>
        </div>
    </div>
    <div class="vp-spacer-38"></div>
</div>
