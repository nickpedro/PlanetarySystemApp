🌌 PlanetarySystemApp

Aplicação desktop desenvolvida em C# .NET (WinForms) com arquitetura em camadas, integrada a múltiplas APIs externas para consulta de informações astronômicas, imagens espaciais e persistência de dados em banco SQL Server.

O sistema permite consultar informações sobre planetas do sistema solar, visualizar imagens dinâmicas, consumir conteúdos oficiais da NASA e armazenar os dados localmente utilizando SQL Server.

🚀 Funcionalidades

🔹 Consulta de planetas via API REST
🔹 Exibição dinâmica de imagens espaciais
🔹 Integração com NASA APOD API
🔹 CRUD completo com SQL Server
🔹 Persistência de imagens e dados astronômicos
🔹 Interface gráfica com WinForms
🔹 Arquitetura em camadas (MVC)
🔹 Consumo de múltiplas APIs externas
🔹 Integração com Postman para testes REST
🔹 Atualização dinâmica de imagens dos planetas

🧱 Arquitetura

O projeto foi estruturado utilizando arquitetura em camadas seguindo o padrão MVC (Model-View-Controller).

📁 Estrutura do Projeto

📁 Models → Representação dos dados
📁 Controllers → Regras de negócio e controle de fluxo
📁 Services → Consumo das APIs externas
📁 Repositories → Persistência e CRUD SQL Server
📁 Views → Interface gráfica WinForms
📁 Utils → Gerenciamento de conexão com banco de dados

## 📊 Arquitetura e Fluxo

![Arquitetura do Sistema](img/Fluxograma Miro.jpg)
<img width="1043" height="784" alt="image" src="https://github.com/user-attachments/assets/bc31e0c7-a469-41cb-a8fe-13a45411bcd9" />

🔗 Fluxograma completo no Miro:  
[Visualizar Arquitetura no Miro](https://miro.com/welcomeonboard/RFlZNWUxcitEWjJyM2lKcEhIWTZleGNaczgwZXhqV0d6ZzhCbm9PcW5Hd1ZXeG9yYkZtQnRFOVM2ZkhoZWZlY1gvdms2ZlIvdXF6V3lITmNOcFRJZ0JsMXNQRzdMZzNSTURFMDM3Vi9hWHdLYXoxZnVIcy9aTjlVblhRK293cmNBS2NFMDFkcUNFSnM0d3FEN050ekl3PT0hdjE=?share_link_id=7854387880)

🔄 Fluxo da Aplicação

Usuário
↓
WinForms UI (Form1)
↓
PlanetaController
↓
Services Layer
↓
APIs Externas / SQL Server

🌐 APIs Utilizadas
🚀 Solar System OpenData API

Responsável pelas informações astronômicas dos planetas.

🖼️ Unsplash API

Responsável pelas imagens dinâmicas dos planetas.

🌌 NASA APOD API

Responsável pela funcionalidade Astronomy Picture of the Day.

🧪 Testes de API

Os endpoints REST foram testados utilizando:

✅ Postman
✅ HttpClient
✅ Newtonsoft.Json

🗄️ Banco de Dados

O projeto utiliza Microsoft SQL Server para persistência dos dados.

📋 Estrutura da tabela
CREATE TABLE Planetas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100),
    TemLuas BIT,
    QuantidadeLuas INT,
    Elementos NVARCHAR(MAX),
    Descricao NVARCHAR(MAX),
    UrlImagem NVARCHAR(MAX)
);
🛠 Tecnologias Utilizadas
C# .NET WinForms
SQL Server
ADO.NET
HttpClient
Newtonsoft.Json
REST APIs
Postman
Miro
MVC Architecture
📦 Como Executar o Projeto
1️⃣ Clone o repositório
git clone https://github.com/nickpedro/PlanetarySystemApp
2️⃣ Abra no Visual Studio
PlanetarySystemApp.sln
3️⃣ Configure o SQL Server

Crie o banco:

CREATE DATABASE PlanetarySystemDB;
4️⃣ Atualize a Connection String

Arquivo:

App.config
5️⃣ Execute o projeto
F5
🎨 Interface

A aplicação possui:

✅ Consulta dinâmica de planetas
✅ Visualização de imagens espaciais
✅ Dashboard WinForms
✅ Integração com APIs em tempo real
✅ CRUD completo
✅ Área dedicada ao NASA APOD

📊 Arquitetura e Fluxo

O projeto possui documentação arquitetural e fluxograma desenvolvidos no Miro, demonstrando:

✅ Fluxo de dados
✅ Integração entre camadas
✅ Comunicação com APIs externas
✅ Persistência SQL Server
✅ Estrutura MVC

📌 Melhorias Futuras

⭐ Tema espacial dark moderno
⭐ Histórico de imagens NASA APOD
⭐ Sistema de favoritos
⭐ Busca avançada de planetas
⭐ Integração com SpaceX API
⭐ Dashboard estatístico
⭐ Versão Web ASP.NET Core
⭐ Autenticação de usuários

👨‍💻 Autor

Desenvolvido por Pedro Henrique

🔗 GitHub:
https://github.com/nickpedro

📄 Licença

Projeto desenvolvido para fins de estudo, aprendizado e portfólio profissional.
