<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EmployeeAttendance.ascx.cs" Inherits="UC_EmployeeAttendance" %>
<%@ Reference Page="~/Default.aspx"%>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Employee Attendance</h3></div>
            <div class="vp-card-body vpCard__body">
        <asp:Panel ID="oPanel" runat="server" CssClass="vp-filter-bar vp-card-filter vp-toolbar-filters">
            <div class="vp-filter-row">
                <span class="vp-filter-label">From:</span>
                <span class="vp-filter-item"><telerik:RadDatePicker ID="rdpFrom" runat="server" DateInput-ReadOnly="true" Width="250" Skin="Sunset">
                    <Calendar ID="Calendar1" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                        ViewSelectorText="x" Skin="Sunset">
                    </Calendar>
                    <DateInput ID="DateInput1" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                    </DateInput>
                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                </telerik:RadDatePicker></span>

                <span class="vp-filter-label">To:</span>
                <span class="vp-filter-item"><telerik:RadDatePicker ID="rdpTo" runat="server" DateInput-ReadOnly="true" Width="250" Skin="Sunset">
                    <Calendar ID="Calendar2" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                        ViewSelectorText="x" Skin="Sunset">
                    </Calendar>
                    <DateInput ID="DateInput2" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                    </DateInput>
                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                </telerik:RadDatePicker></span>

                <span class="vp-filter-label">Employee:</span>
                <span class="vp-filter-item"><telerik:RadComboBox
                    ID="cboEdtVCEMNAME"
                    runat="server"
                    Width="224"
                    MarkFirstMatch="True">
                </telerik:RadComboBox></span>

                <span class="vp-col"></span>
                <span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnPrint" runat="server" OnClick="ibtnPrint_Click" ToolTip="Refresh Grid"   Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" /></span>
            </div>
        </asp:Panel>
        <div class="vp-mb-1 vp-grid-wrap">
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset" PageSize="70"
                AllowPaging="True"
                ShowStatusBar="True"
                PagerStyle-AlwaysVisible="true"
                AllowAutomaticDeletes="True" 
                OnUpdateCommand="oRadGrid_UpdateCommand"
                OnInsertCommand="oRadGrid_InsertCommand"
                OnDeleteCommand="oRadGrid_DeleteCommand"
                OnItemDataBound="oRadGrid_ItemDataBound"
                OnItemCreated="oRadGrid_ItemCreated"
                OnPreRender="oRadGrid_PreRender"
                OnNeedDataSource="oRadGrid_NeedDataSource"
                OnItemCommand="oRadGrid_ItemCommand" 
                OnCancelCommand="oRadGrid_CancelCommand" 
                >

                <GroupingSettings CaseSensitive="false" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                    <ClientEvents OnRowDblClick="RowDblClick" />
                </ClientSettings>
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INEMCODE, DTATDATE">

                    <PagerStyle AlwaysVisible="True"></PagerStyle>

                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>
                    <Columns>
                        <telerik:GridTemplateColumn UniqueName="EditCommandColumn">

                            <ItemStyle CssClass="MyImageButton" />
                            <HeaderStyle Width="50px" />
                                            <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" CssClass="vpGridBtn vpGridBtn--edit" title="Edit" Text=""  />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                        <telerik:GridBoundColumn UniqueName="DTEMDATE" HeaderText="Date" DataField="DTEMDATE"  AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DTEMDAYN" HeaderText="Day" DataField="DTEMDAYN"  AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DTATDATE" HeaderText="DTATDATE" Display="false" DataField="DTATDATE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DTATSIIN" HeaderText="Sign In" DataField="DTATSIIN"  AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DTATSIOF" HeaderText="Sign Off" DataField="DTATSIOF"  AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="TIATTYPE" HeaderText="TIATTYPE" Display="false" DataField="TIATTYPE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="TIATTNAM" HeaderText="Type" DataField="TIATTNAM"  AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INEMCODE" HeaderText="INEMCODE" Display="false" DataField="INEMCODE">
                        </telerik:GridBoundColumn>

                        <telerik:GridTemplateColumn UniqueName="DeleteColumn">

                            <ItemStyle HorizontalAlign="Center" CssClass="MyImageButton" />
                            <HeaderStyle Width="50px" />
                                            <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" CssClass="vpGridBtn vpGridBtn--delete" title="Delete" Text="" OnClientClick="return confirm('Are you sure you want to delete the selected item?');" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                    </Columns>

                    <EditFormSettings EditFormType="Template">
                    <EditColumn UniqueName="EditCommandColumn1">
                    </EditColumn>
                    <FormTemplate>
<div class="vp-inline-form vp-inline-form-compact">
                        
                            <div class="vp-edit-form-header">Employee Attendance</div>
                            <div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Code:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINEMCODE" runat="server" Enabled="false" Text='<%# Bind("INEMCODE") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Date:</span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTATDATE" runat="server" Width="135" DateInput-ReadOnly="true" Skin="Sunset">
                                                    <Calendar ID="cEdtDTATDATE" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                    <DateInput ID="diEdtDTATDATE" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                                <asp:RequiredFieldValidator ID="rfvDTATDATE" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="rdpEdtDTATDATE" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Type:</span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCATTYPE" runat="server" Height="80px"
                                                    MarkFirstMatch="True" Width="105">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCATTYPE" runat="server"
                                                        ValueToCompare="None"
                                                        SetFocusOnError="true"
                                                        Operator="NotEqual"
                                                        ControlToValidate="cboEdtVCATTYPE"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Sign In:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtDTATSIIN" runat="server" Text='<%# Bind("DTATSIIN") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Sign Off:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtDTATSIOF" runat="server" Text='<%# Bind("DTATSIOF") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div>
                                    </div>

                            <div class="vp-inline-form-actions"><asp:Button ID="btnUpdate" CssClass="vp-btn vp-btn-sm vp-btn-primary" Text='<%# (Container is GridEditFormInsertItem) ? "Insert" : "Update" %>'
                                        runat="server" 
                                        CommandName='<%# (Container is GridEditFormInsertItem) ? "PerformInsert" : "Update" %>' 
                                    
                                        >
                                    </asp:Button>
                                    <asp:Button ID="btnCancel" CssClass="vp-btn vp-btn-sm vp-btn-secondary" Text="Cancel" runat="server" CausesValidation="False"
                                        CommandName="Cancel"></asp:Button></div>
                        </div>
</FormTemplate>
                </EditFormSettings>
                </MasterTableView>
                <PagerStyle Mode="NumericPages" />
            </telerik:RadGrid>


        </div>
            </div>
        </div>
    </div>
    <div class="vp-spacer-38"></div>
</div>
