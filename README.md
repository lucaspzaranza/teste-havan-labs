# Teste Técnico – Havan Labs

Cadastro de clientes com preenchimento automático de endereço a partir do CEP.
Web API em .NET + SPA em React, com banco SQLite.

## Ferramentas utilizadas
- **Editor de código:** Visual Studio Code (VS Code)
- **Navegadores testados:** Microsoft Edge e Google Chrome
- **Pesquisa e auxílio:** Google, Claude¹ e Codex¹

¹ Usei Claude e Codex como apoio para pesquisar e consultar informações, além de
agilizar a criação do boilerplate dos projetos e da estilização inicial do
front-end. As ferramentas auxiliaram o desenvolvimento, mas as decisões do
projeto foram tomadas por mim. As respostas abertas do teste escrito também
foram redigidas manualmente.

## Pré-requisitos
- .NET SDK 10 (LTS): https://dotnet.microsoft.com/download
- Node.js 22 ou superior

Não é preciso instalar banco de dados: o arquivo SQLite já está no
repositório, com a tabela criada (`api/Data/app.db`).

## Como rodar

Abra dois terminais na raiz do projeto.

**Terminal 1 – API** (http://localhost:5237)
```
cd api
dotnet run
```

**Terminal 2 – Front-end** (http://localhost:5173)
```
cd frontend
npm install
npm run dev
```

Depois, abra http://localhost:5173 no navegador.

A documentação interativa da API (Swagger), onde também é possível testar os
endpoints, fica em http://localhost:5237/swagger. Ela está disponível em
ambiente de desenvolvimento, que é o padrão do `dotnet run`.

## Endpoints da API

| Método | Rota | Descrição | Respostas |
|---|---|---|---|
| GET | `/api/zipcodes/{zipCode}` | Busca o endereço de um CEP | 200, 400 (CEP inválido), 404 (não encontrado), 503 (serviço de CEP indisponível) |
| POST | `/api/customers` | Cadastra um cliente | 201, 400 (dados inválidos) |
| GET | `/api/customers` | Lista os clientes cadastrados | 200 |
| GET | `/api/customers/{id}` | Busca um cliente pelo id | 200, 404 |

Erros são devolvidos no formato padrão `ProblemDetails`, com a mensagem para o
usuário no campo `detail` (ou, nos erros de validação, agrupadas por campo).

## Serviço de CEP
Foi escolhido o **ViaCEP** (`https://viacep.com.br`), serviço gratuito e muito
utilizado para consulta de endereços por CEP. A princípio eu tinha tentado com a **BrasilAPI**,
mas ela não mostrou ser estável o suficiente pra utilização.

A API é quem consulta o serviço; o front-end não chama o serviço externo
diretamente. A chamada usa `IHttpClientFactory` (typed client) com timeout de
5 segundos. CEP inválido, CEP não encontrado e falha do serviço externo têm
respostas distintas (400, 404 e 503). O ViaCEP sinaliza CEP inexistente com
resposta 200 e um campo `erro`, tratado no serviço. Os campos do provedor, em
português, são mapeados para os nomes internos em um único ponto (o DTO da
resposta). Como o serviço está atrás de `IZipCodeService`, trocar de provedor
exige alterar apenas essa implementação.

## Decisões de projeto

### Back-end
- **Camadas e injeção de dependência:** controllers só traduzem o resultado em
  respostas HTTP; a regra fica em serviços (`ICustomerService`,
  `IZipCodeService`) injetados por construtor.
- **Entity Framework Core com SQLite:** o arquivo `api/Data/app.db` já vem com a
  tabela criada, sem migrations. O script que o originou está em
  `api/Data/schema.sql`.
- **DTOs:** a API nunca expõe a entidade diretamente. Há DTOs separados para
  entrada e saída, o que evita o envio de campos controlados pelo servidor
  (como `Id`).
- **Validação no back-end** com Data Annotations: nome obrigatório, telefone
  (10 ou 11 dígitos, com DDD) e CEP (8 dígitos) em formato válido, aceitos com
  ou sem máscara.
- **Normalização:** telefone e CEP são salvos apenas com dígitos, e a UF em
  maiúsculas.
- **Endereço salvo como enviado pelo front-end:** a API valida o formato, mas não
  consulta o CEP novamente no cadastro. Uma melhoria futura seria reconsultar o
  CEP no servidor para impedir endereços adulterados.

### Convenção de nomes
- **Código, banco de dados e rotas da API em inglês** (ex.: `Customer`,
  `ZipCode`, `GET /api/zipcodes/{zipCode}`). O CEP é representado por `ZipCode`
  em todas as camadas.
- **Textos exibidos ao usuário em português**: labels, placeholders e mensagens
  de erro usam o termo "CEP".
- **Contratos externos preservados**: a URL e os campos do serviço de CEP seguem
  o formato do provedor e são mapeados para os nomes internos em um único ponto.

### Front-end
- **React com TypeScript e Vite:** `frontend/src/main.tsx` inicializa a aplicação e
  `frontend/src/App.tsx` reúne as telas de cadastro e de listagem de clientes,
  além do fluxo de busca de endereço pelo CEP.
- **Serviços da API:** `frontend/src/services/customerService.ts` centraliza as
  chamadas relacionadas a clientes, incluindo o cadastro (`POST /api/customers`)
  e a listagem (`GET /api/customers`). A consulta de CEP é feita a partir da
  aplicação e encaminhada à API.
- **Estilos:** `frontend/src/App.css` define os estilos das telas e dos
  componentes; `frontend/src/index.css` contém as regras globais.
- **Proxy de desenvolvimento:** `frontend/vite.config.ts` encaminha as chamadas
  com o prefixo `/api` para `http://localhost:5237`, onde a API .NET roda. Por
  isso, mantenha a API em execução enquanto usa o front-end localmente.

<details>
<summary>Problemas ao rodar no Windows?</summary>

Se o `dotnet run` falhar com "Uma política de Controle de Aplicativo bloqueou
este arquivo", o **Controle Inteligente de Aplicativos** do Windows está
bloqueando código compilado sem assinatura. Alternativas: rodar a API no WSL2
ou desativar esse recurso em Configurações > Privacidade e segurança >
Segurança do Windows > Controle de aplicativo e navegador (isso reduz uma
camada de proteção do sistema).
</details>
