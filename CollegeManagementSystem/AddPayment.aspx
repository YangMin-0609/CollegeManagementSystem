<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddPayment.aspx.cs" Inherits="YourNamespace.AddPayment" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Payment</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 30px; }
        .field-group { margin-bottom: 15px; }
        .field-group label { display: inline-block; width: 140px; font-weight: bold; }
        .field-group input, .field-group select { width: 250px; padding: 5px; }
        .btn-stripe { padding: 8px 20px; background-color: #635bff; color: white; border: none; cursor: pointer; border-radius: 4px; }
        .btn-stripe:hover { background-color: #4a41d9; }
        .btn-cancel { padding: 8px 20px; background-color: #6c757d; color: white; border: none; cursor: pointer; border-radius: 4px; margin-left: 10px; }
        .message { margin-top: 20px; padding: 10px; border-radius: 4px; font-weight: bold; }
        .success { background-color: #d4edda; color: #155724; border: 1px solid #c3e6cb; }
        .error { background-color: #f8d7da; color: #721c24; border: 1px solid #f5c6cb; }
        .buttons-group { margin-top: 20px; }
        .stripe-note { font-size: 14px; color: #555; margin-top: 10px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>💳 Add New Payment</h2>

        <div class="field-group">
            <asp:Label ID="lblStudent" runat="server" Text="Student:" AssociatedControlID="ddlStudent" />
            <asp:DropDownList ID="ddlStudent" runat="server" DataTextField="FullName" DataValueField="StudentID" AppendDataBoundItems="True">
                <asp:ListItem Text="-- Select Student --" Value="" />
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvStudent" runat="server" ControlToValidate="ddlStudent" ErrorMessage="Please select a student" Display="Dynamic" ForeColor="Red" InitialValue="" />
        </div>

        <div class="field-group">
            <asp:Label ID="lblAmount" runat="server" Text="Amount (RM):" AssociatedControlID="txtAmount" />
            <asp:TextBox ID="txtAmount" runat="server" />
            <asp:RequiredFieldValidator ID="rfvAmount" runat="server" ControlToValidate="txtAmount" ErrorMessage="Amount is required" Display="Dynamic" ForeColor="Red" />
            <asp:RangeValidator ID="rvAmount" runat="server" ControlToValidate="txtAmount" ErrorMessage="Enter a valid positive amount" MinimumValue="1" MaximumValue="999999999" Type="Integer" Display="Dynamic" ForeColor="Red" />
        </div>

        <div class="field-group">
            <asp:Label ID="lblDate" runat="server" Text="Payment Date:" AssociatedControlID="txtDate" />
            <asp:TextBox ID="txtDate" runat="server" TextMode="Date" />
            <asp:RequiredFieldValidator ID="rfvDate" runat="server" ControlToValidate="txtDate" ErrorMessage="Payment date is required" Display="Dynamic" ForeColor="Red" />
        </div>

        <div class="field-group">
            <asp:Label ID="lblMethod" runat="server" Text="Payment Method:" AssociatedControlID="txtMethod" />
            <asp:TextBox ID="txtMethod" runat="server" MaxLength="200" placeholder="e.g. Credit Card, Bank Transfer" />
            <asp:RequiredFieldValidator ID="rfvMethod" runat="server" ControlToValidate="txtMethod" ErrorMessage="Payment method is required" Display="Dynamic" ForeColor="Red" />
        </div>

        <div class="field-group">
            <asp:Label ID="lblStatus" runat="server" Text="Payment Status:" AssociatedControlID="chkStatus" />
            <asp:CheckBox ID="chkStatus" runat="server" Text="Paid" />
            <span style="font-size:12px; color:#888; margin-left:10px;">(Uncheck if pending)</span>
        </div>

        <div class="buttons-group">
            <asp:Button ID="btnSubmitAndPay" runat="server" Text="💳 Save & Pay with Stripe" CssClass="btn-stripe" OnClick="btnSubmitAndPay_Click" />
            <asp:Button ID="btnStripeOnly" runat="server" Text="🔗 Pay with Stripe (Direct)" CssClass="btn-stripe" OnClientClick="window.open('https://buy.stripe.com/14A00c0b93Iab7m1SUgjC0g','_blank'); return false;" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn-cancel" OnClick="btnCancel_Click" CausesValidation="False" />
        </div>

        <div class="stripe-note">
            ⚡ <strong>Note:</strong> "Save & Pay" stores the record and opens Stripe. "Pay with Stripe (Direct)" just opens the payment page without saving.
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="message" />
    </form>
</body>
</html>