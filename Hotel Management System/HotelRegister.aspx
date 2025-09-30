<%@ Page Title="" Language="C#" MasterPageFile="~/Site2.Master" AutoEventWireup="true" CodeBehind="HotelRegister.aspx.cs" Inherits="WebApplication1.HotelRegister" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <center>
    <form id="form1" runat="server" style="text-align:center;color:white;background-color:black;border:1px solid red;width:800px">
&nbsp;Hotel Registration<br />
        <br />
        &nbsp;<asp:Label ID="Label2" runat="server" Text="Name"></asp:Label>
&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <br />
        <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Room Type
        <asp:RadioButton ID="RadioButton1" runat="server" Text="Deluxe" />
&nbsp;<asp:RadioButton ID="RadioButton2" runat="server" Text="Ordinary" />
        <br />
        <br />
        Amenities&nbsp;
        <asp:CheckBox ID="CheckBox1" runat="server" Text="AC" />
&nbsp;<asp:CheckBox ID="CheckBox2" runat="server" Text="Computer" />
        <br />
        <br />
        &nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button1" runat="server" Text="Register" OnClick="Button1_Click" />
        <br />
        <br />
        <asp:Label ID="Label3" runat="server" Text="Output"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button2" runat="server" BackColor="Lime" ForeColor="White" OnClick="Button2_Click" Text="View Details" />
        <br />
        <br />
    </form>
        </center>
</asp:Content>
