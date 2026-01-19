# 📌 Sistema de RH – Cadastro de Funcionários (Azure + .NET)


## 🧩 Descrição do Projeto

Sistema de RH desenvolvido em ASP.NET Core Web API para cadastro de funcionários, com operações de CRUD, persistência em Azure SQL Database e registro de logs de todas as alterações no Azure Table Storage, utilizando Entity Framework, Swagger e Azure App Service.

---

## 🏗️ Arquitetura da Solução

- ASP.NET Core Web API (.NET 7)
- Azure SQL Database
- Azure Table Storage
- Entity Framework Core
- Swagger
- Azure App Service

---

## 🧱 Modelo Funcionario

```csharp
public class Funcionario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Endereco { get; set; }
    public string Ramal { get; set; }
    public string EmailProfissional { get; set; }
    public string Departamento { get; set; }
    public decimal Salario { get; set; }
    public DateTime DataAdmissao { get; set; }
}
```

---

## 🧱 Modelo FuncionarioLog

```csharp
public class FuncionarioLog : Funcionario
{
    public string PartitionKey { get; set; }
    public string RowKey { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public string TipoAcao { get; set; }
}
```

---

## 🔄 Endpoints

GET    /Funcionario/{id}  
POST   /Funcionario  
PUT    /Funcionario/{id}  
DELETE /Funcionario/{id}

---

## 📦 Exemplo de JSON

```json
{
  "nome": "Nome funcionario",
  "endereco": "Rua 1234",
  "ramal": "1234",
  "emailProfissional": "email@email.com",
  "departamento": "TI",
  "salario": 1000,
  "dataAdmissao": "2022-06-23T02:58:36.345Z"
}
```

---

## 🗄️ Banco de Dados

- Azure SQL Database
- Entity Framework Core com Migrations

Comandos:

dotnet ef migrations add InitialCreate  
dotnet ef database update

---

## 📑 Logs

Todas as ações de criação, atualização e exclusão de funcionários são registradas no Azure Table Storage, armazenando os dados completos do funcionário e o tipo da ação realizada.

---

## 🔐 Configuração

```json
{
  "ConnectionStrings": {
    "SqlConnection": "Server=SEU_SERVIDOR.database.windows.net;Database=FuncionarioDB;User Id=USUARIO;Password=SENHA;"
  },
  "AzureTableStorage": "DefaultEndpointsProtocol=https;AccountName=SEUACCOUNT;AccountKey=SUAKEY;EndpointSuffix=core.windows.net"
}
```

---

## ☁️ Publicação no Azure

1. Criar Azure SQL Database  
2. Criar Storage Account (Table Storage)  
3. Criar App Service  
4. Publicar a aplicação  

---

## ✅ Status

✔ CRUD completo  
✔ Logs no Azure Table Storage  
✔ Swagger configurado  
✔ Projeto pronto para entrega na DIO  

