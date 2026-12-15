<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Customer1.ascx.cs" Inherits="UC_Customer" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Customer</h3></div>
            <div class="vp-card-body vpCard__body">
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
                OnCancelCommand="oRadGrid_CancelCommand" 
                >

                <GroupingSettings CaseSensitive="false" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                    <ClientEvents OnRowDblClick="RowDblClick" />
                </ClientSettings>
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INCSCODE, INCSVRSN">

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
                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INCSCODE"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Acronym" HeaderText="Acronym" Display="false" DataField="VCCSACRN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Name" HeaderText="Name" DataField="VCCSNAME">
                              <HeaderStyle Width="130px" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Contact" HeaderText="Contact" DataField="VCCONAME">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Address" HeaderText="Address" DataField="VCCSADDR">
                              <HeaderStyle Width="350px" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Outstanding" HeaderText="Outstanding" Display="false" DataField="MNCSAMNT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Terms" HeaderText="Terms" DataField="TICSTERM">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INCSVRSN">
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
                                                <asp:TextBox ID="txtEdtINCSCODE" runat="server" Enabled="false" Text='<%# Bind("INCSCODE") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Type:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCITTYPE" runat="server" Text='<%# Bind("VCITTYPE") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                    <asp:RequiredFieldValidator ID="rfvVCITTYPE" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCITTYPE" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Brand:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCITBRAN" runat="server" Text='<%# Bind("VCITBRAN") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Size:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCITSIZE" runat="server" Text='<%# Bind("VCITSIZE") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div>
                                    </div><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Material:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCITMATR" runat="server" Text='<%# Bind("VCITMATR") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Processing:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCITPROC" runat="server" Text='<%# Bind("VCITPROC") %>' CssClass="vp-input"></asp:TextBox>
                                             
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
                                                <asp:TextBox ID="txtEdtINCSVRSN" runat="server" Enabled="false" Text='<%# Bind("INCSVRSN") %>' CssClass="vp-input vp-readonly">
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
