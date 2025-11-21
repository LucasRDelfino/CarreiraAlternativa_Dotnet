📘 CareerBotAPI – README Oficial
👥 Integrantes do Grupo

Pedro Henrique Silva de Morais – RM98804

Lucas Rodrigues Delfino – RM550196

🤖 CareerBotAPI – O Futuro do Trabalho na Prática

A CareerBotAPI é uma API RESTful desenvolvida em ASP.NET Core 8 que recebe informações de um usuário (nome, interesses e experiência profissional) e gera recomendações automáticas de carreira com base em regras simples de inferência.

Ela foi criada como parte da atividade “O Futuro do Trabalho”, aplicando boas práticas de desenvolvimento de APIs, persistência de dados e documentação completa.

🧰 Tecnologias Utilizadas
Tecnologia	Uso
.NET 8 Web API	Estrutura principal da aplicação
Entity Framework Core	Acesso ao banco de dados
SQL Server Local	Persistência dos dados
Azure Data Studio	Gerenciamento do banco
Swagger (OpenAPI)	Testes interativos e documentação
Arquitetura Versionada (v1)	/api/v1/...

🛠️ 1. Como Rodar o Projeto
Pré-requisitos

✔️ .NET 8 SDK

✔️ SQL Server (Express ou LocalDB)

✔️ Azure Data Studio

✔️ Terminal PowerShell ou CMD

🗄️ 2. Criando o Banco de Dados (SEM MIGRATIONS)

A aplicação usa SQL Server, então basta rodar este script no Azure Data Studio:

📌 SQL Script Oficial – CareerBotDB
CREATE DATABASE CareerBotDB;
GO

USE CareerBotDB;
GO

CREATE TABLE UserProfiles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(200) NOT NULL,
    Interesses NVARCHAR(MAX) NULL,
    Experiencia NVARCHAR(MAX) NULL,
    CriadoEm DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE Recommendations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Carreira NVARCHAR(200) NOT NULL,
    MiniAcao NVARCHAR(MAX) NOT NULL,
    ProfileId INT NOT NULL,
    FOREIGN KEY (ProfileId) REFERENCES UserProfiles(Id)
);
GO

🔌 3. Configuração da Connection String

No arquivo appsettings.json:

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=CareerBotDB;Trusted_Connection=True;TrustServerCertificate=True;"
}


Se usar login e senha:

"Server=localhost;Database=CareerBotDB;User Id=sa;Password=SUA_SENHA;TrustServerCertificate=True;"

▶️ 4. Rodando a API

No diretório do projeto:

dotnet run


Acesse no navegador:

http://localhost:xxxx/swagger


(Porta varia e aparece no terminal.)

🌐 5. Endpoints (API v1)

Base URL:

/api/v1

➤ Criar Perfil — POST /api/v1/profile
JSON de exemplo:
{
  "nome": "Pedro",
  "interesses": "pessoas, rh, comunicação",
  "experiencia": "voluntário em projetos sociais"
}

➤ Buscar Perfil — GET /api/v1/profile/{id}

Exemplo:

GET /api/v1/profile/1

➤ Atualizar Perfil — PUT /api/v1/profile/{id}
{
  "id": 1,
  "nome": "Lucas",
  "interesses": "dev, programação, tecnologia",
  "experiencia": "Estagiário de dados e engenharia"
}

➤ Deletar Perfil — DELETE /api/v1/profile/{id}
DELETE /api/v1/profile/1

🎯 6. Recomendação de Carreira (v1,v2)

Endpoint:

POST /api/v1/recommendations/{profileId}


Exemplo:

POST /api/v1/recommendations/1

Resposta esperada:
[
  {
    "carreira": "Analista de Dados",
    "miniAcao": "Aprender SQL; criar projetos; montar portfólio",
    "profileId": 1
  },
  {
    "carreira": "Desenvolvedor Web Júnior",
    "miniAcao": "Estudar HTML/CSS/JS; criar projeto; aprender Git",
    "profileId": 1
  },
  {
    "carreira": "Marketing Digital",
    "miniAcao": "Criar conteúdo; curso básico; praticar SEO",
    "profileId": 1
  }
]

POST /api/v2/recommendations/1

Resposta esperada:
[
  {
    "carreira": "Desenvolvedor Web Júnior",
    "miniAcao": "Estudar HTML/CSS/JS; criar projeto; aprender Git",
    "profileId": 1
  }
]
