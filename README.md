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