# 🚀 TodoApp API: Gestão de Tarefas (Desafio Técnico)

Esta é uma API RESTful para gestão de tarefas (ToDo), desenvolvida utilizando a **Arquitetura Limpa (Clean Architecture)** e as tecnologias mais recentes do ecossistema .NET.

## ✨ Características e Arquitetura

* **Padrão de Projeto:** Unit of Work e Repository.
* **Camadas:** Domain, Application, Infra e API (seguindo o princípio de separação de responsabilidades). 
* **API:** Implementada usando **Minimal APIs** (.NET 9+), garantindo código conciso e alta performance.
* **Acesso a Dados:** Entity Framework Core (EF Core).
* **Banco de Dados:** SQLite (em memória, para fácil execução local).
* **Injeção de Dependência:** Configurada no `Program.cs`.

## 🛠 Pré-requisitos

* [.NET 9 SDK](https://dotnet.microsoft.com/download) (ou .NET 8, se a versão 9 ainda estiver em preview).
* Docker (Opcional, para o bônus de Deploy).

## 🏃 Como Rodar a Aplicação

### Opção 1: Via Linha de Comando (.NET CLI)

1.  **Navegue** até a pasta raiz da solução (`TodoApp.sln`).
2.  **Restaure** os pacotes NuGet:
    ```bash
    dotnet restore
    ```
3.  **Execute** o projeto da API:
    ```bash
    dotnet run --project TodoApp.Api
    ```
4.  O servidor iniciará, geralmente nas portas `https://localhost:7204` e `http://localhost:5140`.

### 📖 Documentação (Swagger/OpenAPI)

Após executar a aplicação, o navegador deve abrir automaticamente na interface de documentação.

Caso não abra, acesse manualmente: `https://localhost:7204/swagger`

---

### Bônus: 🐳 Deploy com Docker

Para rodar a aplicação em um contêiner (sem precisar ter o .NET SDK instalado localmente):

1.  **Navegue** até a pasta raiz da solução (`TodoApp.sln`).
2.  **Construa a imagem** Docker:
    ```bash
    docker build -t todoapi .
    ```
3.  **Execute o contêiner**, mapeando a porta 80 do contêiner para a porta 8080 do host:
    ```bash
    docker run -d -p 8080:8080 --name todo-app todoapi
    ```
4.  Acesse a API no seu navegador: `http://localhost:8080/swagger`

---

## 💻 Endpoints Implementados (CRUD)

| Método | Rota | Descrição | Parâmetros de Filtro (GET) |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/todo` | Lista todas as tarefas com filtros opcionais. | `status` (0:Pendente, 1:EmAndamento, 2:Concluido), `dataVencimento` |
| `GET` | `/api/todo/{id}` | Busca uma tarefa específica. | |
| `POST` | `/api/todo` | Cria uma nova tarefa (Status inicial é `Pendente`). | |
| `PUT` | `/api/todo/{id}` | Atualiza todos os campos de uma tarefa. | |
| `DELETE` | `/api/todo/{id}` | Remove uma tarefa. | |
