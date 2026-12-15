<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RevenueReport.ascx.cs" Inherits="UC_RevenueReport" %>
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
        <asp:Panel ID="oPanel" runat="server">

        <div class="vp-card vpCard">
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Revenue Report</h3></div>
            <div class="vp-card-body vpCard__body">
<div class="vp-filter-bar vp-card-filter vp-toolbar-filters">
<div class="vp-report-filters"><div class="vp-filter-row"><span class="vp-filter-label">From:</span><span class="vp-filter-item"><telerik:RadDateTimePicker ID="rdpFrom" runat="server" Skin="Sunset" Width="250px">
                        <TimeView ID="tvFrom" 
                            StartTime="08:00:00"
                            Interval="00:15:00" 
                            EndTime="18:00:00"
                            Columns="4" 
                            runat="server">
                        </TimeView>
                        <DateInput ID="diFrom" runat="server"
                            DateFormat="M/d/yyyy hh:mm tt"
                            DisplayDateFormat="MMMM d, yyyy  hh:mm tt"  >
                        </DateInput>
                    </telerik:RadDateTimePicker></span><span class="vp-filter-label">To:</span><span class="vp-filter-item"><telerik:RadDateTimePicker ID="rdpTo" runat="server" Skin="Sunset" Width="250px">
                        <TimeView ID="tvTo" 
                            StartTime="08:00:00"
                            Interval="00:15:00" 
                            EndTime="18:00:00"
                            Columns="4" 
                            runat="server">
                        </TimeView>
                        <DateInput ID="diTo" runat="server"
                            DateFormat="M/d/yyyy hh:mm tt"
                            DisplayDateFormat="MMMM d, yyyy  hh:mm tt"  >
                        </DateInput>
                    </telerik:RadDateTimePicker></span><span class="vp-col"></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnPrint" runat="server" OnClick="ibtnPrint_Click" ToolTip="Refresh Report"   Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" /></span></div>
<div class="vp-filter-row"><span class="vp-filter-label">Department:</span><span class="vp-filter-item"><telerik:RadComboBox 
                        ID="cboEdtVCDPDESC" 
                        runat="server"
                        Width="250"
                        MarkFirstMatch="True">
                    </telerik:RadComboBox></span><span class="vp-filter-label">Account:</span><span class="vp-filter-item"><telerik:RadComboBox 
                        ID="cboEdtVCACNAME" 
                        runat="server"
                        Width="250"
                        MarkFirstMatch="True">
                    </telerik:RadComboBox></span></div>
</div><div class="vp-filter-row"><div class="vp-filter-wide"><div class="vp-mt-1">
                      <div class="vp-report-wrap"><iframe id="ifReport" height="500px" width="770px" frameborder="0" 
                             src="Report.aspx?Report=<%=MyReportID%>&From=<%=rdpFrom.SelectedDate%>&To=<%=rdpTo.SelectedDate%>&Deptt=<%=cboEdtVCDPDESC.SelectedValue%>&Accnt=<%=cboEdtVCACNAME.SelectedValue%>" >
                      </iframe></div>
                    </div></div></div>
</div>
            </div>
        </div>
        </asp:Panel>
    </div>

</div>
