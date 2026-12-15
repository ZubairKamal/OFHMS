<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Invoice.ascx.cs" Inherits="UC_Invoice" %>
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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Invoice</h3></div>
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
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset" CssClass="MyGridClass"
                AllowPaging="True"
                ShowStatusBar="True"
                PagerStyle-AlwaysVisible="true"
                AllowAutomaticDeletes="True" 
                OnUpdateCommand="oRadGrid_UpdateCommand"
                OnInsertCommand="oRadGrid_InsertCommand"
                OnDeleteCommand="oRadGrid_DeleteCommand"
                OnItemDataBound="oRadGrid_ItemDataBound"
                OnPreRender="oRadGrid_PreRender"
                OnNeedDataSource="oRadGrid_NeedDataSource"
                OnItemCommand="oRadGrid_ItemCommand" 
                OnItemCreated="oRadGrid_ItemCreated"
                OnCancelCommand="oRadGrid_CancelCommand" 
                OnDetailTableDataBind="oRadGrid_DetailTableDataBind"
                >

                <GroupingSettings CaseSensitive="false" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                    <ClientEvents OnRowDblClick="RowDblClick" />
                </ClientSettings>
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INICCODE, INICVRSN" Name="Order">

                    <PagerStyle AlwaysVisible="True"></PagerStyle>

                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>


<%-- Grid Columns & Insert / Update fields for the Detail table to be defined under <DetailTables> under <Columns> --%>
                    <DetailTables>
                        <telerik:GridTableView DataKeyNames="INIICODE, INICCODE" Width="100%" 
                        runat="server" CommandItemDisplay="Top" Name="OrderDetail">

                        
                            <ParentTableRelation>
                                <telerik:GridRelationFields DetailKeyField="INICCODE" MasterKeyField="INICCODE" />
                            </ParentTableRelation>
                                 <Columns>

                                    <telerik:GridTemplateColumn UniqueName="Code" HeaderText="Code" Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINIICODE" runat="server" Text='<%# Bind("INIICODE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Item" HeaderText="Item">
                                        <HeaderStyle Width="300px"></HeaderStyle>
                                        
                                        <%-- Grid Columns for the Child table to be defined in every <telerik:GridTemplateColumn> --%>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVCITNAME" runat="server" Text='<%# Bind("VCITNAME") %>'></asp:Label>
                                        </ItemTemplate>

                                        <%-- Insert /  Update Fields for the Child table to be defined in every <telerik:GridTemplateColumn> --%>
                                        <EditItemTemplate>
                                            <telerik:RadComboBox 
                                                ID="cboEdtVCITNAME" 
                                                runat="server"
                                                Width="175"
                                                MarkFirstMatch="True">
                                            </telerik:RadComboBox>
                                            <asp:CompareValidator ID="cvcboEdtVCITNAME" runat="server"
                                                    SetFocusOnError="true"
                                                    ValueToCompare="None" 
                                                    Operator="NotEqual" 
                                                    ControlToValidate="cboEdtVCITNAME"
                                                    ForeColor="Red"
                                                    ErrorMessage="Must select an Item" />
                                        </EditItemTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Quantity" HeaderText="Quantity">

                                        <ItemTemplate>
                                            <asp:Label ID="lblINIIQNTY" runat="server" Text='<%# Bind("INIIQNTY") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Right" />
                                    
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtINIIQNTY" runat="server" Text='<%# Bind("INIIQNTY") %>' CssClass="vp-input"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtEdtINIIQNTY" runat="server" 
                                                    SetFocusOnError="true"
                                                    ControlToValidate="txtEdtINIIQNTY" 
                                                    ErrorMessage="Must provide a valid Quantity" 
                                                    ForeColor="Red" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Rate" HeaderText="Rate">

                                        <ItemTemplate>
                                            <asp:Label ID="lblMNIIRATE" runat="server" 
                                                    Text='<%# Convert.ToDouble(Eval("MNIIRATE")).ToString("##,###0.00") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Right" />
                                    
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtMNIIRATE" runat="server" Text='<%# Bind("MNIIRATE") %>' CssClass="vp-input"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtEdtMNIIRATE" runat="server" 
                                                    SetFocusOnError="true"
                                                    ControlToValidate="txtEdtMNIIRATE" 
                                                    ErrorMessage="Must provide a valid Rate" 
                                                    ForeColor="Red" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Description" HeaderText="Description">

                                        <ItemTemplate>
                                            <asp:Label ID="lblVCIIDESC" runat="server" Text='<%# Bind("VCIIDESC") %>'></asp:Label>
                                        </ItemTemplate>
                                    
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtVCIIDESC" runat="server" Text='<%# Bind("VCIIDESC") %>' CssClass="vp-input"></asp:TextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Version" HeaderText="Version" Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINIIVRSN" runat="server" Text='<%# Bind("INIIVRSN") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="DeleteColumn1">

                                        <HeaderStyle Width="20px" />
                                        <ItemStyle HorizontalAlign="Center" CssClass="MyImageButton" />
                                                        <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" CssClass="vpGridBtn vpGridBtn--delete" title="Delete" Text="" OnClientClick="return confirm('Are you sure you want to delete the selected item?');" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                                </Columns>
        
                        </telerik:GridTableView>
                    
                    </DetailTables>



