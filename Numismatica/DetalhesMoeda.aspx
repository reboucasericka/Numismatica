<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DetalhesMoeda.aspx.cs"
    Inherits="Numismatica.DetalhesMoeda" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">

    <div class="container mt-4">
        <div class="card">
            <div class="row g-0">
                <div class="col-md-4">
                    <asp:Image ID="imgMoeda" runat="server" CssClass="img-fluid rounded-start" />
                </div>
                <div class="col-md-8">
                    <div class="card-body">
                        <h2 class="card-title">
                            <asp:Label ID="lblTitulo" runat="server" /></h2>
                        <p class="card-text">
                            <asp:Label ID="lblDescricao" runat="server" /></p>
                        <ul class="list-group list-group-flush">
                            <li class="list-group-item"><b>Tipo:</b>
                                <asp:Label ID="lblTipo" runat="server" /></li>
                            <li class="list-group-item"><b>Estado:</b>
                                <asp:Label ID="lblEstado" runat="server" /></li>
                            <li class="list-group-item"><b>Valor de Cunho:</b>
                                <asp:Label ID="lblValorCunho" runat="server" /></li>
                            <li class="list-group-item"><b>Valor Atual:</b>
                                <asp:Label ID="lblValorAtual" runat="server" /></li>                           
                        </ul>
                        <div class="mt-3">
                            <h3 class="text-success">
                                <asp:Label ID="lblPreco" runat="server" /></h3>
                            <asp:Button ID="btnComprar" runat="server" Text="Comprar" CssClass="btn btn-primary mt-2" OnClick="btnComprar_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Bootstrap JS Bundle with Popper -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</asp:Content>
