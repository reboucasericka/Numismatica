<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MinhaColecao.aspx.cs"
    Inherits="Numismatica.MinhaColecao" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
	<!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">

    <div class="container mt-4">
        <!-- Cabeçalho -->
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2>Minha Coleção</h2>
            <!-- Botão abre modal para adicionar moeda -->
            <button type="button" class="btn btn-success" data-bs-toggle="modal" data-bs-target="#modalInserirMoeda">
                Adicionar Moeda/Nota
            </button>
        </div>

        <!-- Mensagem de feedback -->
        <asp:Label ID="lbl_mensagem" runat="server" Visible="false" CssClass="alert d-block" />

        <!-- Listagem das moedas/notas em cards -->
        <div class="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
            <asp:Repeater ID="rptColecao" runat="server" OnItemCommand="rptColecao_ItemCommand">
                <ItemTemplate>
                    <div class="col">
                        <div class="card moeda-card h-100 shadow-sm">
                            <!--IMAGEBS-->
                            <img src='<%# ResolveUrl(Eval("CaminhoImagem").ToString()) %>' class="card-img-top moeda-img" alt="Moeda/Nota" />

                            <div class="card-body">
                                <h5 class="card-title"><%# Eval("Titulo") %></h5>
                                <p class="card-text"><%# Eval("Descricao") %></p>
                                <ul class="list-group list-group-flush">
                                    <li class="list-group-item"><b>Tipo:</b> <%# Eval("Tipo") %></li>
                                    <li class="list-group-item"><b>Estado:</b> <%# Eval("Estado") %></li>
                                    <li class="list-group-item"><b>Valor de Cunho:</b> <%# String.Format("{0:C}", Eval("ValorCunho")) %></li>
                                    <li class="list-group-item"><b>Valor Atual:</b> <%# String.Format("{0:C}", Eval("ValorAtual")) %></li>
                                    <li class="list-group-item"><i>Adicionado em <%# Eval("DataAdicao", "{0:dd/MM/yyyy}") %></i></li>
                                </ul>
                                <div class="d-grid gap-2 mt-2">
                                    <asp:Button runat="server" Text="Detalhes" CommandName="Detalhes" CommandArgument='<%# Eval("MoedaNotaId") %>' CssClass="btn btn-info" />
                                    <asp:Button runat="server" Text="Remover" CommandName="Remover" CommandArgument='<%# Eval("MoedaNotaId") %>' CssClass="btn btn-danger" />
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Ordenação -->
        <div class="ordenacao mt-4">
            <label class="form-label">Ordenar por:</label>
            <asp:DropDownList ID="ddlOrdenarPor" runat="server" AutoPostBack="true"
                OnSelectedIndexChanged="ddlOrdenarPor_SelectedIndexChanged" CssClass="form-select w-50">
                <asp:ListItem Value="ValorAtual DESC">Mais valiosas</asp:ListItem>
                <asp:ListItem Value="ValorAtual ASC">Menos valiosas</asp:ListItem>
                <asp:ListItem Value="DataAdicao DESC">Mais recentes</asp:ListItem>
                <asp:ListItem Value="DataAdicao ASC">Mais antigas</asp:ListItem>
            </asp:DropDownList>
        </div>

        <!-- Paginação -->
        <div class="paginacao mt-4 d-flex justify-content-center">
            <asp:Button ID="btnAnterior" runat="server" Text="Anterior" OnClick="btnAnterior_Click" CssClass="btn btn-primary me-2" />
            <asp:Label ID="lblPagina" runat="server" Text="Página 1" CssClass="align-self-center" />
            <asp:Button ID="btnProximo" runat="server" Text="Próximo" OnClick="btnProximo_Click" CssClass="btn btn-primary ms-2" />
        </div>
    </div>

    <!-- Modal de Inserção -->
    <div class="modal fade" id="modalInserirMoeda" tabindex="-1" aria-labelledby="modalInserirMoedaLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-success text-white">
                    <h5 class="modal-title">Adicionar Moeda/Nota</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <!-- Inputs do formulário -->
                    <div class="mb-3">
                        <label class="form-label">Imagem:</label>
                        <asp:FileUpload ID="fuImagem" runat="server" CssClass="form-control" accept="image/*" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Título:</label>
                        <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Descrição:</label>
                        <asp:TextBox ID="txtDescricao" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="row">
                        <div class="col-md-6">
                            <label class="form-label">Tipo:</label>
                            <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Moeda" Value="1" />
                                <asp:ListItem Text="Nota" Value="2" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Estado:</label>
                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Novo" Value="1" />
                                <asp:ListItem Text="Usado" Value="2" />
                                <asp:ListItem Text="Estragado" Value="3" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mt-3">
                        <div class="col-md-6">
                            <label class="form-label">Valor de Cunho:</label>
                            <asp:TextBox ID="txtValorCunho" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Valor Atual:</label>
                            <asp:TextBox ID="txtValorAtual" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnAdicionarMoeda" runat="server" Text="Adicionar" CssClass="btn btn-primary" OnClick="btnAdicionarMoeda_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</asp:Content>
