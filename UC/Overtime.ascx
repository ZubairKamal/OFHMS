<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Overtime.ascx.cs" Inherits="UC_Overtime" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Overtime</h3></div>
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
                        <telerik:GridBoundColumn UniqueName="CODE" HeaderText="CODE" Display="false" DataField="CODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PARTICULARS" HeaderText="PARTICULARS" DataField="PARTICULARS">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="SALARY" HeaderText="SALARY" DataField="SALARY">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="OVERTIME" HeaderText="OVERTIME" DataField="OVERTIME">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="TOTAL" HeaderText="TOTAL" DataField="TOTAL">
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
