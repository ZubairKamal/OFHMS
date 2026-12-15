<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RoutineReports.ascx.cs" Inherits="UC_RoutineReports" %>
<%@ Reference Page="~/Default.aspx"%>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Routine Reports</h3></div>
            <div class="vp-card-body vpCard__body">
<div class="vp-filter-bar vp-card-filter vp-toolbar-filters">
<div class="vp-report-filters"><div class="vp-filter-row"><span class="vp-filter-item">Report Type: 
                    <telerik:RadComboBox 
                        ID="cboReportType" 
                        runat="server"
                        AutoPostBack="true"
                        MarkFirstMatch="True" Width="250" 
                        onselectedindexchanged="cboReportType_SelectedIndexChanged">

                        <Items>
                            <telerik:RadComboBoxItem Text="Cost Center" Value="CostCenter" />
                            <telerik:RadComboBoxItem Text="Cash Payment by Head" Value="CashPaymentByHead" />
                            <telerik:RadComboBoxItem Text="Cash Receipt by Head" Value="CashReceiptByHead" />
                            <telerik:RadComboBoxItem Text="Bank Payment by Head" Value="BankPaymentByHead" />
                            <telerik:RadComboBoxItem Text="Bank Receipt by Head" Value="BankReceiptByHead" />
                            <telerik:RadComboBoxItem Text="Liability by Department" Value="LiabilityByDepartment" />
                            <telerik:RadComboBoxItem Text="Liability by Vendor" Value="LiabilityByVendor" />
                            <telerik:RadComboBoxItem Text="Liability Paid" Value="LiabilityPaid" />
                            <telerik:RadComboBoxItem Text="Temporary by Head" Value="TemporaryByHead" />
                            <telerik:RadComboBoxItem Text="Temporary Cleared" Value="TemporaryCleared" />

                        </Items>
                    </telerik:RadComboBox></span><span class="vp-filter-label">From:</span><span class="vp-filter-item"><telerik:RadDatePicker ID="rdpFrom" runat="server" DateInput-ReadOnly="true" Skin="Sunset">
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
                    </telerik:RadDatePicker></span><span class="vp-col"></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnPrint" runat="server" OnClick="ibtnPrint_Click" ToolTip="Refresh Report"   Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" /></span></div>
</div><div class="vp-filter-row"><div class="vp-filter-wide"><div class="vp-mt-1">
                      <div class="vp-report-wrap"><iframe id="ifReport" height="400px" width="780px" frameborder="0" 
                            src="Report.aspx?Report=<%=MyReportID%>&From=<%=rdpFrom.SelectedDate%>&To=<%=rdpTo.SelectedDate%>" >
                      </iframe></div>
                    </div></div></div>
</div>
            </div>
        </div>
    </div>

</div>
