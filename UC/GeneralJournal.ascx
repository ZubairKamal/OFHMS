<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GeneralJournal.ascx.cs" Inherits="UC_GeneralJournal" %>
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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">General Journal</h3></div>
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
                    </telerik:RadDatePicker></span><span class="vp-col"></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnRefresh" runat="server" OnClick="ibtnRefresh_Click" ToolTip="Refresh Report"   Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" /></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnPrint" runat="server" OnClick="ibtnPrint_Click" ToolTip="Print selected voucher"   Text="Print" CssClass="vpToolBtn vpToolBtn--print" /></span></div>
</div>
        <div class="vp-mb-1 vp-grid-wrap">
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset" PageSize="200" Width="100%"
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="BIGJVNMB">

                    <PagerStyle AlwaysVisible="True"></PagerStyle>

                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>
                    <Columns>

                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="BIGJVNMB"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="ReferenceNo" HeaderText="Reference" Display="false" DataField="VCGJNMBR">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Date" HeaderText="Date" DataField="DTGJDATE" AutoPostBackOnFilter="true">
                            <HeaderStyle Width="90px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DebitCode" HeaderText="DebitCode" Display="false" DataField="INDRCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Debit" HeaderText="Debit" DataField="VCDRNAME" AutoPostBackOnFilter="true">
                            <HeaderStyle Width="150px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CreditCode" HeaderText="CreditCode" Display="false" DataField="INCRCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Credit" HeaderText="Credit" DataField="VCCRNAME" AutoPostBackOnFilter="true">
                            <HeaderStyle Width="150px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DepartmentCode" HeaderText="DepartmentCode" Display="false" DataField="INDPCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Department" HeaderText="Department" Display="false" DataField="VCDPDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PaidReceived" HeaderText="Paid / Received" DataField="VCGJTITL"
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="100px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Description" HeaderText="Description" DataField="VCGJDESC"
                            AutoPostBackOnFilter="true" FilterControlWidth="250">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Amount" HeaderText="Amount" DataField="MNGJAMNT"
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="70px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Month" HeaderText="Month" Display="false" DataField="VCGJMNTH">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="EntryType" HeaderText="EntryType" Display="false" DataField="INETCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INGJVRSN">
                        </telerik:GridBoundColumn>

                    </Columns>
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                <EditFormSettings EditFormType="Template">
                    <EditColumn UniqueName="EditCommandColumn1">
                    </EditColumn>
                    <FormTemplate>
<div class="vp-inline-form">
                        
                            <div class="vp-edit-form-header">Journal Voucher :</div>

                            <div class="vp-form-info"><span class="vp-form-info-item">Date(<asp:Label ID="lblDTGJDATE" runat="server" Text='<%# Bind("DTGJDATE") %>'></asp:Label>)</span><span class="vp-form-info-item">Ref.(<asp:Label ID="lblVCGJNMBR" runat="server" Text='<%# Bind("VCGJNMBR") %>'></asp:Label>)</span><span class="vp-form-info-item">Month(<asp:Label ID="lblVCGJMNTH" runat="server" Text='<%# Bind("VCGJMNTH") %>'></asp:Label>)</span><span class="vp-form-info-item">JV/No.(<asp:Label ID="lblBIGJVNMB" runat="server" Text='<%# Bind("BIGJVNMB") %>'></asp:Label>)</span><span class="vp-form-info-item">Ver.(<asp:Label ID="lblINGJVRSN" runat="server" Text='<%# Bind("INGJVRSN") %>'></asp:Label>)</span></div>

                            <div class="vp-inline-form-grid"><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Date: 
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpDate" runat="server" Width="282" DateInput-ReadOnly="true" Skin="Sunset">
                                                    <Calendar ID="Calendar1" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                    <DateInput ID="diDate" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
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
                                                Debit:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCDRNAME" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCDRNAME" runat="server"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCDRNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Credit:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCCRNAME" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCCRNAME" runat="server"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCCRNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Amount:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNGJAMNT" runat="server" Text='<%# Bind("MNGJAMNT") %>' CssClass="vp-input"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtMNGJAMNT" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtMNGJAMNT" ErrorMessage="" ForeColor="Red"></asp:RequiredFieldValidator>

                                            </span></div> 
                                    </div><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Paid / Received:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCGJTITL" runat="server" Text='<%# Bind("VCGJTITL") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Desctription:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCGJDESC" runat="server" Rows="3"
                                                    Text='<%# Bind("VCGJDESC") %>' TextMode="MultiLine" CssClass="vp-input">
                                                </asp:TextBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Enty Type:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCETNAME" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCETNAME" runat="server"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCETNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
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
