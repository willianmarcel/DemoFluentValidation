# Validações Inteligentes no .NET com FluentValidation

Este projeto é uma API de demonstração construída em .NET 8 para exemplificar o uso da biblioteca **FluentValidation** de forma robusta e desacoplada, dentro de uma aplicação que segue os princípios da **Clean Architecture** e do padrão **CQRS**.

O objetivo é ir além das validações básicas (`[Required]`, `[MaxLength]`) e mostrar como implementar regras de negócio complexas, condicionais e assíncronas que dependem do estado da aplicação.

## Conceitos Fundamentais Aplicados

### 1. Clean Architecture
A solução é organizada em quatro projetos principais, cada um com uma responsabilidade clara, garantindo baixo acoplamento e alta testabilidade:

* **`Domain`**: Contém as entidades de negócio puras (ex: `Account`) e a lógica de domínio central. Não depende de nenhuma outra camada.
* **`Application`**: Orquestra a lógica da aplicação. Contém os casos de uso (Commands e Queries), suas validações (FluentValidation) e as interfaces para dependências externas (ex: `IAccountRepository`).
* **`Infrastructure`**: Implementa as interfaces da camada de Aplicação. É onde se encontra o acesso ao banco de dados (Entity Framework Core), serviços de e-mail, etc.
* **`Api`**: A camada de apresentação. Neste caso, uma Web API ASP.NET Core que expõe os endpoints e delega a execução para a camada de Aplicação.

### 2. CQRS com MediatR
Utilizamos o padrão **Command Query Responsibility Segregation (CQRS)** para separar as operações de escrita (Commands) das de leitura (Queries). A biblioteca **MediatR** é usada para implementar este padrão de forma simples, desacoplando os `Controllers` da lógica de negócio.

* **Commands**: Representam uma intenção de alterar o estado do sistema (ex: `CreateAccountCommand`, `WithdrawCommand`).
* **Queries**: Representam uma intenção de ler o estado do sistema (ex: `GetAccountByIdQuery`).
* **Handlers**: Classes que contêm a lógica para processar um Command ou uma Query.

### 3. FluentValidation
É a estrela do projeto. Em vez de poluir nossas entidades ou DTOs com atributos de validação, criamos classes de validação separadas e fortemente tipadas.

**Vantagens:**
* ✅ **Desacoplamento:** As regras de validação vivem em suas próprias classes, na camada de Aplicação.
* ✅ **Legibilidade:** A sintaxe fluente (`RuleFor(...)`) é extremamente natural e fácil de ler.
* ✅ **Poder e Flexibilidade:** Suporta regras condicionais, validações de coleções, validadores customizados e, crucialmente, **validações assíncronas** que podem consultar o banco de dados.
* ✅ **Testabilidade:** Validadores são classes simples que podem ser facilmente instanciadas e testadas unitariamente.

## Como Executar o Projeto

### Pré-requisitos
* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* Git

### Passos
1.  Clone o repositório:
    ```bash
    git clone <URL_DO_SEU_REPOSITORIO>
    cd <NOME_DA_PASTA>
    ```

2.  Navegue até a pasta da API:
    ```bash
    cd DemoFluent.Api
    ```

3.  Execute a aplicação:
    ```bash
    dotnet run
    ```
A API estará disponível em `https://localhost:7...` e `http://localhost:5...`. Você pode acessar a interface do Swagger em `/swagger`.

## Endpoints da API

| Verbo  | Rota                                | Descrição                                  |
| :----- | :---------------------------------- | :----------------------------------------- |
| `POST` | `/api/accounts`                     | Cria uma nova conta bancária.              |
| `GET`  | `/api/accounts/{id}`                | Busca os detalhes de uma conta por ID.     |
| `POST` | `/api/accounts/{id}/deposit`        | Realiza um depósito em uma conta.          |
| `POST` | `/api/accounts/{id}/withdraw`       | Realiza um saque de uma conta.             |

## Exemplos de Validações em Destaque

O poder do FluentValidation é demonstrado principalmente nas regras de negócio mais complexas.

### Criar Conta (`POST /api/accounts`)
* Nome do titular é obrigatório e deve ter entre 3 e 100 caracteres.
* Documento é obrigatório e deve ser um CPF/CNPJ válido (validação customizada simples).
* O depósito inicial mínimo é de R$ 100,00.

**Exemplo de erro:**
```json
{
    "InitialDeposit": [
        "O depósito inicial mínimo é de R$ 100,00."
    ]
}
```

### Saque (`POST /api/accounts/{id}/withdraw`)
Este é o melhor exemplo do poder da biblioteca, utilizando validação assíncrona para consultar o estado atual da conta antes de permitir a operação.

* ✅ **Regra Simples (`GreaterThan`):** O valor do saque deve ser maior que zero.
* ✅ **Regra Customizada (`Must`):** O valor do saque deve ser um múltiplo de R$ 10,00.
* ✅ **Regra Assíncrona (Saldo):** O valor do saque não pode ser maior que o saldo disponível na conta.
* ✅ **Regra Assíncrona (Status):** Não é permitido sacar de uma conta com status `Frozen` (Congelada).
* ✅ **Regra Assíncrona Condicional (Temporal):** Se a conta foi criada há menos de 30 dias, o valor máximo para saque é de R$ 500,00.

**Exemplo de Requisição Inválida (Saque de R$ 600 de uma conta nova):**
```http
POST /api/accounts/f4b1b3b3-1b1b-4b1b-8b1b-1b1b1b1b1b1b/withdraw
Content-Type: application/json

{
  "amount": 600
}
```

**Exemplo de Resposta de Erro (`400 Bad Request`):**
```json
{
    "Amount": [
        "Contas com menos de 30 dias de criação têm um limite de saque de R$ 500,00."
    ]
}
```

**Exemplo de Resposta de Erro (Saldo Insuficiente):**
```json
{
    "Amount": [
        "Saldo insuficiente. Seu saldo atual é de R$ 250,00."
    ]
}
```
---