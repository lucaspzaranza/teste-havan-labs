# Teste Técnico – Havan Labs

## Pré-requisitos
- .NET SDK 10 (https://dotnet.microsoft.com/download)
- Node.js (versão LTS)

## Como rodar

### 1. API
```
cd api
dotnet run
```
Confira no terminal a linha `Now listening on: http://localhost:5237`.

### 2. Front-end (em outro terminal)
```
cd frontend
npm install
npm run dev
```
Aplicação em http://localhost:5173

## Solução de problemas

### Windows: "Uma política de Controle de Aplicativo bloqueou este arquivo"
Em máquinas com o **Controle Inteligente de Aplicativos** (Smart App Control)
ativado, o Windows pode bloquear a execução da API, porque o código compilado
localmente não tem assinatura digital. O erro aparece ao rodar `dotnet run`.

Alternativas:
- **Rodar a API dentro do WSL2** (Linux), onde o bloqueio não se aplica.
- **Desativar o Controle Inteligente de Aplicativos**, em Configurações >
  Privacidade e segurança > Segurança do Windows > Controle de aplicativo e
  navegador. Isso reduz uma camada de proteção do sistema; avalie se faz
  sentido na sua máquina.