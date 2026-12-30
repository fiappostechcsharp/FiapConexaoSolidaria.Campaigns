# FiapConexaoSolidaria.Campaigns

API da plataforma Conexão Solidária: cadastro e login de usuários, gestão de campanhas e recebimento de doações.

Para subir o sistema inteiro, use o passo a passo do [Orchestration](https://github.com/fiappostechcsharp/FiapConexaoSolidaria.Orchestration).

## Endpoints

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/usuarios` | Público | Cadastra um doador |
| POST | `/api/usuarios/login` | Público | Devolve o token JWT |
| GET | `/api/campanhas` | GestorONG | Lista campanhas em qualquer status |
| GET | `/api/campanhas/{id}` | GestorONG | Consulta uma campanha |
| POST | `/api/campanhas` | GestorONG | Cria uma campanha |
| PUT | `/api/campanhas/{id}` | GestorONG | Edita uma campanha, inclusive o status |
| POST | `/api/doacoes` | Doador | Recebe a doação e publica o evento (responde 202) |
| GET | `/health` | Público | Saúde da API, do PostgreSQL e do broker |
| GET | `/health/live` | Público | Só o processo; usado no liveness do Kubernetes |

O Swagger fica em `/swagger`. Faça o login, clique em **Authorize** e cole o token.

## Como a doação funciona

A API valida a doação e publica o `DoacaoRecebidaEvent`. Ela **não** altera o total arrecadado: isso é feito pelo Worker, no [Donations](https://github.com/fiappostechcsharp/FiapConexaoSolidaria.Donations).

A API só responde 202 quando o broker confirma que recebeu o evento. No RabbitMQ, também exige que exista uma fila ligada ao evento. **Enquanto o Worker não tiver subido ao menos uma vez, a doação responde 503**, em vez de ser aceita e perdida.

O MassTransit identifica o evento por namespace e nome, então o Worker precisa consumir exatamente `FiapConexaoSolidaria.Contracts.DoacaoRecebidaEvent`. A cópia em `Contracts/` é provisória, até o pacote do Contracts existir.

## Rodar pela IDE

Suba a infraestrutura pelo Orchestration (`docker compose up -d`) e depois:

```bash
dotnet run --project FiapConexaoSolidaria.Campaigns
```

Abra <http://localhost:5080/swagger>. As migrations rodam na inicialização, e o gestor inicial é `gestor@conexaosolidaria.org` com a senha `Gestor123` (só em desenvolvimento).

## Configuração

No ambiente, troque `:` por `__` (por exemplo, `Jwt__SecretKey`).

| Chave | Descrição |
|---|---|
| `ConnectionStrings:Postgres` | Conexão com o PostgreSQL |
| `Jwt:SecretKey` | Chave que assina os tokens, com no mínimo 32 bytes |
| `Jwt:ExpiracaoMinutos` | Validade do token (padrão: 60) |
| `GestorInicial:Email`, `GestorInicial:Senha` | Gestor criado quando ainda não existe nenhum |
| `Mensageria:Transporte` | `RabbitMq` (local) ou `AmazonSqs` (AWS) |
| `Mensageria:RabbitMq:*` | `Host`, `Porta`, `VirtualHost`, `Usuario` e `Senha` |
| `Mensageria:AmazonSqs:Regiao` | Região do SNS/SQS; as credenciais vêm do papel do pod |

## Nova migration

```bash
dotnet ef migrations add NomeDaMudanca --project FiapConexaoSolidaria.Campaigns -o Dados/Migrations
```
