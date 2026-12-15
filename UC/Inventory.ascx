<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Inventory.ascx.cs" Inherits="UC_Inventory" %>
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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Inventory</h3></div>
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
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset" 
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INODCODE, INODVRSN" Name="Order">

                    <PagerStyle AlwaysVisible="True"></PagerStyle>

                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>

                    <DetailTables>
                        <telerik:GridTableView DataKeyNames="INIVCODE, INODCODE" Width="100%" 
                        runat="server" CommandItemDisplay="Top" Name="OrderDetail">
                        
                            <ParentTableRelation>
                                <telerik:GridRelationFields DetailKeyField="INODCODE" MasterKeyField="INODCODE" />
                            </ParentTableRelation>
                                 <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Code" HeaderText="Code" Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINIVCODE" runat="server" Text='<%# Bind("INIVCODE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Item" HeaderText="Item">
                                        <HeaderStyle Width="300px"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVCSPDESC" runat="server" Text='<%# Bind("VCSPDESC") %>'></asp:Label>
                                        </ItemTemplate>

                                        <EditItemTemplate>
                                            <telerik:RadComboBox 
                                                ID="cboEdtVCSPDESC" 
                                                runat="server"
                                                MarkFirstMatch="True">
                                            </telerik:RadComboBox>
                                            <asp:CompareValidator ID="cvcboEdtVCSPDESC" runat="server"
                                                    SetFocusOnError="true"
                                                    ValueToCompare="None" 
                                                    Operator="NotEqual" 
                                                    ControlToValidate="cboEdtVCSPDESC"
                                                    ForeColor="Red"
                                                    ErrorMessage="Must select an Item" />
                                        </EditItemTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Quantity" HeaderText="Quantity">

                                        <ItemTemplate>
                                            <asp:Label ID="lblINIVQNTY" runat="server" Text='<%# Bind("INIVQNTY") %>'></asp:Label>
                                        </ItemTemplate>
                                    
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtINIVQNTY" runat="server" Text='<%# Bind("INIVQNTY") %>' CssClass="vp-input"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtEdtINIVQNTY" runat="server" 
                                                    SetFocusOnError="true"
                                                    ControlToValidate="txtEdtINIVQNTY" 
                                                    ErrorMessage="Must provide a valid Quantity" 
                                                    ForeColor="Red" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Rate" HeaderText="Rate">

                                        <ItemTemplate>
                                            <asp:Label ID="lblMNIVRATE" runat="server" Text='<%# Bind("MNIVRATE") %>'></asp:Label>
                                        </ItemTemplate>

                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEdtMNIVRATE" runat="server" Text='<%# Bind("MNIVRATE") %>' CssClass="vp-input"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtEdtMNIVRATE" runat="server" 
                                                    SetFocusOnError="true"
                                                    ControlToValidate="txtEdtMNIVRATE" 
                                                    ErrorMessage="Must provide a valid Rate" 
                                                    ForeColor="Red" />
                                        </EditItemTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Amount" HeaderText="Amount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMNIVAMNT" runat="server" Text='<%# Bind("MNIVAMNT") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Status" HeaderText="Status"  Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINYSCODE" runat="server" Text='<%# Bind("INYSCODE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Version" HeaderText="Version"  Display="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblINIVVRSN" runat="server" Text='<%# Bind("INIVVRSN") %>'></asp:Label>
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
                    
                    <Columns>
                        <telerik:GridTemplateColumn UniqueName="EditCommandColumn">

                            <ItemStyle CssClass="MyImageButton" />
                            <HeaderStyle Width="50px" />
                                            <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" CssClass="vpGridBtn vpGridBtn--edit" title="Edit" Text=""  />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                        <telerik:GridBoundColumn UniqueName="Date" HeaderText="Date" DataField="DTODDATE" AllowFiltering="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INODCODE" Display="false"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VoucherTypeCode" HeaderText="VoucherTypeCode" Display="false"
                            DataField="INVTCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VoucherTypeDesc" HeaderText="Item Type"
                            DataField="VCVTDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="InvoiceNo" HeaderText="InvoiceNo" Display="false"
                            DataField="VCODINVC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="InvoiceDate" HeaderText="InvoiceDate" Display="false"
                            DataField="DTODINVC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DepartmentCode" HeaderText="DepartmentCode" Display="false"
                            DataField="INDPCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Department" HeaderText="Department"
                            DataField="VCDPDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PaidReceived" HeaderText="Paid / Received" DataField="VCODTITL"
                            AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Description" HeaderText="Description" DataField="VCODDESC"
                            AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Amount" HeaderText="Amount" DataField="MNODAMNT"
                            AutoPostBackOnFilter="true">
                            <HeaderStyle Width="100px" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="false"
                            DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false"
                            DataField="INODVRSN">
                        </telerik:GridBoundColumn>

                        <telerik:GridTemplateColumn UniqueName="DeleteColumn">

                            <ItemStyle HorizontalAlign="Center" CssClass="MyImageButton" />
                            <HeaderStyle Width="50px" />
                                           <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" CssClass="vpGridBtn vpGridBtn--delete" title="Delete" Text="" OnClientClick="return confirm('Are you sure you want to delete the selected order?');" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                    </Columns>
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                <EditFormSettings EditFormType="Template">
                    <EditColumn UniqueName="EditCommandColumn1">
                    </EditColumn>
                    <FormTemplate>
<div class="vp-inline-form">
                        
                            <div class="vp-edit-form-header">Inventory Receipt / Issuance Form :</div>

                            <div class="vp-form-info"><span class="vp-form-info-item">Date(<asp:Label ID="lblDTODDATE" runat="server" Text='<%# Bind("DTODDATE") %>'></asp:Label>)</span><span class="vp-form-info-item">Code(<asp:Label ID="lblINODCODE" runat="server" Text='<%# Bind("INODCODE") %>'></asp:Label>)</span><span class="vp-form-info-item">Ver.(<asp:Label ID="lblINODVRSN" runat="server" Text='<%# Bind("INODVRSN") %>'></asp:Label>)</span></div>

                            <div class="vp-inline-form-grid"><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Item Type:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox 
                                                    ID="cboEdtVCVTDESC" 
                                                    runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCVTDESC" runat="server"
                                                        SetFocusOnError="true"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCVTDESC"
                                                        ForeColor="Red"
                                                        ErrorMessage="Must select an Item Type" />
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
                                                        SetFocusOnError="true"
                                                        ValueToCompare="None" 
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCDPDESC"
                                                        ForeColor="Red"
                                                        ErrorMessage="Must select a department" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Paid / Received:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCODTITL" runat="server" Text='<%# Bind("VCODTITL") %>' CssClass="vp-input"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtVCODTITL" runat="server" 
                                                        SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCODTITL" 
                                                        ErrorMessage="Must provide a Name" 
                                                        ForeColor="Red" />
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Invoice:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCODINVC" runat="server" Text='<%# Bind("VCODINVC") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                    </div><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Desctription:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCODDESC" runat="server" Columns="29" Rows="3" TabIndex="5" 
                                                    Text='<%# Bind("VCODDESC") %>' TextMode="MultiLine" CssClass="vp-input">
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
