# Teste Técnico – Havan Labs

Cadastro de clientes com preenchimento automático de endereço a partir do CEP.
Web API em .NET + SPA em React, com banco SQLite.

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

## Serviço de CEP
TODO

## Decisões de projeto

### Convenção de nomes
- **Código, banco de dados e rotas da API em inglês**: classes, propriedades,
  variáveis, tabelas, colunas e endpoints (ex.: `Customer`, `ZipCode`,
  `GET /api/zipcodes/{zipCode}`). O CEP é representado por `ZipCode` em todas
  as camadas.
- **Textos exibidos ao usuário em português**: labels, placeholders e mensagens
  de erro da interface usam o termo "CEP".
- **Contratos externos preservados**: a URL e os campos do serviço de CEP
  seguem o formato do provedor, e são mapeados para os nomes internos em um
  único ponto (o DTO de resposta).

Motivo: manter um idioma único no código evita mistura de línguas (por
exemplo, `GetClientePorCep`) e segue o padrão da própria plataforma .NET, cujas
APIs e bibliotecas são em inglês.

TODO

<details>
<summary>Problemas ao rodar no Windows?</summary>

Se o `dotnet run` falhar com "Uma política de Controle de Aplicativo bloqueou
este arquivo", o **Controle Inteligente de Aplicativos** do Windows está
bloqueando código compilado sem assinatura. Alternativas: rodar a API no WSL2
ou desativar esse recurso em Configurações > Privacidade e segurança >
Segurança do Windows > Controle de aplicativo e navegador (isso reduz uma
camada de proteção do sistema).
</details>