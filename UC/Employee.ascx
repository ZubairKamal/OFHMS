<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Employee.ascx.cs" Inherits="UC_Employee" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Employee</h3></div>
            <div class="vp-card-body vpCard__body">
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
                OnCancelCommand="oRadGrid_CancelCommand" 
                >

                <GroupingSettings CaseSensitive="false" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                    <ClientEvents OnRowDblClick="RowDblClick" />
                </ClientSettings>
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INEMCODE, INEMVRSN">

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
                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INEMCODE"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Acronym" HeaderText="Employee ID" DataField="VCEMACRN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Title" HeaderText="Title" Display="false" DataField="VCEMTITL">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Name" HeaderText="Name" DataField="VCEMNAME"
                            AutoPostBackOnFilter="true" FilterControlWidth="150">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCEMFNAM" HeaderText="VCEMFNAM" Display="false" DataField="VCEMFNAM">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INDSCODE" HeaderText="INDSCODE" Display="false" DataField="INDSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCEMOJDS" HeaderText="VCEMOJDS" Display="false" DataField="VCEMOJDS">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INETCODE" HeaderText="INETCODE" Display="false" DataField="INETCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INDPCODE" HeaderText="INDPCODE" Display="false" DataField="INDPCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="MNEMSALR" HeaderText="Salary" DataField="MNEMSALR">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="MNEMFSAL" HeaderText="MNEMFSAL" Display="false" DataField="MNEMFSAL">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INEMALLW" HeaderText="INEMALLW" Display="false" DataField="INEMALLW">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCEMNICD" HeaderText="VCEMNICD" Display="false" DataField="VCEMNICD">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCEMADDR" HeaderText="VCEMADDR" Display="false" DataField="VCEMADDR">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCEMCONT" HeaderText="VCEMCONT" Display="false" DataField="VCEMCONT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCEMQLFC" HeaderText="VCEMQLFC" Display="false" DataField="VCEMQLFC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DTEMJOIN" HeaderText="Joining" DataField="DTEMJOIN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DTEMRSGN" HeaderText="DTEMRSGN" Display="false" DataField="DTEMRSGN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DTEMSIIN" HeaderText="DTEMSIIN" Display="false" DataField="DTEMSIIN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DTEMSIOF" HeaderText="DTEMSIOF" Display="false" DataField="DTEMSIOF">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INEMWKHR" HeaderText="INEMWKHR" Display="false" DataField="INEMWKHR">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INEMALEV" HeaderText="INEMALEV" Display="false" DataField="INEMALEV">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INEMCLEV" HeaderText="INEMCLEV" Display="false" DataField="INEMCLEV">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INEMSLEV" HeaderText="INEMSLEV" Display="false" DataField="INEMSLEV">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INEMSTLV" HeaderText="INEMSTLV" Display="false" DataField="INEMSTLV">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INAMCODE" HeaderText="INAMCODE" Display="false" DataField="INAMCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INEMVRSN">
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
                        
                            <div class="vp-edit-form-header">Employee</div>
                            <div class="vp-inline-form-grid"><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Code:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINEMCODE" runat="server" Enabled="false" Text='<%# Bind("INEMCODE") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Employee ID:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCEMACRN" runat="server" Text='<%# Bind("VCEMACRN") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Name:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCEMNAME" runat="server" Text='<%# Bind("VCEMNAME") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtVCEMNAME" runat="server" 
                                                    ControlToValidate="txtEdtVCEMNAME" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Father's Name:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCEMFNAM" runat="server" Text='<%# Bind("VCEMFNAM") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 


                                    </div><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Department:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCDPDESC" runat="server"
                                                    MarkFirstMatch="True" Width="140">
                                                </telerik:RadComboBox>
                                             
                                                <asp:CompareValidator ID="cvcboEdtVCPCDESC" runat="server"
                                                        ValueToCompare="None" 
                                                        SetFocusOnError="true"
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCDPDESC"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Salary:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNEMSALR" runat="server" Text='<%# Bind("MNEMSALR") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtMNEMSALR" runat="server" 
                                                    ControlToValidate="txtEdtMNEMSALR" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Sign In:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtDTEMSIIN" runat="server" Text='<%# Bind("DTEMSIIN") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Sign Off:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtDTEMSIOF" runat="server" Text='<%# Bind("DTEMSIOF") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 


                                    </div><div class="vp-form-table">


                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Joining Date: 
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTEMJOIN" runat="server" Width="165" DateInput-ReadOnly="true" Skin="Sunset">
                                                    <Calendar ID="cEdtDTEMJOIN" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                    <DateInput ID="diEdtDTEMJOIN" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Status:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server"
                                                    MarkFirstMatch="True" Width="140">
                                                </telerik:RadComboBox>
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Version:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINEMVRSN" runat="server" Enabled="false" Text='<%# Bind("INEMVRSN") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                             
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
