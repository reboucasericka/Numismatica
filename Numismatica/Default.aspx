<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Numismatica.Default" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">

    <div class="container mt-4">
        <h2 class="text-center mb-4">Moedas e Notas Disponíveis</h2>

        <!-- Mensagem de alerta -->
        <asp:Label ID="lbl_mensagem" runat="server" Visible="false" CssClass="alert alert-danger" />

       <!-- Grid de Moedas -->
        <div class="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
            <asp:Repeater ID="rptMoedasDisponiveis" runat="server" OnItemCommand="rptMoedasDisponiveis_ItemCommand">
                <ItemTemplate>
                    <div class="col">
                        <div class="card moeda-card h-100 shadow-sm">

                            <!--Imagem-->
                           <img src='<%# ResolveUrl(Eval("CaminhoImagem").ToString()) %>' class="card-img-top moeda-img" alt="Moeda" />

                            <div class="card-body text-center">
                                <h5 class="card-title"><%# Eval("Titulo") %></h5>
                                <p class="card-text text-muted"><%# Eval("Descricao") %></p>

                                <!-- Preço -->
                                <h5 class="text-success fw-bold">
                                    <%# String.Format("{0:C}", Eval("ValorAtual")) %>
                                </h5>

                                <!-- Botões -->
                                <div class="d-flex justify-content-center gap-2 mt-3">
                                    <asp:Button runat="server" Text="Detalhes"
                                        CommandName="Detalhes"
                                        CommandArgument='<%# Eval("MoedaNotaId") %>'
                                        CssClass="btn btn-dark btn-sm" />

                                    <asp:Button runat="server" Text="Comprar"
                                        CommandName="Comprar"
                                        CommandArgument='<%# Eval("MoedaNotaId") %>'
                                        CssClass="btn btn-primary btn-sm" />
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
      <!-- Bootstrap JS Bundle with Popper -->
  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</asp:Content>