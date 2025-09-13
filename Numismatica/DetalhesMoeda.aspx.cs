using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Numismatica
{
	public partial class DetalhesMoeda : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				if (Request.QueryString["id"] != null)
				{
					int moedaNotaId = Convert.ToInt32(Request.QueryString["id"]);
					CarregarDetalhesMoeda(moedaNotaId);
				}
				else
				{
					Response.Redirect("MinhaColecao.aspx");
				}
			}
		}

		private void CarregarDetalhesMoeda(int moedaNotaId)
		{
			SqlConnection myCon = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString);
			SqlCommand myCommand = new SqlCommand();
			myCommand.Connection = myCon;

			string sql = @"
    SELECT
        m.Id,
        m.Titulo,
        m.Descricao,
        t.Nome AS Tipo,
        e.Nome AS Estado,
        m.ValorCunho,
        m.ValorAtual,
        i.CaminhoImagem
    FROM MoedasNotas m
    LEFT JOIN Tipos t ON m.TipoId = t.TipoId
    LEFT JOIN Estados e ON m.EstadoId = e.EstadoId
    LEFT JOIN ImagensMoedasNotas i ON m.Id = i.MoedaNotaId
    WHERE m.Id = @moedaNotaId";


			myCommand.CommandType = CommandType.Text;
			myCommand.CommandText = sql;
			myCommand.Parameters.AddWithValue("@moedaNotaId", moedaNotaId);

			SqlDataAdapter da = new SqlDataAdapter(myCommand);
			DataTable dt = new DataTable();

			try
			{
				myCon.Open();
				da.Fill(dt);

				if (dt.Rows.Count > 0)
				{
					DataRow row = dt.Rows[0];
					lblTitulo.Text = row["Titulo"].ToString();
					lblDescricao.Text = row["Descricao"].ToString();
					lblTipo.Text = row["Tipo"].ToString();
					lblEstado.Text = row["Estado"].ToString();
					lblValorCunho.Text = string.Format("{0:C}", row["ValorCunho"]);
					lblValorAtual.Text = string.Format("{0:C}", row["ValorAtual"]);
					imgMoeda.ImageUrl = row["CaminhoImagem"].ToString();

					// Preço grande em destaque
					lblPreco.Text = string.Format("{0:C}", row["ValorAtual"]);
				}


			
			}
			catch (Exception ex)
			{
				Response.Write("Erro ao carregar detalhes: " + ex.Message);
			}
			finally
			{
				myCon.Close();
			}
		}

		protected void btnComprar_Click(object sender, EventArgs e)
		{
			if (Session["utilizador"] == null)
			{
				Response.Redirect("Login.aspx");
			}
			else
			{
				int moedaNotaId = Convert.ToInt32(Request.QueryString["id"]);
				string utilizadorNome = Session["utilizador"].ToString();

				string cs = ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString;
				using (SqlConnection myCon = new SqlConnection(cs))
				{
					myCon.Open();

					// 1. Pegar o Id do utilizador
					SqlCommand cmd = new SqlCommand("SELECT Id FROM Utilizadores WHERE Nome=@nome", myCon);
					cmd.Parameters.AddWithValue("@nome", utilizadorNome);
					int utilizadorId = Convert.ToInt32(cmd.ExecuteScalar());

					// 2. Pegar ou criar a coleção
					cmd = new SqlCommand("SELECT Id FROM Colecoes WHERE UtilizadorId=@uid", myCon);
					cmd.Parameters.AddWithValue("@uid", utilizadorId);
					object colecaoIdObj = cmd.ExecuteScalar();

					if (colecaoIdObj == null)
					{
						cmd = new SqlCommand("INSERT INTO Colecoes (UtilizadorId, Nome, DataCriacao) OUTPUT INSERTED.Id VALUES (@uid, 'Minha Coleção', GETDATE())", myCon);
						cmd.Parameters.AddWithValue("@uid", utilizadorId);
						colecaoIdObj = cmd.ExecuteScalar();
					}
					int colecaoId = Convert.ToInt32(colecaoIdObj);

					// 3. Inserir na coleção se ainda não existir
					cmd = new SqlCommand(@"
                IF NOT EXISTS (SELECT 1 FROM ColecaoItens WHERE ColecaoId=@cid AND MoedaNotaId=@mid)
                INSERT INTO ColecaoItens (ColecaoId, MoedaNotaId, DataAdicao) VALUES (@cid, @mid, GETDATE())", myCon);

					cmd.Parameters.AddWithValue("@cid", colecaoId);
					cmd.Parameters.AddWithValue("@mid", moedaNotaId);

					cmd.ExecuteNonQuery();
				}

				// Redireciona para a coleção do usuário
				Response.Redirect("MinhaColecao.aspx");
			}
		}
	}
}