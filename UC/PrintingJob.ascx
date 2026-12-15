<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintingJob.ascx.cs" Inherits="UC_PrintingJob" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">UV Job</h3></div>
            <div class="vp-card-body vpCard__body">
        <div class="vp-mb-1 vp-grid-wrap">
            <telerik:RadGrid ID="oRadGrid" runat="server" AutoGenerateColumns="False" GridLines="None" Skin="Sunset" PageSize="250" Width="100%"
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INPJCODE, INPJVRSN">

                    <PagerStyle AlwaysVisible="True"></PagerStyle>

                    <CommandItemTemplate>
                        <asp:LinkButton ID="btnInsert"  runat="server" CommandName="InitInsert" ToolTip="Add new record"  Text="Add" CssClass="vpToolBtn vpToolBtn--add vpToolBtn--primary" />
                        <asp:LinkButton ID="btnRefresh" runat="server" CommandName="Re bindGrid" ToolTip="Refresh grid"  Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" />
                        <asp:LinkButton ID="btnFilter" runat="server" OnClick="btnFilter_Click" ToolTip="Apply Filter / Remove Filter"  Text="Filter" CssClass="vpToolBtn vpToolBtn--filter" />
                    </CommandItemTemplate>
                    <Columns>
                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" DataField="INPJCODE"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCPJDESC" HeaderText="UV Job Desription" DataField="VCPJDESC"
                            AutoPostBackOnFilter="true" FilterControlWidth="550">
                            <HeaderStyle Width="650px" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCVNNAME" HeaderText="Customer" DataField="VCVNNAME" 
                            AutoPostBackOnFilter="true" FilterControlWidth="150">
                            <HeaderStyle Width="200px" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="MNPJRATE" HeaderText="Rate" DataField="MNPJRATE" AutoPostBackOnFilter="true">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="VCPJDESC1" HeaderText="VCPJDESC1" Display="false" DataField="VCPJDESC1">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCPJTYPE" HeaderText="VCPJTYPE" Display="false" DataField="VCPJTYPE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INVNCODE" HeaderText="INVNCODE" Display="false" DataField="INVNCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCPJCOMP" HeaderText="VCPJCOMP" Display="false" DataField="VCPJCOMP">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCPJBORD" HeaderText="VCPJBORD" Display="false" DataField="VCPJBORD">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCPJPSIZ" HeaderText="VCPJPSIZ" Display="false" DataField="VCPJPSIZ">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCPJCSIZ" HeaderText="VCPJCSIZ" Display="false" DataField="VCPJCSIZ">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INPJPRUP" HeaderText="INPJPRUP" Display="false" DataField="INPJPRUP">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VCPJSSIZ" HeaderText="VCPJSSIZ" Display="false" DataField="VCPJSSIZ">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INPJCOLR" HeaderText="INPJCOLR" Display="false" DataField="INPJCOLR">
                        </telerik:GridBoundColumn>



                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INPJVRSN" HeaderText="Version" Display="false" DataField="INPJVRSN">
                        </telerik:GridBoundColumn>


                    </Columns>

                    <EditFormSettings EditFormType="Template">
                    <EditColumn UniqueName="EditCommandColumn1">
                    </EditColumn>
                    <FormTemplate>
<div class="vp-inline-form">
                        
                            <div class="vp-edit-form-header">UV Job</div>
                            <div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Job:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPJDESC" runat="server" Text='<%# Bind("VCPJDESC1") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                    <asp:RequiredFieldValidator ID="rfvVCPJDESC" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCPJDESC" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div>
                            </div>
                            <div class="vp-inline-form-grid"><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Code:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINPJCODE" runat="server" Enabled="false" Text='<%# Bind("INPJCODE") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Customer:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCVNNAME" runat="server" Height="300px" 
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>

                                             
                                                <asp:CompareValidator ID="cvccboEdtVCVNNAME" runat="server"
                                                        ValueToCompare="None" 
                                                        SetFocusOnError="true"
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCVNNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Length:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPJCOMP" runat="server" Text='<%# Bind("VCPJCOMP") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                    <asp:RequiredFieldValidator ID="rfvVCPJCOMP" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCPJCOMP" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Breadth:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPJBORD" runat="server" Text='<%# Bind("VCPJBORD") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                    <asp:RequiredFieldValidator ID="rfvVCPJBORD" runat="server" SetFocusOnError="true"
                                                        ControlToValidate="txtEdtVCPJBORD" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Type:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPJTYPE" runat="server" Text='<%# Bind("VCPJTYPE") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Packet Size:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPJPSIZ" runat="server" Text='<%# Bind("VCPJPSIZ") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Cutting Size:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPJCSIZ" runat="server" Text='<%# Bind("VCPJCSIZ") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Printing UPs:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINPJPRUP" runat="server" Text='<%# Bind("INPJPRUP") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 


                                    </div><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Decription:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPJDESC1" runat="server" Enabled="false" TextMode="MultiLine" Text='<%# Bind("VCPJDESC") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Printing Size:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCPJSSIZ" runat="server" Text='<%# Bind("VCPJSSIZ") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Colors:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINPJCOLR" runat="server" Text='<%# Bind("INPJCOLR") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Printing Sides:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINPJSIDE" runat="server" Text='<%# Bind("INPJSIDE") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Rate:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNPJRATE" runat="server" Text='<%# Bind("MNPJRATE") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Status:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server" Height="300px" 
                                                    MarkFirstMatch="True" Width="256">
                                                </telerik:RadComboBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Version:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINPJVRSN" runat="server" Enabled="false" Text='<%# Bind("INPJVRSN") %>' CssClass="vp-input vp-readonly">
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