<%-- Grid Columns for the Master table to be defined here --%>

                    <Columns>
                        <telerik:GridTemplateColumn UniqueName="EditCommandColumn">

                            <ItemStyle CssClass="MyImageButton" />
                            <HeaderStyle Width="50px" />
                                            <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" CssClass="vpGridBtn vpGridBtn--edit" title="Edit" Text=""  />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INICCODE" 
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CustmCode" HeaderText="CustmCode" Display="false" DataField="INCSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Customer" HeaderText="Customer" DataField="VCCSNAME" AutoPostBackOnFilter="true">
                            <HeaderStyle Width="170px"></HeaderStyle>
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="InvoiceNo" HeaderText="Invoice No." DataField="VCICNMBR">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="InvoiceDate" HeaderText="Invoice Date" DataField="DTICDATE">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="GST" HeaderText="GST" Display="false" DataField="MNICGSTX">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="InvoiceAmount" HeaderText="Amount" Display="false" DataField="MNICAMNT">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="DCCode" HeaderText="DC Code" Display="false" DataField="INDCCODE">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="DCNo" HeaderText="DC. No." DataField="VCDCNMBR">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="PONo" HeaderText="PO. No." DataField="VCPONMBR">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="QTNo" HeaderText="QT. No." DataField="VCQTOREF">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="ServiceCode" HeaderText="ServiceCode" Display="false" DataField="INAMCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="GST" HeaderText="GST" Display="false" DataField="VCAMGSTN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="NTN" HeaderText="NTN" Display="false" DataField="VCAMNTNN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Service" HeaderText="Service" Display="false" DataField="VCAMDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="StatusCode" HeaderText="StatusCode" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="true" DataField="VCYSDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INICVRSN">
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


<%-- Insert /  Update Fields for the Master table to be defined here --%>

                    <FormTemplate>
<div class="vp-inline-form">
                        
                            <div class="vp-edit-form-header">Invoice :</div>

                            <div class="vp-form-info"><span class="vp-form-info-item">Invoice Code: <asp:Label ID="lblINICCODE" runat="server" Text='<%# Bind("INICCODE") %>'></asp:Label></span><span class="vp-form-info-item">PO No.: <asp:Label ID="lblVCPONMBR" runat="server" Text='<%# Bind("VCPONMBR") %>'></asp:Label></span><span class="vp-form-info-item">DC No.: <asp:Label ID="lblVCDCNMBR" runat="server" Text='<%# Bind("VCDCNMBR") %>'></asp:Label></span><span class="vp-form-info-item">QT No.: <asp:Label ID="lblVCQTOREF" runat="server" Text='<%# Bind("VCQTOREF") %>'></asp:Label></span><span class="vp-form-info-item">Ver.: <asp:Label ID="lblINICVRSN" runat="server" Text='<%# Bind("INICVRSN") %>'></asp:Label></span></div>

                            <div class="vp-inline-form-grid"><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Customer:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCCSNAME" runat="server" Enabled="true"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCCSNAME" runat="server"
                                                    SetFocusOnError="true"
                                                    ValueToCompare="None" 
                                                    Operator="NotEqual" 
                                                    ControlToValidate="cboEdtVCCSNAME"
                                                    ForeColor="Red"
                                                    ErrorMessage="*" />
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                DC Number:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCDCNMBR" runat="server" Enabled="true"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCDCNMBR" runat="server"
                                                    SetFocusOnError="true"
                                                    ValueToCompare="None" 
                                                    Operator="NotEqual" 
                                                    ControlToValidate="cboEdtVCDCNMBR"
                                                    ForeColor="Red"
                                                    ErrorMessage="*" />
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Status:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server" Enabled="false"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                            </span></div>

                                    </div><div class="vp-form-table">
                                        
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Invoice No.:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCICNMBR" runat="server" Text='<%# Bind("VCICNMBR") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtVCICNMBR" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCICNMBR" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>

                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Invoice Date:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTICDATE" runat="server" DateInput-ReadOnly="true" Skin="Sunset" Width="280" 
                                                            DbSelectedDate='<%# Bind("DTICDATE") %>' >
                                                    <Calendar ID="Calendar2" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                   <DateInput ID="diEdtDTICDATE" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy" >
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                             
                                                <asp:RequiredFieldValidator ID="rfvrdpEdtDTICDATE" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="rdpEdtDTICDATE" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>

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
