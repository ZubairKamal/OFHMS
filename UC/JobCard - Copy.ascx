<%@ Control Language="C#" AutoEventWireup="true" CodeFile="JobCard.ascx.cs" Inherits="UC_JobCard" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Job Card</h3></div>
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
                <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="INJCCODE, INJCVRSN">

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
                        <telerik:GridBoundColumn UniqueName="Code" HeaderText="Code" Display="false" DataField="INJCCODE"
                            AllowFiltering="false">
                            <HeaderStyle ForeColor="Silver" Width="50px"></HeaderStyle>
                            <ItemStyle ForeColor="Gray" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="McCode" HeaderText="VnCode" Display="false" DataField="INMCCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Date" HeaderText="Date" DataField="DTJCDATE">
                            <HeaderStyle Width="85px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Machine" HeaderText="Machine" DataField="VCMCACRN">
                            <HeaderStyle Width="85px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Job" HeaderText="Job" DataField="VCPCDESC">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Sheets" HeaderText="Sheets (K)" DataField="MNJCSQTY">
                            <HeaderStyle Width="85px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Impressions" HeaderText="Impresns. (K)" DataField="INJCIMPR">
                            <HeaderStyle Width="85px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Start" HeaderText="Start" Display="false" DataField="DTJCSDAT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="End" HeaderText="End" Display="false" DataField="DTJCEDAT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Duration" HeaderText="Hours" DataField="INJCDURN">
                            <HeaderStyle Width="85px"></HeaderStyle>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VnCode" HeaderText="VnCode" Display="false" DataField="INVNCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INJCMKR1" HeaderText="INJCMKR1" Display="false" DataField="INJCMKR1">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="INJCMKR2" HeaderText="INJCMKR2" Display="false" DataField="INJCMKR2">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="VnName" HeaderText="VnName" Display="false" DataField="VCVNNAME">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="InvoiceCode" HeaderText="InvoiceCode" Display="false" DataField="INICCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="InvoiceNo" HeaderText="InvoiceNo" Display="false" DataField="VCICNMBR">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="ProductCode" HeaderText="ProductCode" Display="false" DataField="INPCCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PacketSize" HeaderText="PacketSize" Display="false" DataField="VCJCPSIZ">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PacketQuantity" HeaderText="PacketQuantity" Display="false" DataField="MNJCPQTY">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="SheetSize" HeaderText="SheetSize" Display="false" DataField="VCJCSSIZ">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="BillingQuantity" HeaderText="BillingQuantity" Display="false" DataField="MNJCSBQT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Color" HeaderText="Color" Display="false" DataField="INJCCOLR">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Side" HeaderText="Side" Display="false" DataField="INJCSIDE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Rate" HeaderText="Rate" Display="false" DataField="MNJCRATE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CuttingSize" HeaderText="CuttingSize" Display="false" DataField="VCJCPSIZ">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CuttingCharges" HeaderText="CuttingCharges" Display="false" DataField="MNJCCAMT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PlateMakingCharges" HeaderText="PlateMakingCharges" Display="false" DataField="MNJCPAMT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="DieCuttingCharges" HeaderText="DieCuttingCharges" Display="false" DataField="MNJCDAMT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="PastingCharges" HeaderText="PastingCharges" Display="false" DataField="MNJCSAMT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="UVCharges" HeaderText="UVCharges" Display="false" DataField="MNJCUAMT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="LaminationCharges" HeaderText="LaminationCharges" Display="false" DataField="MNJCLAMT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="TransportationCharges" HeaderText="TransportationCharges" Display="false" DataField="MNJCTAMT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="TotalAmount" HeaderText="TotalAmount" Display="false" DataField="MNJCAMNT">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="AMCODE" HeaderText="Remarks" Display="false" DataField="INAMCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Remarks" HeaderText="Remarks" Display="false" DataField="VCJCREMK">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" Display="false" DataField="INYSCODE">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Version" HeaderText="Version" Display="false" DataField="INJCVRSN">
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
                        
                            <div class="vp-edit-form-header">Job Card</div>
                            <div class="vp-inline-form-grid"><div class="vp-form-table">
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Code:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINJCCODE" runat="server" Enabled="false" Text='<%# Bind("INJCCODE") %>' CssClass="vp-input vp-readonly"></asp:TextBox>
                                             
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Job:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCPCDESC" runat="server" Height="300px" 
                                                    MarkFirstMatch="True" Width="140">
                                                </telerik:RadComboBox>

                                             
                                                <asp:CompareValidator ID="cvcboEdtVCPCDESC" runat="server"
                                                        ValueToCompare="None" 
                                                        SetFocusOnError="true"
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCPCDESC"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Machine:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCMCNAME" runat="server" Height="300px" 
                                                    MarkFirstMatch="True" Width="140">
                                                </telerik:RadComboBox>
                                             
                                                <asp:CompareValidator ID="cvcboEdtVCMCNAME" runat="server"
                                                        ValueToCompare="None" 
                                                        SetFocusOnError="true"
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCMCNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Customer:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCVNNAME" runat="server" Height="300px" 
                                                    MarkFirstMatch="True" Width="140">
                                                </telerik:RadComboBox>

                                             
                                                <asp:CompareValidator ID="cvcboEdtVCVNNAME" runat="server"
                                                        ValueToCompare="None" 
                                                        SetFocusOnError="true"
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCVNNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Company:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCJCCOMP" runat="server" Text='<%# Bind("VCJCCOMP") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Invoice:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtVCICNMBR" runat="server" Height="300px" 
                                                    MarkFirstMatch="True" Width="140">
                                                </telerik:RadComboBox>
                                             
                                                <asp:CompareValidator ID="cvcboEdtVCICNMBR" runat="server"
                                                        ValueToCompare="None" 
                                                        SetFocusOnError="true"
                                                        Operator="NotEqual" 
                                                        ControlToValidate="cboEdtVCMCNAME"
                                                        ForeColor="Red"
                                                        ErrorMessage="*" />
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Packet Size:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCJCPSIZ" runat="server" Text='<%# Bind("VCJCPSIZ") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtVCJCPSIZ" runat="server" 
                                                    ControlToValidate="txtEdtVCJCPSIZ" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Packet Quantity:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCPQTY" runat="server" Text='<%# Bind("MNJCPQTY") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtMNJCPQTY" runat="server" 
                                                    ControlToValidate="txtEdtMNJCPQTY" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Sheet Size:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCJCSSIZ" runat="server" Text='<%# Bind("VCJCSSIZ") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtVCJCSSIZ" runat="server" 
                                                    ControlToValidate="txtEdtVCJCSSIZ" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Sheet Quantity:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCSQTY" runat="server" Text='<%# Bind("MNJCSQTY") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtMNJCSQTY" runat="server" 
                                                    ControlToValidate="txtEdtMNJCSQTY" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Billing Quantity:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCSBQT" runat="server" Text='<%# Bind("MNJCSBQT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtMNJCSBQT" runat="server" 
                                                    ControlToValidate="txtEdtMNJCSBQT" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div></div><div class="vp-form-table">


                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Color:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINJCCOLR" runat="server" Text='<%# Bind("INJCCOLR") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtINJCCOLR" runat="server" 
                                                    ControlToValidate="txtEdtINJCCOLR" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Side:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINJCSIDE" runat="server" Text='<%# Bind("INJCSIDE") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtINJCSIDE" runat="server" 
                                                    ControlToValidate="txtEdtINJCSIDE" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Impression:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINJCIMPR" runat="server" Text='<%# Bind("INJCIMPR") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtINJCIMPR" runat="server" 
                                                    ControlToValidate="txtEdtINJCIMPR" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Rate:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCRATE" runat="server" Text='<%# Bind("MNJCRATE") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                                <asp:RequiredFieldValidator ID="rfvtxtEdtMNJCRATE" runat="server" 
                                                    ControlToValidate="txtEdtMNJCRATE" 
                                                    SetFocusOnError="true"
                                                    ErrorMessage="*" 
                                                    ForeColor="Red"/>
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Entered Date: 
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadDatePicker ID="rdpEdtDTJCDATE" runat="server" Width="165" DateInput-ReadOnly="true" Skin="Sunset">
                                                    <Calendar ID="cEdtDTJCDATE" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                        ViewSelectorText="x" Skin="Sunset">
                                                    </Calendar>
                                                    <DateInput ID="diEdtDTJCDATE" runat="server" DisplayDateFormat="M/d/yyyy" DateFormat="M/d/yyyy">
                                                    </DateInput>
                                                    <DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                                                </telerik:RadDatePicker>
                                            </span></div>


                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Start Time: 
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtDTJCSDAT" runat="server" Text='<%# Bind("DTJCSDAT") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div>


                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                End Time: 
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtDTJCEDAT" runat="server" Text='<%# Bind("DTJCEDAT") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Make Ready 1: 
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINJCMKR1" runat="server" Text='<%# Bind("INJCMKR1") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div>


                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Make Ready 2: 
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINJCMKR2" runat="server" Text='<%# Bind("INJCMKR2") %>' CssClass="vp-input"></asp:TextBox>
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Cutting Size:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCJCCSIZ" runat="server" Text='<%# Bind("VCJCCSIZ") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Cutting Charges:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCCAMT" runat="server" Text='<%# Bind("MNJCCAMT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                    </div><div class="vp-form-table">

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Plate Charges:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCPAMT" runat="server" Text='<%# Bind("MNJCPAMT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Die Cutting Charges:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCDAMT" runat="server" Text='<%# Bind("MNJCDAMT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Pasting Charges:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCSAMT" runat="server" Text='<%# Bind("MNJCSAMT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                UV Charges:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCUAMT" runat="server" Text='<%# Bind("MNJCUAMT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Lamination Charges:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCLAMT" runat="server" Text='<%# Bind("MNJCLAMT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Transportation:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtMNJCTAMT" runat="server" Text='<%# Bind("MNJCTAMT") %>' CssClass="vp-input"></asp:TextBox>
                                             
                                            </span></div> 

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Remarks:
                                            </span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtVCJCREMK" runat="server" Rows="3"
                                                    Text='<%# Bind("VCJCREMK") %>' TextMode="MultiLine" CssClass="vp-input">
                                                </asp:TextBox>
                                            </span></div>

                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Status:
                                            </span><span class="vp-form-control-f">
                                                <telerik:RadComboBox ID="cboEdtINYSCODE" runat="server" Height="300px" 
                                                    MarkFirstMatch="True" Width="140">
                                                </telerik:RadComboBox>
                                            </span></div>
                                        <div class="vp-form-row-f"><span class="vp-form-label-f">
                                                Version:</span><span class="vp-form-control-f">
                                                <asp:TextBox ID="txtEdtINJCVRSN" runat="server" Enabled="false" Text='<%# Bind("INJCVRSN") %>' CssClass="vp-input vp-readonly">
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
