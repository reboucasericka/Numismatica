using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI.WebControls.WebParts;


namespace Numismatica
{
	public partial class Registo : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			/*
			if (!IsPostBack)
			{
				string cs = ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString;
				using (SqlConnection myCon = new SqlConnection(cs))
				{
					SqlCommand myCommand = new SqlCommand("SELECT Id, Nome FROM Perfis", myCon);
					myCon.Open();
					SqlDataReader reader = myCommand.ExecuteReader();
					ddl_perfil.DataSource = reader;
					ddl_perfil.DataBind();
				}
			}*/
		}      

		protected void btn_inserir_Click(object sender, EventArgs e)
		{
			SqlConnection myCon = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString);
			SqlCommand myCommand = new SqlCommand();
			myCommand.Connection = myCon;
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.CommandText = "registrar_utilizador";
			// 2. Envia os dados do formulário para a procedure
			myCommand.Parameters.AddWithValue("@nome", tb_utilizador.Text);
			myCommand.Parameters.AddWithValue("@pw", EncryptString(tb_pw.Text));
			myCommand.Parameters.AddWithValue("@email", tb_email.Text);
			myCommand.Parameters.AddWithValue("@perfilId", ddl_perfil.SelectedValue);
			
			// 3. Parâmetro de saída para saber se utilizador já existe
			SqlParameter valor = new SqlParameter();
			valor.ParameterName = "@retorno";
			valor.Direction = ParameterDirection.Output;
			valor.SqlDbType = SqlDbType.Int;

			myCommand.Parameters.Add(valor);
			// 4. Executa a procedure
			myCon.Open();
			myCommand.ExecuteNonQuery();
			int resposta = Convert.ToInt32(myCommand.Parameters["@retorno"].Value);
			myCon.Close();

			// 5. Verifica se utilizador já existe
			if (resposta == 0)
			{
				lbl_mensagem.Text = "Esse utilizador já existe, escolhe outro!!!";
				lbl_mensagem.CssClass = "alert-error"; // opcional se tiver css
				lbl_mensagem.Visible = true;
			}
			else
			{
				lbl_mensagem.ForeColor = System.Drawing.Color.Green;
				lbl_mensagem.Text = "Conta criada com sucesso. Verifique o seu email para ativar.";
				lbl_mensagem.Visible = true;

				

				try
				{
					// 6. Envia e-mail de ativação
					MailMessage email = new MailMessage();
					SmtpClient smtp = new SmtpClient();
					email.From = new MailAddress("reboucasericka@gmail.com");
					email.To.Add(tb_email.Text);

					email.Subject = "Ative a sua conta";
					email.IsBodyHtml = true;

					string urlBase = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
					string link = $"{urlBase}/Ativacao.aspx?util={EncryptString(tb_utilizador.Text)}";
					email.Body = $"Para ativar a sua conta clique <a href='{link}'>aqui</a>.";


					// Link de ativação com o nome do utilizador encriptado
					//email.Body = $"Para finalizar a sua inscricao é preciso validar a sua conta clique <a href='https://localhost:44305/Ativacao.aspx?util={EncryptString(tb_utilizador.Text)}'> aqui</a>";

					// Configuração do servidor SMTP do Gmail
					smtp.Host = "smtp.gmail.com";// Envia o e-mail
					smtp.Port = 587;
					smtp.Credentials = new NetworkCredential("reboucasericka@gmail.com", "lhhj wtpf npmj waqf");
					smtp.EnableSsl = true;
					smtp.Send(email);
				}
				catch (Exception ex)
				{
					lbl_mensagem.Text = "Erro ao enviar email: " + ex.Message;
					lbl_mensagem.CssClass = "alert-error";
					lbl_mensagem.Visible = true;
				}
			}
		}

		// Função para encriptar com TripleDES
		public static string EncryptString(string Message)
		{
			string Passphrase = "cinel";
			byte[] Results;
			System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();

			// Step 1. We hash the passphrase using MD5
			// We use the MD5 hash generator as the result is a 128 bit byte array
			// which is a valid length for the TripleDES encoder we use below

			MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
			byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));

			// Step 2. Create a new TripleDESCryptoServiceProvider object
			TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();

			// Step 3. Setup the encoder
			TDESAlgorithm.Key = TDESKey;
			TDESAlgorithm.Mode = CipherMode.ECB;
			TDESAlgorithm.Padding = PaddingMode.PKCS7;

			// Step 4. Convert the input string to a byte[]
			byte[] DataToEncrypt = UTF8.GetBytes(Message);

			// Step 5. Attempt to encrypt the string
			try
			{
				ICryptoTransform Encryptor = TDESAlgorithm.CreateEncryptor();
				Results = Encryptor.TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);
			}
			finally
			{
				// Clear the TripleDes and Hashprovider services of any sensitive information
				TDESAlgorithm.Clear();
				HashProvider.Clear();
			}

			// Step 6. Return the encrypted string as a base64 encoded string

			string enc = Convert.ToBase64String(Results);
			enc = enc.Replace("+", "KOKOKO");
			enc = enc.Replace("/", "JOJOJO");
			enc = enc.Replace("\\", "IOIOIO");
			return enc;
		}
	}
}