using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Numismatica
{
	public partial class Login : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}

        protected void btn_Entrar_Click(object sender, EventArgs e)
        {
			SqlConnection myCon = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString);
			SqlCommand myCommand = new SqlCommand();
			myCommand.Connection = myCon;
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.CommandText = "login";
			// 2. Envia os dados do formulário para a procedure
			myCommand.Parameters.AddWithValue("@nome", tb_utilizador.Text);
			myCommand.Parameters.AddWithValue("@pw", EncryptString(tb_pw.Text));
			
			// 3. Parâmetro de saída para saber se utilizador já existe
			SqlParameter valor = new SqlParameter();
			valor.ParameterName = "@retorno";
			valor.Direction = ParameterDirection.Output;
			valor.SqlDbType = SqlDbType.Int;

			myCommand.Parameters.Add(valor);

			// 4. Parâmetro de saída para saber o perfil do utilizador
			SqlParameter valor_perfil = new SqlParameter();
			valor_perfil.ParameterName = "@retorno_perfil";
			valor_perfil.Direction = ParameterDirection.Output;
			valor_perfil.SqlDbType = SqlDbType.VarChar;
			valor_perfil.Size = 50;

			myCommand.Parameters.Add(valor_perfil);

			// 4. Executa a procedure
			myCon.Open();
			myCommand.ExecuteNonQuery();
			int resposta = Convert.ToInt32(myCommand.Parameters["@retorno"].Value);
			string resposta_perfil = myCommand.Parameters["@retorno_perfil"].Value.ToString();
			myCon.Close();

			// 5. Verifica se utilizador já existe
			if (resposta == 0)
			{
				lbl_mensagem.Text = "Utilizador ou palavra-passe incorretos.";				
			}
			else if (resposta == 2)
			{
				lbl_mensagem.Text = "Conta não ativada. Verifique o seu email.";
			}
			else
			{
				// guarda sessão do utilizador logado
				Session["utilizador"] = tb_utilizador.Text;
				Session["perfil"] = resposta_perfil;
				// redireciona direto para MinhasColecoes
				Response.Redirect("MinhaColecao.aspx");
			}
		}













		// Função de encriptação da password
		public static string EncryptString(string Message)
		{
			string Passphrase = "cinel";
			byte[] Results;
			UTF8Encoding UTF8 = new UTF8Encoding();

			MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
			byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));

			TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
			TDESAlgorithm.Key = TDESKey;
			TDESAlgorithm.Mode = CipherMode.ECB;
			TDESAlgorithm.Padding = PaddingMode.PKCS7;

			byte[] DataToEncrypt = UTF8.GetBytes(Message);

			try
			{
				ICryptoTransform Encryptor = TDESAlgorithm.CreateEncryptor();
				Results = Encryptor.TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);
			}
			finally
			{
				TDESAlgorithm.Clear();
				HashProvider.Clear();
			}

			string enc = Convert.ToBase64String(Results);
			enc = enc.Replace("+", "KOKOKO");
			enc = enc.Replace("/", "JOJOJO");
			enc = enc.Replace("\\", "IOIOIO");
			return enc;
		}
	}
}