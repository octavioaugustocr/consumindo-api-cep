# Consumindo API de CEP

Este projeto demonstra como consumir uma API de consulta de CEP utilizando C# e ASP.NET Core. Ele oferece um endpoint que permite buscar informações de endereço a partir de um CEP fornecido.

## Tecnologias Utilizadas

*   **C#**
*   **.NET 8.0**
*   **ASP.NET Core**
*   **Swagger/OpenAPI** para documentação da API

## Funcionalidades

*   Consulta de informações de endereço (logradouro, bairro, cidade, estado) a partir de um CEP.
*   Exposição de um endpoint RESTful para a consulta.

## Como Rodar o Projeto

Siga os passos abaixo para configurar e executar o projeto em sua máquina local:

### Pré-requisitos

Certifique-se de ter as seguintes ferramentas instaladas:

*   [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
*   Um editor de código, como [Visual Studio Code](https://code.visualstudio.com/) ou [Visual Studio](https://visualstudio.microsoft.com/pt-br/downloads/)

### Instalação

1.  Clone este repositório:

    ```bash
    git clone https://github.com/seu-usuario/consumindo-api-cep.git
    cd consumindo-api-cep
    ```

2.  Navegue até o diretório do projeto:

    ```bash
    cd consumindo-api-cep/consumindo-api-cep
    ```

3.  Restaure as dependências do projeto:

    ```bash
    dotnet restore
    ```

4.  Execute a aplicação:

    ```bash
    dotnet run
    ```

    A aplicação será iniciada e estará disponível em `https://localhost:7000` (ou outra porta configurada).

## Uso da API

Após iniciar a aplicação, você pode acessar a documentação da API via Swagger em `https://localhost:7000/swagger`.

### Endpoint

*   **GET `/api/cep/{cep}`**
    *   **Descrição:** Retorna informações de endereço para o CEP fornecido.
    *   **Parâmetros:**
        *   `cep` (string, path): O número do CEP a ser consultado (somente dígitos).
    *   **Exemplo de Resposta (Sucesso - Status 200 OK):**

        ```json
        {
          "cep": "01001000",
          "logradouro": "Praça da Sé",
          "complemento": "lado ímpar",
          "bairro": "Sé",
          "localidade": "São Paulo",
          "uf": "SP",
          "ibge": "3550308",
          "gia": "1004",
          "ddd": "11",
          "siafi": "7107"
        }
        ```

    *   **Exemplo de Resposta (Erro - Status 400 Bad Request ou 404 Not Found):**

        ```json
        {
          "message": "CEP inválido ou não encontrado."
        }
        ```

## Estrutura do Projeto

O projeto está organizado da seguinte forma:

*   `Controllers/`: Contém o `CepController.cs`, responsável por expor o endpoint da API.
*   `Models/`: Contém os modelos de dados, como `CepModels.cs`, que representa a estrutura da resposta da API de CEP.
*   `Services/`: Contém a lógica de negócio para consumir a API externa, incluindo `ICepInterface.cs` (interface) e `CepService.cs` (implementação).

## API de CEP Consumida

Este projeto utiliza a API pública do [ViaCEP](https://viacep.com.br/) para realizar as consultas de CEP.

## Contribuição

Contribuições são bem-vindas! Sinta-se à vontade para abrir issues ou pull requests.

## Autor

[Octávio Augusto Campos Ribeiro/https://www.linkedin.com/in/octavio-augusto-7b3501325/]

---
