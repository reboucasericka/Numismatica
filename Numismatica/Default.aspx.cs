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
	public partial class Default : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				CarregarMoedasDisponiveis();
			}
		}

		private void CarregarMoedasDisponiveis()
		{
			SqlConnection myCon = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString);
			SqlCommand myCommand = new SqlCommand();
			myCommand.Connection = myCon;

			string sql = @"
                SELECT
                    m.Id as MoedaNotaId,
                    m.Titulo,
                    m.Descricao,
                    t.Nome AS Tipo,
                    e.Nome AS Estado,
                    m.ValorAtual,
                    i.CaminhoImagem
                FROM MoedasNotas m
LEFT JOIN Tipos t ON m.TipoId = t.TipoId
LEFT JOIN Estados e ON m.EstadoId = e.EstadoId
LEFT JOIN ImagensMoedasNotas i ON m.Id = i.MoedaNotaId";

			myCommand.CommandType = CommandType.Text;
			myCommand.CommandText = sql;

			SqlDataAdapter da = new SqlDataAdapter(myCommand);
			DataTable dt = new DataTable();

			try
			{
				myCon.Open();
				da.Fill(dt);
				rptMoedasDisponiveis.DataSource = dt;
				rptMoedasDisponiveis.DataBind();
			}
			catch (Exception ex)
			{
				lbl_mensagem.Text = "Ocorreu um erro ao carregar as moedas disponíveis: " + ex.Message;
				lbl_mensagem.Visible = true;
			}
			finally
			{
				myCon.Close();
			}
		}

		protected void rptMoedasDisponiveis_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			if (e.CommandName == "Detalhes")
			{
				int moedaNotaId = Convert.ToInt32(e.CommandArgument);
				Response.Redirect($"DetalhesMoeda.aspx?id={moedaNotaId}");
			}
		}
	}
}