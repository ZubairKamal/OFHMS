<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MontlyIncomeStatement.ascx.cs" Inherits="UC_MontlyIncomeStatement" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Montly Income Statement</h3></div>
            <div class="vp-card-body vpCard__body">
        <div class="vp-mb-1 vp-grid-wrap">
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset"  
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
                        <telerik:GridBoundColumn UniqueName="VCACNAME" HeaderText="Head of Accounts" DataField="VCACNAME">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="February" HeaderText="February" DataField="February">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="March" HeaderText="March" DataField="March">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="April" HeaderText="April" DataField="April">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="May" HeaderText="May" DataField="May">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="June" HeaderText="June" DataField="June">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="July" HeaderText="July" DataField="July">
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
