<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Transaction.ascx.cs" Inherits="UC_Transaction" %>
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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Cash Book</h3></div>
            <div class="vp-card-body vpCard__body">
<div class="vp-filter-bar vp-card-filter vp-toolbar-filters">
<div class="vp-filter-row"><span class="vp-filter-label">From:</span><span class="vp-filter-item"><telerik:RadDatePicker ID="rdpFrom" runat="server" DateInput-ReadOnly="False" Skin="Sunset">
                        <Calendar ID="Calendar1" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                            ViewSelectorText="x" Skin="Sunset">
                        </Calendar>
                        <DateInput ID="DateInput1" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                        </DateInput>
                        <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                    </telerik:RadDatePicker></span><span class="vp-filter-label">To:</span><span class="vp-filter-item"><telerik:RadDatePicker ID="rdpTo" runat="server" DateInput-ReadOnly="False" Skin="Sunset">
                        <Calendar ID="Calendar2" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                            ViewSelectorText="x" Skin="Sunset">
                        </Calendar>
                        <DateInput ID="DateInput2" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                        </DateInput>
                        <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                    </telerik:RadDatePicker></span><span class="vp-col"></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnRefresh" runat="server" OnClick="ibtnRefresh_Click" ToolTip="Refresh Grid"   Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" /></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnPrint" runat="server" OnClick="ibtnPrint_Click" ToolTip="Print Selected Voucher"   Text="Print" CssClass="vpToolBtn vpToolBtn--print" /></span></div>
</div>
        <div class="vp-mb-1 vp-grid-wrap">
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset" PageSize="50" Width="100%"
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INTRCODE">

                    <PagerStyle AlwaysVisible="True"></PagerStyle>

                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>
                    <Columns>
                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" Display="false" DataField="INTRCODE"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Date" HeaderText="Date" AutoPostBackOnFilter="true" 
                            DataField="DTTRDATE">
                            <HeaderStyle Width="90px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VoucherTypeCode" HeaderText="VoucherTypeCode" Display="false"
                            DataField="INVTCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VoucherTypeAcronym" HeaderText="Type" Display="false"
                            DataField="VCVTACRN">
                            <HeaderStyle Width="50px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VoucherTypeDesc" HeaderText="VoucherTypeDesc" Display="false"
                            DataField="VCVTDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="ReferenceNo" HeaderText="Reference" AutoPostBackOnFilter="true" 
                            DataField="VCTRNMBR">
                            <HeaderStyle Width="140px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VoucherNo" HeaderText="VoucherNo" Display="false"
                            DataField="BITRVNMB">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="AccountCode" HeaderText="AccountCode" Display="false"
                            DataField="INACCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Account" HeaderText="Account" DataField="VCACNAME" 
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="150px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DepartmentCode" HeaderText="DepartmentCode" Display="false"
                            DataField="INDPCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Department" HeaderText="Department" Display="false"
                            DataField="VCDPDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PaidReceived" HeaderText="Paid / Received" DataField="VCTRTITL"
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="100px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Description" HeaderText="Description" DataField="VCTRDESC"
                            AutoPostBackOnFilter="true" FilterControlWidth="250">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Amount" HeaderText="Amount" DataField="MNTRAMNT"
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="70px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CostCenterCode" HeaderText="CostCenterCode" Display="false"
                            DataField="INCCCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CostCenter" HeaderText="CostCenter" Display="false"
                            DataField="VCVTDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Invoice" HeaderText="Invoice" Display="false"
                            DataField="VCTRINVC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="ChequeDepositSlip" HeaderText="ChequeDepositSlip" Display="false"
                            DataField="VCTRCHQD">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Month" HeaderText="Month" Display="false"
                            DataField="VCTRMNTH">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="ServiceCode" HeaderText="ServiceCode" Display="false"
                            DataField="INAMCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="false"
                            DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false"
                            DataField="INTRVRSN">
                        </telerik:GridBoundColumn>

                    </Columns>
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                <EditFormSettings EditFormType="Template">
                    <EditColumn UniqueName="EditCommandColumn1">
                    </EditColumn>
                    <FormTemplate>
<div class="vp-inline-form">
                        
                            <div class="vp-edit-form-header">Voucher :</div>
                            <div class="vp-notice vp-notice-warning">How to resolve Wrongly Posted Entry? If an entry is posted wrongly then just mark its status as REVERSED and click update.</div>
                            <div class="vp-notice vp-notice-info">Withdrawal or Deposit: If cash is withdrawn then VT: BANK PAYMENT and Acount: CONTRA, if it's deposited then VT: BANK RECEIPT and Account: CONTRA.</div>

                            <div class="vp-form-info"><span class="vp-form-info-item">Date(<asp:Label ID="lblDTTRDATE" runat="server" Text='<%# Bind("DTTRDATE") %>'></asp:Label>)</span><span class="vp-form-info-item">Code(<asp:Label ID="lblINTRCODE" runat="server" Text='<%# Bind("INTRCODE") %>'></asp:Label>)</span><span class="vp-form-info-item">Ref.(<asp:Label ID="lblVCTRNMBR" runat="server" Text='<%# Bind("VCTRNMBR") %>'></asp:Label>)</span><span class="vp-form-info-item">Month(<asp:Label ID="lblVCTRMNTH" runat="server" Text='<%# Bind("VCTRMNTH") %>'></asp:Label>)</span><span class="vp-form-info-item">V/No.(<asp:Label ID="lblBITRVNMB" runat="server" Text='<%# Bind("BITRVNMB") %>'></asp:Label>)</span><span class="vp-form-info-item">Ver.(<asp:Label ID="lblINTRVRSN" runat="server" Text='<%# Bind("INTRVRSN") %>'></asp:Label>)</span></div>

                            <div class="vp-inline-form-grid"><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Date: 
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpDate" runat="server" Width="282" DateInput-ReadOnly="false" Skin="Sunset">
                                                    <Calendar ID="Calendar1" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                    <DateInput ID="diDate" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                            </span></div>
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
                                                        ValueToCompare="None" 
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
                                                Amount:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNTRAMNT" runat="server" Text='<%# Bind("MNTRAMNT") %>' CssClass="vp-input"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtMNTRAMNT" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtMNTRAMNT" ErrorMessage="" ForeColor="Red"></asp:RequiredFieldValidator>

                                            </span></div> 

                                    </div><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Paid / Recvd.:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCTRTITL" runat="server" Text='<%# Bind("VCTRTITL") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Chq. / Dep.:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCTRCHQD" runat="server" Text='<%# Bind("VCTRCHQD") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Invoice:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCTRINVC" runat="server" Text='<%# Bind("VCTRINVC") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Description:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCTRDESC" runat="server" Rows="3"
                                                    Text='<%# Bind("VCTRDESC") %>' TextMode="MultiLine" CssClass="vp-input">
                                                </asp:TextBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Status:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server"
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
