using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Numismatica
{
	public partial class MinhaColecao : System.Web.UI.Page
	{
		// Variáveis para paginação e ordenação
		private int paginaAtual
		{
			get { return (int)(ViewState["paginaAtual"] ?? 1); }
			set { ViewState["paginaAtual"] = value; }
		}
		private int itensPorPagina = 6;
		private string ordenacao
		{
			get { return (string)(ViewState["ordenacao"] ?? "DataAdicao DESC"); }
			set { ViewState["ordenacao"] = value; }
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				if (Session["utilizador"] == null)
				{
					Response.Redirect("Login.aspx");
				}
				else
				{
					CarregarColecao();
				}
			}
		}

		// =======================
		// Carrega a coleção do utilizador
		// =======================
		private void CarregarColecao()
		{
			SqlConnection myCon = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString);
			SqlCommand myCommand = new SqlCommand();
			myCommand.Connection = myCon;

			string sql = @"
                SELECT
    m.Id AS MoedaNotaId,
    m.Titulo,
    m.Descricao,
    t.Nome AS Tipo,
    e.Nome AS Estado,
    m.ValorCunho,
    m.ValorAtual,
    ci.DataAdicao,
    i.CaminhoImagem
FROM ColecaoItens ci
INNER JOIN Colecoes c ON ci.ColecaoId = c.Id
INNER JOIN Utilizadores u ON c.UtilizadorId = u.Id
INNER JOIN MoedasNotas m ON ci.MoedaNotaId = m.Id
LEFT JOIN Tipos t ON m.TipoId = t.TipoId
LEFT JOIN Estados e ON m.EstadoId = e.EstadoId
LEFT JOIN ImagensMoedasNotas i ON m.Id = i.MoedaNotaId
WHERE u.Nome = @utilizador
ORDER BY m.Titulo
OFFSET @offset ROWS FETCH NEXT @itensPorPagina ROWS ONLY";


			myCommand.CommandText = sql;
			myCommand.Parameters.AddWithValue("@utilizador", Session["utilizador"].ToString());
			myCommand.Parameters.AddWithValue("@offset", (paginaAtual - 1) * itensPorPagina);
			myCommand.Parameters.AddWithValue("@itensPorPagina", itensPorPagina);

			SqlDataAdapter da = new SqlDataAdapter(myCommand);
			DataTable dt = new DataTable();

			try
			{
				myCon.Open();
				da.Fill(dt);
				rptColecao.DataSource = dt;
				rptColecao.DataBind();
				lblPagina.Text = $"Página {paginaAtual}";

				if (dt.Rows.Count == 0)
				{
					lbl_mensagem.Text = "A sua coleção está vazia.";
					lbl_mensagem.Visible = true;
				}
				else
				{
					lbl_mensagem.Visible = false;
				}
			}
			catch (Exception ex)
			{
				lbl_mensagem.Text = "Erro: " + ex.Message;
				lbl_mensagem.Visible = true;
			}
			finally
			{
				myCon.Close();
			}
		}

		protected void ddlOrdenarPor_SelectedIndexChanged(object sender, EventArgs e)
		{
			ordenacao = ddlOrdenarPor.SelectedValue;
			paginaAtual = 1;
			CarregarColecao();
		}

		protected void btnAnterior_Click(object sender, EventArgs e)
		{
			if (paginaAtual > 1)
			{
				paginaAtual--;
				CarregarColecao();
			}
		}

		protected void btnProximo_Click(object sender, EventArgs e)
		{
			paginaAtual++;
			CarregarColecao();
		}

		// =======================
		// Comandos do Repeater (Remover / Detalhes)
		// =======================
		protected void rptColecao_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			if (e.CommandName == "Remover")
			{
				int moedaId = Convert.ToInt32(e.CommandArgument);

				SqlConnection myCon = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString);
				SqlCommand myCommand = new SqlCommand();
				myCommand.Connection = myCon;

				string sql = @"
                    DELETE ci
                    FROM ColecaoItens ci
                    INNER JOIN Colecoes c ON ci.ColecaoId = c.Id
                    INNER JOIN Utilizadores u ON c.UtilizadorId = u.Id
                    WHERE ci.MoedaNotaId=@moedaId AND u.Nome=@utilizador";

				myCommand.CommandText = sql;
				myCommand.Parameters.AddWithValue("@moedaId", moedaId);
				myCommand.Parameters.AddWithValue("@utilizador", Session["utilizador"].ToString());

				try
				{
					myCon.Open();
					myCommand.ExecuteNonQuery();
				}
				finally
				{
					myCon.Close();
				}

				CarregarColecao();
			}
			else if (e.CommandName == "Detalhes")
			{
				int moedaNotaId = Convert.ToInt32(e.CommandArgument);
				Response.Redirect($"DetalhesMoeda.aspx?id={moedaNotaId}");
			}
		}

		// =======================
		// Adicionar moeda/nota
		// =======================
		protected void btnAdicionarMoeda_Click(object sender, EventArgs e)
		{
			if (fuImagem.HasFile && !string.IsNullOrEmpty(txtTitulo.Text))
			{
				try
				{
					// === 1. Salvar a imagem no servidor ===
					string pasta = Server.MapPath("~/Img/");
					if (!System.IO.Directory.Exists(pasta))
						System.IO.Directory.CreateDirectory(pasta);

					string nomeArquivo = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(fuImagem.FileName);
					fuImagem.SaveAs(System.IO.Path.Combine(pasta, nomeArquivo));

					// === 2. Preparar conexão ===
					SqlConnection myCon = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString);
					SqlCommand myCommand = new SqlCommand();
					myCommand.Connection = myCon;

					// === 3. Validar valores numéricos ===
					decimal valorCunho = 0, valorAtual = 0;
					decimal.TryParse(txtValorCunho.Text, out valorCunho);
					decimal.TryParse(txtValorAtual.Text, out valorAtual);

					// === 4. Inserir moeda/nota ===
					string sqlInserirMoedaNota = @"
                INSERT INTO MoedasNotas (Titulo, Descricao, TipoId, EstadoId, ValorCunho, ValorAtual)
                VALUES (@titulo, @descricao, @tipoId, @estadoId, @valorCunho, @valorAtual);
                SELECT SCOPE_IDENTITY();";

					myCommand.CommandText = sqlInserirMoedaNota;
					myCommand.Parameters.AddWithValue("@titulo", txtTitulo.Text);
					myCommand.Parameters.AddWithValue("@descricao", txtDescricao.Text);
					myCommand.Parameters.AddWithValue("@tipoId", ddlTipo.SelectedValue);
					myCommand.Parameters.AddWithValue("@estadoId", ddlEstado.SelectedValue);
					myCommand.Parameters.AddWithValue("@valorCunho", valorCunho);
					myCommand.Parameters.AddWithValue("@valorAtual", valorAtual);

					myCon.Open();
					int moedaNotaId = Convert.ToInt32(myCommand.ExecuteScalar());
					myCon.Close();

					// === 5. Inserir imagem ===
					string sqlInserirImagem = @"
                INSERT INTO ImagensMoedasNotas (MoedaNotaId, CaminhoImagem)
                VALUES (@moedaNotaId, @caminhoImagem);";

					myCommand.CommandText = sqlInserirImagem;
					myCommand.Parameters.Clear();
					myCommand.Parameters.AddWithValue("@moedaNotaId", moedaNotaId);
					myCommand.Parameters.AddWithValue("@caminhoImagem", "~/Img/" + nomeArquivo);

					myCon.Open();
					myCommand.ExecuteNonQuery();
					myCon.Close();

					// === 6. Garantir que a coleção existe para o utilizador ===
					string sqlObterColecaoId = @"
                SELECT Id FROM Colecoes
                WHERE UtilizadorId = (SELECT Id FROM Utilizadores WHERE Nome=@utilizador);";

					myCommand.CommandText = sqlObterColecaoId;
					myCommand.Parameters.Clear();
					myCommand.Parameters.AddWithValue("@utilizador", Session["utilizador"].ToString());

					myCon.Open();
					object result = myCommand.ExecuteScalar();
					myCon.Close();

					int colecaoId;
					if (result == null) // criar se não existir
					{
						string sqlCriarColecao = @"
                    INSERT INTO Colecoes (UtilizadorId, Nome, DataCriacao)
                    VALUES ((SELECT Id FROM Utilizadores WHERE Nome=@utilizador), 'Minha Coleção', GETDATE());
                    SELECT SCOPE_IDENTITY();";

						myCommand.CommandText = sqlCriarColecao;
						myCommand.Parameters.Clear();
						myCommand.Parameters.AddWithValue("@utilizador", Session["utilizador"].ToString());

						myCon.Open();
						colecaoId = Convert.ToInt32(myCommand.ExecuteScalar());
						myCon.Close();
					}
					else
					{
						colecaoId = Convert.ToInt32(result);
					}

					// === 7. Inserir item na coleção ===
					string sqlInserirColecaoItem = @"
                INSERT INTO ColecaoItens (ColecaoId, MoedaNotaId, DataAdicao)
                VALUES (@colecaoId, @moedaNotaId, GETDATE());";

					myCommand.CommandText = sqlInserirColecaoItem;
					myCommand.Parameters.Clear();
					myCommand.Parameters.AddWithValue("@colecaoId", colecaoId);
					myCommand.Parameters.AddWithValue("@moedaNotaId", moedaNotaId);

					myCon.Open();
					myCommand.ExecuteNonQuery();
					myCon.Close();

					lbl_mensagem.Text = "✅ Moeda/Nota adicionada à coleção com sucesso!";
					lbl_mensagem.CssClass = "alert alert-success d-block";
					lbl_mensagem.Visible = true;
					CarregarColecao();
				}
				catch (Exception ex)
				{
					lbl_mensagem.Text = "❌ Erro ao adicionar moeda/nota: " + ex.Message;
					lbl_mensagem.CssClass = "alert alert-danger d-block";
					lbl_mensagem.Visible = true;
				}
			}
			else
			{
				lbl_mensagem.Text = "⚠️ Preencha todos os campos obrigatórios e selecione uma imagem.";
				lbl_mensagem.CssClass = "alert alert-warning d-block";
				lbl_mensagem.Visible = true;
			}
		}
	}
}