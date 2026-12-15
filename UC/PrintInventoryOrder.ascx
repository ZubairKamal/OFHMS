<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintInventoryOrder.ascx.cs" Inherits="UC_PrintInventoryOrder" %>
<%@ Reference Page="~/Default.aspx"%>

<div class="vp-uc-wrap">
    <div class="vp-card vpCard">
        <div class="vp-card-body vpCard__body">
            <div class="vp-report-wrap"><iframe id="ifReport" height="480px" width="780px" frameborder="0" src="Report.aspx?Report=PrintInventoryOrder&ID=<%=ID%>">
            </iframe></div>
        </div>
        <div class="vp-card-footer vpCard__foot">
            <div class="vp-form-actions">
                <asp:Button ID="btnBack" runat="server" OnClick="btnBack_Click" Text="Back" CssClass="vp-btn vp-btn-sm vp-btn-secondary" />
            </div>
        </div>
    </div>
</div>
