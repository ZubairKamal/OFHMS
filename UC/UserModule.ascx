<%@ Control Language="C#" AutoEventWireup="true" CodeFile="UserModule.ascx.cs" Inherits="UC_UserModule" %>

<div class="vp-uc-wrap">
    <telerik:RadCodeBlock ID="oRadCodeBlock" runat="server">
        <script type="text/javascript">
            function RowDblClick(sender, eventArgs) {
                sender.get_masterTableView().editItem(eventArgs.get_itemIndexHierarchical());
            }

        </script>


    </telerik:RadCodeBlock>

    <telerik:RadScriptBlock ID="oRadScriptBlock" runat="server">
        <script type="text/javascript">
            function CheckAll() {
                var intIndex = 0;
                var rowCount = document.getElementById('UserModule_chkTest').getElementsByTagName("input").length;
                for (intIndex = 0; intIndex < rowCount; intIndex++) {
                    if (document.getElementById('UserModule_checkAll').checked == true) {
                        if (document.getElementById("UserModule_chkTest" + "_" + intIndex)) {
                            if (document.getElementById("UserModule_chkTest" + "_" + intIndex).disabled != true)
                                document.getElementById("UserModule_chkTest" + "_" + intIndex).checked = true;
                        }
                    }
                    else {
                        if (document.getElementById("UserModule_chkTest" + "_" + intIndex)) {
                            if (document.getElementById("UserModule_chkTest" + "_" + intIndex).disabled != true)
                                document.getElementById("UserModule_chkTest" + "_" + intIndex).checked = false;
                        }
                    }
                }
            }

            function ClearAll() {
                var intIndex = 0;
                var flag = 0;
                var rowCount = document.getElementById('UserModule_chkTest').getElementsByTagName("input").length;
                for (intIndex = 0; intIndex < rowCount; intIndex++) {
                    if (document.getElementById("UserModule_chkTest" + "_" + intIndex)) {
                        if (document.getElementById("UserModule_chkTest" + "_" + intIndex).checked == true) {
                            flag = 1;
                        }
                        else {
                            flag = 0;
                            break;
                        }
                    }
                }
                if (flag == 0)
                    document.getElementById('UserModule_checkAll').checked = false;
                else
                    document.getElementById('UserModule_checkAll').checked = true;

            }

        </script>
    
    </telerik:RadScriptBlock>


    <telerik:RadAjaxManager ID="ramUC" runat="server">
    </telerik:RadAjaxManager>
    <div id="divMsg" runat="server" visible="false" class="vp-alert">
    </div>
    <div class="vp-mb-1">
        <telerik:RadWindowManager ID="oRadWindowManager" runat="server" Skin="Sunset">
        </telerik:RadWindowManager>



        <div class="vp-card vpCard">
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">User Modules</h3></div>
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INUSCODE, INUSVRSN">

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
                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INUSCODE"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Name" HeaderText="Name" DataField="VCUSNAME">
                              <HeaderStyle Width="130px" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="UserID" HeaderText="User ID" DataField="VCUSIDNT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Password" HeaderText="Password" Display="false" DataField="VCUSPSWD">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="AMCODE" HeaderText="AM Code" Display="false" DataField="INAMCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Service" HeaderText="Service" DataField="VCAMDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DPCODE" HeaderText="DPCODE" Display="false" DataField="INDPCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="IsLogin" HeaderText="Is Logged in" DataField="BTUSLOGN">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="OBCODE" HeaderText="OBCODE" Display="false" DataField="INOBCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="YSCODE" HeaderText="YSCODE" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" DataField="VCYSDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INUSVRSN">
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

            <div class="vp-form-row-f"><span class="vp-form-control-f">
                    <asp:CheckBox ID="checkAll" runat="server" Text="Select/Unselect" CssClass="vp-checkbox" onclick="CheckAll();" />
                    <asp:CheckBoxList ID="chkTest" runat="server" CssClass="vp-checkbox" onclick="ClearAll();">
                        <asp:ListItem Text="Test 1" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Test 2" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Test 3" Value="2"></asp:ListItem>
                    </asp:CheckBoxList>
            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Code:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINUSCODE" runat="server" Enabled="false" Text='<%# Bind("INUSCODE") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">User ID:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCUSIDNT" runat="server" Text='<%# Bind("VCUSIDNT") %>' CssClass="vp-input"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvVCUSIDNT" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCUSIDNT" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Name:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCUSNAME" runat="server" Text='<%# Bind("VCUSNAME") %>' CssClass="vp-input"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvVCUSNAME" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCUSNAME" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Service:</span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCAMDESC" runat="server" Enabled="true"
                                                    MarkFirstMatch="True" Width="254">
                                                </telerik:RadComboBox>
                                                <asp:CompareValidator ID="cvcboEdtVCAMDESC" runat="server"
                                                    SetFocusOnError="true"
                                                    ValueToCompare="Please Select a Service"
                                                    Operator="NotEqual"
                                                    ControlToValidate="cboEdtVCAMDESC"
                                                    ForeColor="Red"
                                                    ErrorMessage="*" />
                                            </span></div>
                                    </div><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Password:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCUSPSWD" runat="server" Text='<%# Bind("VCUSPSWD") %>' CssClass="vp-input"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvVCUSPSWD" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCUSPSWD" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Confirm:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCUSPSWDCnfrm" runat="server" Text='<%# Bind("VCUSPSWD") %>' CssClass="vp-input"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvVCUSPSWDCnfrm" runat="server" SetFocusOnError="true"
                                                    ControlToValidate="txtEdtVCUSPSWDCnfrm" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <asp:CompareValidator ID="cvVCUSPSWDCnfrm" runat="server"
                                                        ControlToValidate="txtEdtVCUSPSWDCnfrm"
                                                        ControlToCompare="txtEdtVCUSPSWD"
                                                        ForeColor="Red"
                                                        ErrorMessage="Password Mismatch" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Status:</span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server"
                                                    MarkFirstMatch="True" Width="254">
                                                </telerik:RadComboBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">Version:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINUSVRSN" runat="server" Enabled="false" Text='<%# Bind("INUSVRSN") %>' CssClass="vp-input vp-readonly">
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
