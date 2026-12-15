<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReversePayable.ascx.cs" Inherits="UC_ReversePayable" %>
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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Reverse Payable</h3></div>
            <div class="vp-card-body vpCard__body">
<div class="vp-filter-bar vp-card-filter vp-toolbar-filters">
<div class="vp-filter-row"><span class="vp-filter-label">From:</span><span class="vp-filter-item"><telerik:RadDatePicker ID="rdpFrom" runat="server" DateInput-ReadOnly="true" Skin="Sunset">
                        <Calendar ID="Calendar1" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                            ViewSelectorText="x" Skin="Sunset">
                        </Calendar>
                        <DateInput ID="DateInput1" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                        </DateInput>
                        <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                    </telerik:RadDatePicker></span><span class="vp-filter-label">To:</span><span class="vp-filter-item"><telerik:RadDatePicker ID="rdpTo" runat="server" DateInput-ReadOnly="true" Skin="Sunset">
                        <Calendar ID="Calendar2" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                            ViewSelectorText="x" Skin="Sunset">
                        </Calendar>
                        <DateInput ID="DateInput2" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                        </DateInput>
                        <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                    </telerik:RadDatePicker></span><span class="vp-col"></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnRefresh" runat="server" OnClick="ibtnRefresh_Click" ToolTip="Refresh Report"   Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" /></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnPrint" runat="server" OnClick="ibtnPrint_Click" ToolTip="Print selected voucher"   Text="Print" CssClass="vpToolBtn vpToolBtn--print" /></span></div>
</div>
        <div class="vp-mb-1 vp-grid-wrap">
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset" PageSize="50"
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INSJCODE">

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

                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INSJCODE" Display="false" 
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Date" HeaderText="Date" DataField="DTSJENTD" AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VendorCode" HeaderText="VendorCode" Display="false" DataField="INVNCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Vendor" HeaderText="Customer" Display="false" DataField="VCVNNAME" AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Department" HeaderText="Department" Display="false" DataField="VCDPDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="AccountCode" HeaderText="AccountCode" Display="false" DataField="INACCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Account" HeaderText="Account" Display="false" DataField="VCACNAME" AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Debit" HeaderText="Debit" DataField="MNSJDEBT"
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="70px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Credit" HeaderText="Credit" DataField="MNSJCRDT"
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="70px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Amount" HeaderText="Amount" DataField="MNSJAMNT" Display="false"
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="70px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DueDate" HeaderText="DueDate" Display="false" DataField="DTSJDUED">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PaidAmount" HeaderText="PaidAmount" DataField="MNSJPAID" Display="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PaidDate" HeaderText="PaidDate" Display="false" DataField="DTSJPDAT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Invoice" HeaderText="Invoice" Display="false" DataField="VCSJINVC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DepartmentCode" HeaderText="DepartmentCode" Display="false" DataField="INDPCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Description" HeaderText="Description" DataField="VCSJDESC"
                            AutoPostBackOnFilter="true" FilterControlWidth="450">
                            <HeaderStyle Width="450px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VoucherTypeCode" HeaderText="VoucherTypeCode" Display="false" DataField="INVTCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VoucherType" Display="false" HeaderText="Voucher Type" DataField="VCVTDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CostCenterCode" HeaderText="CostCenterCode" Display="false" DataField="INCCCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CostCenter" HeaderText="CostCenter" Display="false" DataField="VCCCDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="ServiceCode" HeaderText="ServiceCode" Display="false" DataField="INAMCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Service" HeaderText="Service" Display="false" DataField="VCAMDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INSJVRSN">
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
<div class="vp-inline-form">
                        
                            <div class="vp-edit-form-header">Receivable :</div>

                            <div class="vp-notice vp-notice-warning">To clear Receivable, VT : Debit, CC : Other than None, Account : Cash or Bank</div>


                            <div class="vp-form-info"><span class="vp-form-info-item">Date(<asp:Label ID="lblDTSJENTD" runat="server" Text='<%# Bind("DTSJENTD") %>'></asp:Label>)</span><span class="vp-form-info-item">Code(<asp:Label ID="lblINSJCODE" runat="server" Text='<%# Bind("INSJCODE") %>'></asp:Label>)</span><span class="vp-form-info-item">Ver.(<asp:Label ID="lblINSJVRSN" runat="server" Text='<%# Bind("INSJVRSN") %>'></asp:Label>)</span></div>

                            <div class="vp-inline-form-grid"><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Voucher Type:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCVTDESC" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCVTDESC" runat="server"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCVTDESC"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Cost Center:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCCCDESC" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCCCDESC" runat="server"
                                                        ValueToCompare="" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCCCDESC"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Department:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCDPDESC" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCDPDESC" runat="server"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCDPDESC"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Account:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCACNAME" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCACNAME" runat="server"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCACNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Customer:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCVNNAME" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCVNNAME" runat="server"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCVNNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Amount:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNSJAMNT" runat="server" Text='<%# Bind("MNSJAMNT") %>' CssClass="vp-input"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtMNSJAMNT" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtMNSJAMNT" ErrorMessage="" ForeColor="Red"></asp:RequiredFieldValidator>

                                            </span></div> 
                                    </div><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Date:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTSJENTD" runat="server" DateInput-ReadOnly="true" Skin="Sunset" Width="282"  DbSelectedDate='<%# Bind("DTSJDUED") %>' >
                                                    <Calendar ID="Calendar3" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                   <DateInput ID="diEdtDTSJENTD" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy" >
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Service:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCAMDESC" 
                                                    runat="server"
                                                    Enabled="false"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCAMDESC" runat="server"
                                                        ValueToCompare="" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCAMDESC"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Due Date:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTSJDUED" runat="server" DateInput-ReadOnly="true" Skin="Sunset" Width="282" DbSelectedDate='<%# Bind("DTSJDUED") %>' >
                                                    <Calendar ID="Calendar2" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                   <DateInput ID="diEdtDTSJDUED" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy" >
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Invoice:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCSJINVC" runat="server" Text='<%# Bind("VCSJINVC") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Description:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCSJDESC" runat="server" Rows="3"
                                                    Text='<%# Bind("VCSJDESC") %>' TextMode="MultiLine" CssClass="vp-input">
                                                </asp:TextBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Status:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server" Enabled="false"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                            </span></div>
                                    </div></div>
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
