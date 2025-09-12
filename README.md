# Catálogo Numismático

![Numismática](https://via.placeholder.com/720x200/007bff/FFFFFF?text=Numismatica+Catalog)

Um sistema web desenvolvido em **ASP.NET (C#)** para gestão de coleções de moedas e notas. O projeto permite que colecionadores registrem, visualizem e gerenciem suas coleções de forma organizada e segura.

---

## 📌 Funcionalidades

- **Catálogo de Moedas e Notas**:
  - Visualização de moedas e notas em um `GridView` com paginação.
  - Detalhes como título, descrição, tipo, estado, valor de cunho e valor atual.
  - Operações CRUD para gerenciamento das coleções.

- **Sistema de Autenticação**:
  - Registro de utilizadores com validação de unicidade de nome e e-mail.
  - Encriptação de senhas para segurança.
  - Ativação de contas via link enviado por e-mail.

- **Ativação de Conta**:
  - Página de ativação que recebe um parâmetro encriptado via URL.
  - Atualização automática do status de ativação no banco de dados.

- **Banco de Dados**:
  - Estrutura relacional com tabelas para utilizadores, moedas, notas, tipos e estados.
  - Procedures armazenadas para operações seguras e eficientes.

---

## 🛠 Tecnologias Utilizadas

- **Linguagem**: C#
- **Framework**: ASP.NET Web Forms
- **Banco de Dados**: SQL Server
- **Autenticação**: Encriptação de senhas com `TripleDESCryptoServiceProvider`
- **Interface**: HTML, CSS, Bootstrap
- **Ferramentas**: Visual Studio, SQL Server Management Studio (SSMS)

---

## 📂 Estrutura do Projeto

Numismatica/
├── Default.aspx          # Página principal com catálogo de moedas e notas
├── Registo.aspx          # Página de registro de utilizadores
├── Ativacao.aspx         # Página de ativação de contas
├── Login.aspx            # Página de login
├── App_Code/             # Classes e lógica de negócios
├── Styles/               # Arquivos CSS
└── Scripts/              # Arquivos JavaScript (se aplicável)


---

## 🚀 Como Executar o Projeto

### Pré-requisitos

- [Visual Studio](https://visualstudio.microsoft.com/) (2019 ou superior)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (2016 ou superior)
- .NET Framework 4.8

### Passos

1. Clone este repositório:
   ```bash
   git clone https://github.com/seu-usuario/Numismatica.git


Abra a solução no Visual Studio.


Configure a string de conexão no arquivo Web.config para apontar para o seu banco de dados SQL Server:
 Copiar<connectionStrings>
    <add name="BD_Conexao" connectionString="Data Source=SEU_SERVIDOR;Initial Catalog=Numismatica;Integrated Security=True;" providerName="System.Data.SqlClient"/>
</connectionStrings>


Execute o projeto no Visual Studio (F5).



📜 Licença
Este projeto está licenciado sob a MIT License. Veja o arquivo LICENSE para mais detalhes.

🤝 Contribuições
Contribuições são bem-vindas! Sinta-se à vontade para abrir uma issue ou enviar um pull request.

📬 Contato
Para dúvidas ou sugestões, entre em contato:

E-mail: reboucasericka@gmail.com
GitHub: https://reboucasericka.github.io/

