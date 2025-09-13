<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registo.aspx.cs" Inherits="Numismatica.Registo" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="form-card">
    <h2>Registo de Utilizador</h2>

    

      <br />
	  <br />

    <div class="form-group">
      <label>Utilizador:</label>
      <asp:TextBox ID="tb_utilizador" runat="server" CssClass="form-input" />
    </div>

    <div class="form-group">
      <label>Palavra-passe:</label>
      <asp:TextBox ID="tb_pw" runat="server" TextMode="Password" CssClass="form-input" />
    </div>

    <div class="form-group">
      <label>Email:</label>
      <asp:TextBox ID="tb_email" runat="server" CssClass="form-input" />
    </div>

    <div class="form-group">
      <label>Perfil:</label>
     <asp:DropDownList ID="ddl_perfil" runat="server" CssClass="form-input" DataTextField="Nome" DataValueField="Id" DataSourceID="SqlDataSource1"></asp:DropDownList>
    	<asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:NumismaticaConnectionString %>" ProviderName="<%$ ConnectionStrings:NumismaticaConnectionString.ProviderName %>" SelectCommand="SELECT * FROM [Perfis]"></asp:SqlDataSource>
    </div>

    <asp:Button ID="btn_inserir" runat="server" Text="Registar" CssClass="btn-primary" OnClick="btn_inserir_Click" />


        <asp:Label ID="lbl_mensagem" runat="server" Visible="False" CssClass="alert" />

  </div>
</asp:Content>
