<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Vendor.ascx.cs" Inherits="UC_Vendor" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Vendor</h3></div>
            <div class="vp-card-body vpCard__body">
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INVNCODE, INVNVRSN">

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
                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INVNCODE"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Acronym" HeaderText="Acronym" Display="false" DataField="VCVNACRN">
                        <HeaderStyle Width="30px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Title" HeaderText="Title" DataField="VCVNTITL">
                        <HeaderStyle Width="50px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Name" HeaderText="Name" DataField="VCVNNAME"
                            AutoPostBackOnFilter="true" FilterControlWidth="50">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Rate" HeaderText="Rate" DataField="MNVNRATE" Display="false"
                            AutoPostBackOnFilter="true" FilterControlWidth="50">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Balance" HeaderText="Balance" DataField="MNVNAMNT"
                            AutoPostBackOnFilter="true" FilterControlWidth="50">
                        <HeaderStyle Width="150px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status"
                            DataField="INYSCODE">
                        <HeaderStyle Width="50px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false"
                            DataField="INVNVRSN">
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
                        
                            <div class="vp-edit-form-header">Vendor</div>
                            <div class="vp-inline-form-grid"><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Code:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINVNCODE" runat="server" Enabled="false" Text='<%# Bind("INVNCODE") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                            </span></div> 
                                       <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Acronym:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCVNACRN" runat="server" Enabled="false" Text='<%# Bind("VCVNACRN") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                            </span></div>
                                       <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Title:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCVNTITL" runat="server" Text='<%# Bind("VCVNTITL") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                    <asp:RequiredFieldValidator ID="rfvVCVNTITL" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCVNTITL" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Name:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCVNNAME" runat="server" Text='<%# Bind("VCVNNAME") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                    <asp:RequiredFieldValidator ID="rfvVCVNNAME" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCVNNAME" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                    </div><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Rate:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNVNRATE" runat="server" Text='<%# Bind("MNVNRATE") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                    <asp:RequiredFieldValidator ID="rfvMNVNRATE" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtMNVNRATE" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Balance:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNVNAMNT" runat="server" Text='<%# Bind("MNVNAMNT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                    <asp:RequiredFieldValidator ID="rfvMNVNAMNT" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtMNVNAMNT" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Status:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server"
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Version:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINVNVRSN" runat="server" Enabled="false" Text='<%# Bind("INVNVRSN") %>' CssClass="vp-input vp-readonly">
                                                </asp:TextBox>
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
