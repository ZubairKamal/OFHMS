<%@ Control Language="C#" AutoEventWireup="true" CodeFile="QuotationReportSingle.ascx.cs" Inherits="UC_QuotationReportSingle" %>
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
            <div id="vpPageTitleBar" class="vp-card-header vpCard__head"><h3 class="vp-card-title vpCard__title vp-page-title">Quotation</h3></div>
            <div class="vp-card-body vpCard__body">
<div class="vp-filter-bar vp-card-filter vp-toolbar-filters">
<div class="vp-report-filters"><div class="vp-filter-row"><span class="vp-filter-item">Quotation Reference: 
                    <telerik:RadComboBox 
                        ID="cboQuotation" 
                        runat="server"
                        AutoPostBack="true"
                        MarkFirstMatch="True" Width="250" 
                        onselectedindexchanged="cboQuotation_SelectedIndexChanged">
                    </telerik:RadComboBox></span><span class="vp-col"></span><span class="vp-filter-item vp-filter-actions"><asp:LinkButton ID="ibtnPrint" runat="server" OnClick="ibtnPrint_Click" ToolTip="Refresh Report"   Text="Refresh" CssClass="vpToolBtn vpToolBtn--refresh" /></span></div>
</div><div class="vp-filter-row"><div class="vp-filter-wide"><div class="vp-mt-1">
                      <div class="vp-report-wrap"><iframe id="ifReport" height="400px" width="780px" frameborder="0" 
                            src="Report.aspx?Report=<%=MyReportID%>&ID=<%=MyQuotation%>" >
                      </iframe></div>
                    </div></div></div>
</div>
            </div>
        </div>
    </div>

</div>
