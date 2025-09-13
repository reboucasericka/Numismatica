<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ativacao.aspx.cs" Inherits="Numismatica.Ativacao" MasterPageFile="~/Site.Master" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Ativação de Conta</h2>
    <asp:Panel ID="pnlMensagem" runat="server" Visible="false">
        <p>
            <asp:Label ID="lblMensagem" runat="server" Text="Utilizador ativado com sucesso! Agora pode fazer login." />
        </p>
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Login.aspx" CssClass="btn btn-primary">
            Ir para Login
        </asp:HyperLink>
    </asp:Panel>
</asp:Content>


