using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace Numismatica
{
	public partial class Ativacao : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			// 1. Lê o parâmetro da URL (encriptado)
			string utilizador_url = Request.QueryString["util"];

			// 2. Desencripta o nome do utilizador
			string utilizador_desencriptado = DecryptString(utilizador_url);

			SqlConnection myCon = new SqlConnection(ConfigurationManager.ConnectionStrings["BD_Conexao"].ConnectionString);
			SqlCommand myCommand = new SqlCommand();
			myCommand.Connection = myCon;
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.CommandText = "ativacao";

			// 3. Envia os dados para a procedure
			myCommand.Parameters.AddWithValue("@nome", utilizador_desencriptado);

			myCon.Open();
			myCommand.ExecuteNonQuery();
			myCon.Close();

			// 4. Exibe a mensagem de sucesso
			pnlMensagem.Visible = true;
		}








		// Método para encriptar uma string
		public static string DecryptString(string Message)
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

			// Step 3. Setup the decoder
			TDESAlgorithm.Key = TDESKey;
			TDESAlgorithm.Mode = CipherMode.ECB;
			TDESAlgorithm.Padding = PaddingMode.PKCS7;

			// Step 4. Convert the input string to a byte[]
			// Reverte os caracteres substituídos
			Message = Message.Replace("KOKOKO", "+");
			Message = Message.Replace("JOJOJO", "/");
			Message = Message.Replace("IOIOIO", "\\");


			byte[] DataToDecrypt = Convert.FromBase64String(Message);

			// Step 5. Attempt to decrypt the string
			try
			{
				ICryptoTransform Decryptor = TDESAlgorithm.CreateDecryptor();
				Results = Decryptor.TransformFinalBlock(DataToDecrypt, 0, DataToDecrypt.Length);
			}
			finally
			{
				// Clear the TripleDes and Hashprovider services of any sensitive information
				TDESAlgorithm.Clear();
				HashProvider.Clear();
			}

			// Step 6. Return the decrypted string in UTF8 format
			return UTF8.GetString(Results);// Retorna o texto desencriptado


		}

	}

}