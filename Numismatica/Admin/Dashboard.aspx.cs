using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Numismatica.Admin
{
	public partial class Dashboard : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Session["perfil"] == null || Session["perfil"].ToString() != "Admin")
			{
				Response.Redirect("~/Login.aspx");
			}

			if (!IsPostBack)
			{
				CarregarEstatisticas();
				CarregarTopMoedas();
			}
		}

		private void CarregarEstatisticas()
		{
			using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString))
			{
				con.Open();

				// Total de utilizadores
				SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Utilizadores", con);
				lblTotalUtilizadores.Text = cmd.ExecuteScalar().ToString();

				// Total com coleções
				cmd = new SqlCommand("SELECT COUNT(DISTINCT UtilizadorId) FROM Colecoes", con);
				lblTotalComColecao.Text = cmd.ExecuteScalar().ToString();

				// Média de moedas por utilizador
				cmd = new SqlCommand(@"
                    SELECT AVG(Quantidade) 
                    FROM (
                        SELECT COUNT(*) AS Quantidade
                        FROM ColecaoItens ci
                        INNER JOIN Colecoes c ON ci.ColecaoId = c.Id
                        GROUP BY c.UtilizadorId
                    ) AS Sub", con);
				object media = cmd.ExecuteScalar();
				lblMediaMoedas.Text = media != DBNull.Value ? string.Format("{0:F2}", media) : "0";

				// Utilizador com mais moedas
				cmd = new SqlCommand(@"
                    SELECT TOP 1 u.Nome, COUNT(*) AS Qtd
                    FROM ColecaoItens ci
                    INNER JOIN Colecoes c ON ci.ColecaoId = c.Id
                    INNER JOIN Utilizadores u ON c.UtilizadorId = u.Id
                    GROUP BY u.Nome
                    ORDER BY Qtd DESC", con);

				SqlDataReader reader = cmd.ExecuteReader();
				if (reader.Read())
				{
					lblTopUtilizador.Text = $"{reader["Nome"]} ({reader["Qtd"]} moedas)";
				}
				else
				{
					lblTopUtilizador.Text = "Nenhum";
				}
				reader.Close();
			}
		}

		private void CarregarTopMoedas()
		{
			using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString))
			{
				string sql = @"SELECT TOP 10 Titulo, ValorAtual FROM MoedasNotas ORDER BY ValorAtual DESC";
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				DataTable dt = new DataTable();
				da.Fill(dt);
				gvTopMoedas.DataSource = dt;
				gvTopMoedas.DataBind();
			}
		}
	}
}