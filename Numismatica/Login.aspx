<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Numismatica.Login" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
	<div class="center-page">
		<div class="form-card">
			<h2>Login</h2>

			

			<div class="form-group">
				Utilizador:
				<asp:TextBox ID="tb_utilizador" runat="server" CssClass="form-input" />
			</div>

			<div class="form-group">
				Palavra-passe:
				<asp:TextBox ID="tb_pw" runat="server" TextMode="Password" CssClass="form-input" />
			</div>

			<asp:Button ID="btn_Entrar" runat="server" Text="Entrar" CssClass="btn-primary" OnClick="btn_Entrar_Click" />

			<asp:Label ID="lbl_mensagem" runat="server" Visible="False"  Font-Bold="True" Font-Italic="True" >Utilizador ou palavra-passe errados!!!</asp:Label>
		</div>
	</div>
</asp:Content>
