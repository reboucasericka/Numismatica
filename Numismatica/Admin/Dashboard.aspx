<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Numismatica.Admin.Dashboard" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>Painel do Administrador</h2>
        <hr />

        <div class="row">
            <div class="col-md-3">
                <div class="card text-center shadow-sm">
                    <div class="card-body">
                        <h5>Total de Utilizadores</h5>
                        <asp:Label ID="lblTotalUtilizadores" runat="server" CssClass="fw-bold fs-4 text-primary" />
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-center shadow-sm">
                    <div class="card-body">
                        <h5>Com Coleção</h5>
                        <asp:Label ID="lblTotalComColecao" runat="server" CssClass="fw-bold fs-4 text-success" />
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-center shadow-sm">
                    <div class="card-body">
                        <h5>Média de Moedas/Utilizador</h5>
                        <asp:Label ID="lblMediaMoedas" runat="server" CssClass="fw-bold fs-4 text-info" />
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-center shadow-sm">
                    <div class="card-body">
                        <h5>Top Utilizador</h5>
                        <asp:Label ID="lblTopUtilizador" runat="server" CssClass="fw-bold fs-6 text-danger" />
                    </div>
                </div>
            </div>
        </div>

        <h4 class="mt-5">Top 10 Moedas Mais Valiosas</h4>
        <asp:GridView ID="gvTopMoedas" runat="server" CssClass="table table-striped table-bordered mt-3" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="Titulo" HeaderText="Moeda/Nota" />
                <asp:BoundField DataField="ValorAtual" HeaderText="Valor Atual" DataFormatString="{0:C}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
