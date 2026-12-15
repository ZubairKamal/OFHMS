<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PurchaseOrder.ascx.cs" Inherits="UC_PurchaseOrder" %>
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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Purchase Order</h3></div>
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INPOCODE, INPOVRSN" Name="Order">

                    <PagerStyle AlwaysVisible="True"></PagerStyle>

                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>



                    <DetailTables>
                        <telerik:GridTableView DataKeyNames="INPICODE, INPOCODE" Width="100%" 
                        runat="server" CommandItemDisplay="Top" Name="OrderDetail">

<%-- Grid Columns for the Child table to be defined here --%>
                        
                            <ParentTableRelation>
                                <telerik:GridRelationFields DetailKeyField="INPOCODE" MasterKeyField="INPOCODE" />
                            </ParentTableRelation>
                                 <Columns>

<%-- Insert /  Update Fields for the Child table to be defined here --%>

                                    <telerik:GridTemplateColumn UniqueName="Code" HeaderText="Code" Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINPICODE" runat="server" Text='<%# Bind("INPICODE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Item" HeaderText="Item">
                                        <HeaderStyle Width="300px"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVCITNAME" runat="server" Text='<%# Bind("VCITNAME") %>'></asp:Label>
                                        </ItemTemplate>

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
                                            <asp:Label ID="lblINPIQNTY" runat="server" Text='<%# Bind("INPIQNTY") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Right" />
                                    
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtINPIQNTY" runat="server" Text='<%# Bind("INPIQNTY") %>' CssClass="vp-input">
                                            </asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtEdtINPIQNTY" runat="server" 
                                                    SetFocusOnError="true"
                                                    ControlToValidate="txtEdtINPIQNTY" 
                                                    ErrorMessage="Must provide a valid Quantity" 
                                                    ForeColor="Red" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Rate" HeaderText="Rate">

                                        <ItemTemplate>
                                            <asp:Label ID="lblMNPIRATE" runat="server" 
                                                    Text='<%# Convert.ToDouble(Eval("MNPIRATE")).ToString("##,###0.00") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Right" />

                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtMNPIRATE" runat="server" Text='<%# Bind("MNPIRATE") %>' CssClass="vp-input"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtEdtMNPIRATE" runat="server" 
                                                    SetFocusOnError="true"
                                                    ControlToValidate="txtEdtMNPIRATE" 
                                                    ErrorMessage="Must provide a valid Rate" 
                                                    ForeColor="Red" />
                                        </EditItemTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Amount" HeaderText="Amount" Display="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMNPIAMNT" runat="server" Text='<%# Bind("MNPIAMNT") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Right" />
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Description" HeaderText="Description">

                                        <ItemTemplate>
                                            <asp:Label ID="lblVCPIDESC" runat="server" Text='<%# Bind("VCPIDESC") %>'></asp:Label>
                                        </ItemTemplate>
                                    
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtVCPIDESC" runat="server" Text='<%# Bind("VCPIDESC") %>' CssClass="vp-input"></asp:TextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Version" HeaderText="Version" Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINPIVRSN" runat="server" Text='<%# Bind("INPIVRSN") %>'></asp:Label>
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

                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INPOCODE" 
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="CustmCode" HeaderText="CustmCode" Display="false" DataField="INCSCODE">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="Customer" HeaderText="Customer" DataField="VCCSNAME" AutoPostBackOnFilter="true">
                            <HeaderStyle Width="170px"></HeaderStyle>
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="VCPOSACC" HeaderText="VCPOSACC" Display="false" DataField="VCPOSACC">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="PONo" HeaderText="PO. No." DataField="VCPONMBR">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="QTNo" HeaderText="QT. No." DataField="VCQTNMBR">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="PODate" HeaderText="PO Date" Display="false" DataField="DTPODATE">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="POAddr" HeaderText="PO Address" Display="false" DataField="VCPOADDR">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="POGST" HeaderText="PO GST" Display="false" DataField="MNPOGSTX">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="NetAmount" HeaderText="Net Amount" DataField="VCPOAMNT" Display="false" 
                            ItemStyle-HorizontalAlign="Right" AutoPostBackOnFilter="true">
                            <HeaderStyle Width="70px" HorizontalAlign="Right"></HeaderStyle>
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="TotalAmount" HeaderText="Amount" DataField="MNPOTAMT" 
                            ItemStyle-HorizontalAlign="Right" AutoPostBackOnFilter="true">
                            <HeaderStyle HorizontalAlign="Right"></HeaderStyle>
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="AmountWords" HeaderText="Amount in Words" Display="false" DataField="VCPOAMNT">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="DeliveryDate" HeaderText="Delivery Date" DataField="DTPODLVR">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="QTCode" HeaderText="QT Code" Display="false" DataField="INQTCODE">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="PaymentTerms" HeaderText="Terms" DataField="TICSTERM">
                            <HeaderStyle Width="45px"></HeaderStyle>
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="ServiceCode" HeaderText="ServiceCode" Display="false" DataField="INAMCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Service" HeaderText="Service" Display="false" DataField="VCAMDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="StatusCode" HeaderText="StatusCode" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="true" DataField="VCYSDESC">
                            <HeaderStyle Width="70px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INPOVRSN">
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
                        
                            <div class="vp-edit-form-header">Purchase Order :</div>

                            <div class="vp-form-info"><span class="vp-form-info-item">PO Date: <asp:Label ID="lblDTPODATE" runat="server" Text='<%# Bind("DTPODATE") %>'></asp:Label></span><span class="vp-form-info-item">Code: <asp:Label ID="lblINPOCODE" runat="server" Text='<%# Bind("INPOCODE") %>'></asp:Label></span><span class="vp-form-info-item">QT No.: <asp:Label ID="Label1" runat="server" Text='<%# Bind("VCQTNMBR") %>'></asp:Label></span><span class="vp-form-info-item">Ver.: <asp:Label ID="lblINPOVRSN" runat="server" Text='<%# Bind("INPOVRSN") %>'></asp:Label></span><span class="vp-form-info-item">PO Amount: <asp:Label ID="lblVCQTNMBR" runat="server" Text='<%# Bind("MNPOAMNT") %>'></asp:Label></span><span class="vp-form-info-item">GST: <asp:Label ID="lblMNPOGSTX" runat="server" Text='<%# Bind("MNPOGSTX") %>'></asp:Label></span><span class="vp-form-info-item">Payment Terms: <asp:Label ID="lblTICSTERM" runat="server" Text='<%# Bind("TICSTERM") %>'></asp:Label></span><span class="vp-form-info-item">PO Total Amount: <asp:Label ID="lblMNPOTAMT" runat="server" Text='<%# Bind("MNPOTAMT") %>'></asp:Label></span><span class="vp-form-info-item">Amount in Words: <asp:Label ID="lblVCPOTAMT" runat="server" Text='<%# Bind("VCPOTAMT") %>'></asp:Label></span></div>

                            <div class="vp-inline-form-grid"><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                PO No.:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPONMBR" runat="server" Text='<%# Bind("VCPONMBR") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 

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
                                                Quotation:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCQTNMBR" runat="server" Enabled="true"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCQTNMBR" runat="server"
                                                    SetFocusOnError="true"
                                                    ValueToCompare="None" 
                                                    Operator="NotEqual" 
                                                    ControlToValidate="cboEdtVCQTNMBR"
                                                    ForeColor="Red"
                                                    ErrorMessage="*" />
                                            </span></div>

                                    </div><div class="vp-form-table">
                                        
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                PO Date:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTPODATE" runat="server" DateInput-ReadOnly="true" Skin="Sunset" Width="280" 
                                                            DbSelectedDate='<%# Bind("DTPODATE") %>' >
                                                    <Calendar ID="clnDTPODATE" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                   <DateInput ID="diEdtDTPODATE" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy" >
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                             
                                                <asp:RequiredFieldValidator ID="rfvrdpEdtDTPODATE" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="rdpEdtDTPODATE" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>

                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Delivery Date:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTPODLVR" runat="server" DateInput-ReadOnly="true" Skin="Sunset" Width="280" 
                                                            DbSelectedDate='<%# Bind("DTPODLVR") %>' >
                                                    <Calendar ID="clnDTPODLVR" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                   <DateInput ID="diEdtDTPODLVR" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy" >
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                             
                                                <asp:RequiredFieldValidator ID="rfvrdpEdtDTPODLVR" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="rdpEdtDTPODLVR" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>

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
