# 🌐 LojaAPI - O Balcão Digital (REST API)

> Projeto desenvolvido durante o **Módulo 4: O Balcão (Web API)** do curso de Desenvolvimento Backend.

## 📖 Sobre o Projeto
 
O **LojaAPI** é a evolução do antigo sistema de console. Agora, a lógica de negócios foi exposta através de uma **API RESTful** construída com **.NET 8**.

O objetivo deste projeto é permitir que sistemas externos (como sites, aplicativos móveis ou postman) se comuniquem com o banco de dados da loja através do protocolo HTTP, utilizando o padrão JSON.

**🔥 Diferencial:** Este projeto abandona a interface de linha de comando (CLI) e adota **Controllers** e **Injeção de Dependência**, preparando a estrutura para escalabilidade.

## ⚙️ Funcionalidades

- [x] **CRUD Completo:** Create (POST), Read (GET), Update (PUT) e Delete (DELETE).
- [x] **Documentação Automática:** Integração com **Swagger (OpenAPI)** para testes visuais.
- [x] **Persistência Real:** Conexão com MySQL via Entity Framework Core.
- [x] **Status Codes:** Retorno correto de códigos HTTP (200, 201, 204, 404).

## 🚀 Tecnologias Utilizadas

* **.NET 8 (LTS)** - Plataforma de desenvolvimento.
* **ASP.NET Core Web API** - Framework para construção de serviços HTTP.
* **Entity Framework Core 8** - ORM para manipulação do banco de dados.
* **Pomelo.EntityFrameworkCore.MySql** - Driver de conexão.
* **Swagger UI** - Interface para documentação e testes.

## 🔌 Endpoints (Rotas)

A API expõe o recurso `Produtos` através das seguintes rotas:

| Método | Rota | Descrição | Status Sucesso |
|---|---|---|---|
| **GET** | `/api/produtos` | Lista todos os produtos | `200 OK` |
| **GET** | `/api/produtos/{id}` | Busca um produto pelo ID | `200 OK` |
| **POST** | `/api/produtos` | Cadastra um novo produto | `201 Created` |
| **PUT** | `/api/produtos/{id}` | Atualiza um produto existente | `204 No Content` |
| **DELETE** | `/api/produtos/{id}` | Remove um produto | `204 No Content` |

## 📦 Como rodar o projeto

### Pré-requisitos
* [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
* Servidor MySQL rodando (Local ou Docker)

### Passo a passo

1. **Clone o repositório:**
   ```bash
   git clone [https://github.com/GabrielCezario1/LojaAPI.git](https://github.com/GabrielCezario1/LojaAPI.git)
   cd LojaAPI