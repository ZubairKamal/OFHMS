<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Quotation.ascx.cs" Inherits="UC_Quotation" %>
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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Quotation</h3></div>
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INQTCODE, INQTVRSN" Name="Order">

                    <PagerStyle AlwaysVisible="True"></PagerStyle>

                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>



                    <DetailTables>
                        <telerik:GridTableView DataKeyNames="INQICODE, INQTCODE" Width="100%" 
                        runat="server" CommandItemDisplay="Top" Name="OrderDetail">

<%-- Grid Columns for the Child table to be defined here --%>
                        
                            <ParentTableRelation>
                                <telerik:GridRelationFields DetailKeyField="INQTCODE" MasterKeyField="INQTCODE" />
                            </ParentTableRelation>
                                 <Columns>
<%--                                    <telerik:GridTemplateColumn UniqueName="ItemCode" HeaderText="ItemCode" Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINITCODE" runat="server" Text='<%# Bind("INITCODE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="ItemName" HeaderText="Item" Display="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVCITNAME" runat="server" Text='<%# Bind("VCITNAME") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Quantity" HeaderText="Quantity" Display="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINQIQNTY" runat="server" Text='<%# Bind("INQIQNTY") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Rate" HeaderText="Rate" Display="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMNQIRATE" runat="server" Text='<%# Bind("MNQIRATE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

--%>
<%-- Insert /  Update Fields for the Child table to be defined here --%>

                                    <telerik:GridTemplateColumn UniqueName="Code" HeaderText="Code" Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINQICODE" runat="server" Text='<%# Bind("INQICODE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Item" HeaderText="Item">
                                        <HeaderStyle Width="250px"></HeaderStyle>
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
                                            <asp:Label ID="lblINQIQNTY" runat="server" Text='<%# Bind("INQIQNTY") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Right" />
                                    
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtINQIQNTY" runat="server" Text='<%# Bind("INQIQNTY") %>' CssClass="vp-input"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtEdtINQIQNTY" runat="server" 
                                                    SetFocusOnError="true"
                                                    ControlToValidate="txtEdtINQIQNTY" 
                                                    ErrorMessage="Must provide a valid Quantity" 
                                                    ForeColor="Red" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Rate" HeaderText="Rate">

                                        <ItemTemplate>
                                            <asp:Label ID="lblMNQIRATE" runat="server" 
                                                    Text='<%# Convert.ToDouble(Eval("MNQIRATE")).ToString("##,###0.00") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Right" />

                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtMNQIRATE" runat="server" Text='<%# Bind("MNQIRATE") %>' CssClass="vp-input"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtEdtMNQIRATE" runat="server" 
                                                    SetFocusOnError="true"
                                                    ControlToValidate="txtEdtMNQIRATE" 
                                                    ErrorMessage="Must provide a valid Rate" 
                                                    ForeColor="Red" />
                                        </EditItemTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Amount" HeaderText="Amount" Display="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMNQIAMNT" runat="server" Text='<%# Bind("MNQIAMNT") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Right" />

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Description" HeaderText="Description">

                                        <ItemTemplate>
                                            <asp:Label ID="lblVCQIDESC" runat="server" Text='<%# Bind("VCQIDESC") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="250px"></HeaderStyle>
                                    
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtVCQIDESC" runat="server" Text='<%# Bind("VCQIDESC") %>' CssClass="vp-input"></asp:TextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Version" HeaderText="Version" Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINQIVRSN" runat="server" Text='<%# Bind("INQIVRSN") %>'></asp:Label>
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

                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INQTCODE"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="CustmCode" HeaderText="CustmCode" Display="false" DataField="INCSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Customer" HeaderText="Customer" DataField="VCCSNAME" AutoPostBackOnFilter="true">
                            <HeaderStyle Width="170px"></HeaderStyle>
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="Date" HeaderText="Date" DataField="DTQTOREF">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="ContactName" HeaderText="ContactName" Display="false" DataField="VCCONAME">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="ContactDesignation" HeaderText="ContactDesignation" Display="false" DataField="VCCODESG">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="QuotationNo" HeaderText="Quotation No."  DataField="VCQTOREF">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="QuotationDate" HeaderText="Quotation Date" Display="false" DataField="DTQTOREF">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="CustomerReference" HeaderText="Customer Reference" Display="false" DataField="VCQTYREF">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="CustomerReferenceDate" HeaderText="Customer Reference Date" Display="false" DataField="DTQTYREF">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="Amount" HeaderText="Amount" DataField="MNQTAMNT" ItemStyle-HorizontalAlign="Right" AutoPostBackOnFilter="true">
                            <HeaderStyle Width="70px" HorizontalAlign="Right"></HeaderStyle>
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="AmountWords" HeaderText="Amount in Words" Display="false" DataField="VCQTAMNT">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="PaymentTerms" HeaderText="Payment Terms" DataField="TICSTERM">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="ServiceCode" HeaderText="ServiceCode" Display="false" DataField="INAMCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Service" HeaderText="Service" Display="false" DataField="VCAMDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="StatusCode" HeaderText="StatusCode" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="true" DataField="VCYSDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INQTVRSN">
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
                        
                            <div class="vp-edit-form-header">Quotation :</div>

                            <div class="vp-form-info"><span class="vp-form-info-item">Reference Date: <asp:Label ID="lblDTQTOREF" runat="server" Text='<%# Bind("DTQTOREF") %>'></asp:Label></span><span class="vp-form-info-item">Code: <asp:Label ID="lblINQTCODE" runat="server" Text='<%# Bind("INQTCODE") %>'></asp:Label></span><span class="vp-form-info-item">Ver.: <asp:Label ID="lblINQTVRSN" runat="server" Text='<%# Bind("INQTVRSN") %>'></asp:Label></span><span class="vp-form-info-item">Contact Person: <asp:Label ID="lblVCCONAME" runat="server" Text='<%# Bind("VCCONAME") %>'></asp:Label></span><span class="vp-form-info-item">Designation: <asp:Label ID="lblVCCODESG" runat="server" Text='<%# Bind("VCCODESG") %>'></asp:Label></span><span class="vp-form-info-item">Quotation Amount: <asp:Label ID="lblMNQTAMNT" runat="server" Text='<%# Bind("MNQTAMNT") %>'></asp:Label></span><span class="vp-form-info-item">Amount in Words: <asp:Label ID="lblVCQTAMNT" runat="server" Text='<%# Bind("VCQTAMNT") %>'></asp:Label></span></div>

                            <div class="vp-inline-form-grid"><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Quotation No.:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCQTOREF" runat="server" Text='<%# Bind("VCQTOREF") %>' CssClass="vp-input"></asp:TextBox>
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
                                                Status:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server" Enabled="false"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                            </span></div>

                                    </div><div class="vp-form-table">
                                        
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Customer Ref. No.:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCQTYREF" runat="server" Text='<%# Bind("VCQTYREF") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Customer Ref. Date:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTQTYREF" runat="server" DateInput-ReadOnly="true" Skin="Sunset" Width="280" 
                                                            DbSelectedDate='<%# Bind("DTQTYREF") %>' >
                                                    <Calendar ID="Calendar2" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                   <DateInput ID="diEdtDTQTYREF" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy" >
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                             
                                                <asp:RequiredFieldValidator ID="rfvrdpEdtDTQTYREF" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="rdpEdtDTQTYREF" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>

                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Payment Terms:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtTICSTERM" runat="server" Text='<%# Bind("TICSTERM") %>' CssClass="vp-input"></asp:TextBox>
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
