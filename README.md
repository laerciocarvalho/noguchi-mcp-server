# Noguchi MCP Server

**Servidor Model Context Protocol (MCP) desenvolvido com C# e .NET 10
para disponibilizar o cardápio e funcionalidades de uma pizzaria a
clientes compatíveis com MCP e aplicações baseadas em IA.**

O Noguchi MCP Server é um projeto de portfólio construído a partir de um
cenário de negócio real: uma pizzaria com catálogo de produtos,
categorias, ingredientes e preços por tamanho.

A solução demonstra como dados e funcionalidades de negócio podem ser
disponibilizados a aplicações de IA por meio do **Model Context Protocol
(MCP)**, utilizando ferramentas (*Tools*), recursos (*Resources*) e
prompts (*Prompts*).

O projeto utiliza o SDK oficial de MCP para .NET e adota princípios de
Clean Architecture para separar as regras de negócio, os casos de uso, a
infraestrutura e a camada responsável pela exposição do protocolo.

## Funcionalidades implementadas

-   **5 MCP Tools** para consulta e pesquisa do cardápio, detalhes de
    pizzas, busca por ingredientes e comparação de preços.
-   **2 MCP Resources** para disponibilização do catálogo completo e da
    relação de ingredientes.
-   **1 MCP Prompt** com instruções para recomendações fundamentadas
    exclusivamente nos dados disponibilizados pelo catálogo.
-   Catálogo JSON com **65 pizzas**, distribuídas em **6 categorias**.
-   Regras de precificação por categoria e tamanho: **Broto, Grande e
    Gigante**.
-   Testes automatizados nas camadas de domínio, aplicação e
    infraestrutura.

## Arquitetura

A solução está organizada em quatro projetos principais:

``` text
src/
├── Noguchi.Domain/
├── Noguchi.Application/
├── Noguchi.Infrastructure/
└── Noguchi.Mcp/

tests/
├── Noguchi.Domain.Tests/
├── Noguchi.Application.Tests/
└── Noguchi.Infrastructure.Tests/
```

### Responsabilidades das camadas

  -----------------------------------------------------------------------
  Camada                              Responsabilidade
  ----------------------------------- -----------------------------------
  **Domain**                          Entidades, objetos de valor, enums
                                      e regras de negócio

  **Application**                     Casos de uso, consultas, DTOs e
                                      contratos de repositório

  **Infrastructure**                  Leitura do catálogo JSON,
                                      repositórios e mapeamento dos dados

  **MCP**                             Transporte HTTP, injeção de
                                      dependência e exposição de Tools,
                                      Resources e Prompts
  -----------------------------------------------------------------------

A camada MCP funciona como mecanismo de entrega das capacidades da
aplicação. As regras de negócio permanecem independentes dos detalhes do
protocolo.

## Componentes MCP

### Tools

  -----------------------------------------------------------------------
  Tool                                Descrição
  ----------------------------------- -----------------------------------
  `get_menu`                          Retorna o cardápio completo

  `get_pizza_details`                 Retorna os detalhes de uma pizza
                                      específica

  `search_pizzas`                     Pesquisa pizzas com base nos
                                      ingredientes informados

  `get_cheapest_pizza`                Localiza as pizzas de menor preço
                                      que atendem aos critérios
                                      informados

  `get_menu_categories`               Lista as categorias disponíveis no
                                      cardápio
  -----------------------------------------------------------------------

### Resources

  -----------------------------------------------------------------------
  Resource                            Descrição
  ----------------------------------- -----------------------------------
  `menu://catalog`                    Disponibiliza o catálogo completo,
                                      incluindo informações de preços

  `menu://ingredients`                Disponibiliza a relação de
                                      ingredientes presentes no catálogo
  -----------------------------------------------------------------------

### Prompt

  -----------------------------------------------------------------------
  Prompt                              Descrição
  ----------------------------------- -----------------------------------
  `pizza_recommendation`              Fornece instruções para recomendar
                                      pizzas com base nas preferências do
                                      usuário e nos dados do catálogo,
                                      evitando inventar produtos,
                                      ingredientes ou preços

  -----------------------------------------------------------------------

## Tecnologias e conceitos

-   C#
-   .NET 10
-   ASP.NET Core
-   Model Context Protocol (MCP)
-   SDK oficial de MCP para .NET
-   System.Text.Json
-   Injeção de Dependência
-   Clean Architecture
-   xUnit

## Executando localmente

### Pré-requisitos

-   .NET 10 SDK
-   Cliente compatível com MCP ou MCP Inspector

### Clonar o repositório

``` bash
git clone https://github.com/laerciocarvalho/noguchi-mcp-server.git
cd noguchi-mcp-server
```

### Executar o servidor

``` bash
dotnet run --project src/Noguchi.Mcp
```

O servidor utiliza transporte HTTP. Conecte um cliente MCP ao endpoint
configurado pela aplicação.

### Executar os testes

``` bash
dotnet test
```

## Validação realizada

A implementação foi validada utilizando o **MCP Inspector**, incluindo:

-   Descoberta e execução das Tools.
-   Descoberta e leitura dos Resources.
-   Descoberta e leitura do Prompt.
-   Carregamento do catálogo e consulta dos preços.
-   Publicação em configuração Release.
-   Execução do artefato publicado em ambiente `Production`.

Na última execução registrada, a suíte automatizada apresentou **34
testes aprovados**.

## Decisões de projeto

Algumas decisões técnicas adotadas durante o desenvolvimento:

-   **Registro explícito dos componentes MCP:** as Tools, Resources e
    Prompts são registrados individualmente, permitindo controlar quais
    capacidades ficam expostas pelo servidor.
-   **Catálogo JSON na versão inicial:** mantém a solução simples e
    permite concentrar o escopo na implementação do MCP e na integração
    com os dados de negócio.
-   **Precificação separada da entidade Pizza:** os preços são definidos
    por categoria e tamanho, evitando duplicar informações de preço em
    cada produto.
-   **Transporte HTTP Stateless:** configuração adotada para o servidor
    MCP nesta versão.
-   **Clean Architecture:** mantém as regras de negócio isoladas da
    infraestrutura e dos detalhes específicos do protocolo.

## Roadmap

As funcionalidades abaixo são evoluções planejadas e **ainda não fazem
parte da versão implementada**:

-   Gerenciamento de carrinho de compras.
-   Composição e cálculo de orçamento de pedidos.
-   Criação, consulta e acompanhamento de pedidos.
-   Consulta de horários e opções de entrega.
-   Verificação de cobertura de entrega.
-   Integração com provedores de pagamento.

O objetivo é evoluir o servidor de uma solução de consulta de catálogo
para uma integração capaz de disponibilizar etapas de processos reais de
atendimento e vendas a clientes compatíveis com MCP.

## Escopo e segurança

Esta versão é um projeto de portfólio e demonstra a implementação do
protocolo MCP, a organização arquitetural e a validação local do
servidor.

A publicação local em ambiente `Production` foi validada, mas isso **não
significa que exista um serviço público hospedado**. Antes de
disponibilizar o endpoint publicamente, ainda são necessários o desenho
e a implementação dos mecanismos adequados de autenticação, autorização,
proteção e operação.

## Autor

**Laércio Carvalho**\
Desenvolvedor Backend .NET \| Integrações Corporativas \| Aplicações com
IA

GitHub: [github.com/laerciocarvalho](https://github.com/laerciocarvalho)
