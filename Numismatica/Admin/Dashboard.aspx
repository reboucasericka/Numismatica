<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs"
    Inherits="Numismatica.Admin.Dashboard" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">
        <h2>Painel do Administrador</h2>
        <p class="text-muted">Aqui você pode gerir todas as moedas e notas do catálogo.</p>

        <!-- Mensagem -->
        <asp:Label ID="lblMensagem" runat="server" Visible="false" CssClass="alert d-block mt-2" />

        <!-- Botão Adicionar -->
        <div class="mb-3">
            <button type="button" class="btn btn-success" data-bs-toggle="modal" data-bs-target="#modalAdicionar">
                Adicionar Moeda/Nota
            </button>
        </div>

        <!-- Listagem de Moedas -->
        <div class="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
            <asp:Repeater ID="rptMoedas" runat="server" OnItemCommand="rptMoedas_ItemCommand">
                <ItemTemplate>
                    <div class="col">
                        <div class="card h-100 shadow-sm">
                            <img src='<%# Eval("CaminhoImagem") %>' class="card-img-top moeda-img" alt="Moeda" />
                            <div class="card-body">
                                <h5 class="card-title"><%# Eval("Titulo") %></h5>
                                <p class="card-text text-muted"><%# Eval("Descricao") %></p>
                                <p><b>Valor Atual:</b> <%# String.Format("{0:C}", Eval("ValorAtual")) %></p>

                                <div class="d-flex gap-2">
                                    <asp:Button runat="server" Text="Editar"
                                        CommandName="Editar" CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-warning btn-sm" />
                                    <asp:Button runat="server" Text="Apagar"
                                        CommandName="Apagar" CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-danger btn-sm" />
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <!-- Modal Adicionar -->
    <div class="modal fade" id="modalAdicionar" tabindex="-1">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-success text-white">
                    <h5 class="modal-title">Adicionar Moeda/Nota</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <asp:FileUpload ID="fuImagem" runat="server" CssClass="form-control mb-2" />
                    <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control mb-2" placeholder="Título"></asp:TextBox>
                    <asp:TextBox ID="txtDescricao" runat="server" CssClass="form-control mb-2" placeholder="Descrição" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    <asp:TextBox ID="txtValorCunho" runat="server" CssClass="form-control mb-2" placeholder="Valor de Cunho"></asp:TextBox>
                    <asp:TextBox ID="txtValorAtual" runat="server" CssClass="form-control mb-2" placeholder="Valor Atual"></asp:TextBox>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnAdicionar" runat="server" Text="Adicionar" CssClass="btn btn-primary" OnClick="btnAdicionar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Modal Editar -->
    <div class="modal fade" id="modalEditar" tabindex="-1">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h5 class="modal-title">Editar Moeda/Nota</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hfEditarId" runat="server" />
                    <asp:TextBox ID="txtEditarTitulo" runat="server" CssClass="form-control mb-2" placeholder="Título"></asp:TextBox>
                    <asp:TextBox ID="txtEditarDescricao" runat="server" CssClass="form-control mb-2" placeholder="Descrição" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    <asp:TextBox ID="txtEditarValorCunho" runat="server" CssClass="form-control mb-2" placeholder="Valor de Cunho"></asp:TextBox>
                    <asp:TextBox ID="txtEditarValorAtual" runat="server" CssClass="form-control mb-2" placeholder="Valor Atual"></asp:TextBox>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSalvarEdicao" runat="server" Text="Salvar Alterações" CssClass="btn btn-primary" OnClick="btnSalvarEdicao_Click" />
                </div>
            </div>
        </div>
    </div>

</asp:Content>
