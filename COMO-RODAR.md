# Spendlyra API — como rodar

API REST de controle financeiro pessoal. **C# / .NET · arquitetura em 3 camadas.**

Mini empresa da disciplina de Aplicações Web 2 — TI23.
Líder: Lucas Fernando Vasconcelos da Silva · Dev: Augusto Carneiro

---

## 1. O que precisa ter instalado

Só o **SDK do .NET 9** (ou superior):

- Download: https://dotnet.microsoft.com/download
- Conferir se já tem: `dotnet --version`

Nada de banco de dados — os dados ficam em memória.

## 2. Rodar

### Pelo VS Code (atalho rápido)

1. Clique com o **botão direito** no arquivo **`SpendlyraApi.csproj`**;
2. Selecione **Open in Integrated Terminal**;
3. No terminal que abrir, execute:

```bash
dotnet run
```

### Pelo terminal manualmente

Dentro desta pasta:

```bash
dotnet run
```

Sobe em **http://localhost:5199** — a porta está fixada no
`Properties/launchSettings.json`, então vale também se você rodar pelo botão de
play do Visual Studio.

Na primeira vez ele baixa as dependências e compila; depois sobe em segundos.

Para parar: **Ctrl + C**.

## 3. Ver funcionando

Abra **http://localhost:5199** no navegador. Tem duas telas:

| Tela | O que mostra |
|---|---|
| **Painel** | saldo de cada conta, as barras de orçamento do mês e os últimos lançamentos |
| **Lançamentos** | CRUD de lançamentos: criar, editar e excluir |
| **Cadastros** | CRUD de contas e categorias, com o saldo atual de cada conta |

As telas não têm lógica nenhuma — elas só chamam a API, a mesma que o `curl`
chama. Dá para abrir o **F12 → Network** e ver cada requisição saindo.

Para conferir a API direto:

```bash
curl http://localhost:5199/accounts
```

```json
[{"id":1,"name":"Carteira","initialBalance":200.00},
 {"id":2,"name":"Banco Inter","initialBalance":1200.00}]
```

## 3.1. O banco de dados

É um arquivo só: **`spendlyra.db`**, SQLite, criado automaticamente na primeira
execução, aqui mesmo na pasta. Não precisa instalar servidor nem configurar senha.

- As tabelas são criadas com `CREATE TABLE IF NOT EXISTS`, então rodar de novo não
  apaga nada.
- Os dados de exemplo entram **só se o banco estiver vazio** — reiniciar não
  duplica.
- **O que você criar fica salvo**: feche o programa, abra de novo, está lá.

> Para começar do zero: pare a aplicação, apague o `spendlyra.db` e rode de novo.

### Trocar o banco pela lista em memória

No `Program.cs` existe um bloco comentado. Troque qual dos dois está ativo e a
aplicação passa a guardar tudo em memória, sem banco. **Nenhum outro arquivo
muda** — é para isso que servem as interfaces.

## 4. Os endpoints

### Contas

| Método | Rota | O que faz |
|---|---|---|
| GET | `/accounts` | lista as contas |
| GET | `/accounts/{id}` | uma conta |
| GET | `/accounts/{id}/balance` | **saldo atual (calculado)** |
| POST | `/accounts` | cria uma conta |
| PUT | `/accounts/{id}` | altera uma conta |
| DELETE | `/accounts/{id}` | remove |

### Categorias

| Método | Rota | O que faz |
|---|---|---|
| GET | `/categories` | lista as categorias |
| GET | `/categories/{id}` | uma categoria |
| GET | `/categories/{id}/budget/{ano}/{mes}` | **quanto do orçamento já foi usado** |
| POST | `/categories` | cria uma categoria |
| PUT | `/categories/{id}` | altera uma categoria |
| DELETE | `/categories/{id}` | remove |

### Lançamentos

| Método | Rota | O que faz |
|---|---|---|
| GET | `/transactions` | lista os lançamentos |
| GET | `/transactions/{id}` | um lançamento |
| POST | `/transactions` | cria um lançamento |
| PUT | `/transactions/{id}` | altera um lançamento |
| DELETE | `/transactions/{id}` | remove |

## 5. Criando um lançamento

```bash
curl -X POST http://localhost:5199/transactions \
  -H "Content-Type: application/json" \
  -d '{"description":"Farmacia","amount":89.90,"type":2,"categoryId":3,"accountId":2}'
```

`type` é o enum: **1 = Income** (receita), **2 = Expense** (despesa).

Se não mandar `date`, assume hoje.

**Respostas possíveis:**

| Código | Quando |
|---|---|
| 200 | alterado com sucesso (PUT) ou consulta bem-sucedida (GET) |
| 201 | criado — vem no header `Location` o endereço do novo recurso |
| 400 | regra de negócio violada (ver abaixo) |
| 404 | id não encontrado |
| 204 | removido com sucesso |

**O que dá 400:**

- `amount` zerado ou negativo
- `description` vazia ou só com espaços
- `type` diferente de 1 ou 2 — inclusive **quando o campo não é enviado**
- `categoryId` ou `accountId` que não existem
- nome vazio ao criar conta ou categoria, ou orçamento negativo
- mês fora de 1–12 ou ano fora de 2000–2100 na consulta de orçamento
- **apagar uma categoria ou conta que ainda tem lançamentos** — a API recusa com
  o motivo, para não deixar lançamento apontando para o nada

> No PUT o `Id` **não** é alterado: ele identifica o registro. Mandar um id
> diferente no corpo não muda nada — vale o da URL.

## 6. Testando tudo de uma vez

O arquivo **`SpendlyraApi.http`** tem todas as chamadas prontas, incluindo os casos
de erro. Abra no VS Code (extensão *REST Client*) ou no Visual Studio e clique em
**Send Request** acima de cada uma.

---

## A organização do código

```
SpendlyraApi/
├── Program.cs                 liga as interfaces às implementações (injeção de dependência)
├── wwwroot/                   as duas telas (HTML, CSS e JS puro)
├── Controllers/               recebe HTTP e devolve a resposta — nenhuma regra aqui
├── Services/                  as regras de negócio — não sabe o que é HTTP nem banco
└── Repositories/
    ├── Models/                as entidades
    ├── Database.cs            cria o arquivo do banco e as tabelas
    ├── *Repository.cs         guarda numa lista em memória
    └── *SqliteRepository.cs   guarda no banco — mesma interface
```

Cada camada depende da **interface** da camada de baixo, nunca da classe concreta.
É por isso que trocar a lista em memória por um banco de dados mexe só nos
`*Repository.cs` — nada acima precisa mudar.

Cada camada depende da **interface** da camada de baixo. É por isso que existem
duas implementações de repositório — lista e SQLite — e trocar entre elas é uma
linha no `Program.cs`, sem tocar em Service nem Controller.

## Detalhe do saldo

`AccountModel` guarda **`InitialBalance`**, não o saldo atual. O saldo é calculado
a cada chamada:

```
saldo = InitialBalance + todas as receitas - todas as despesas
```

Dá para comprovar: olhe `/accounts/2/balance`, apague um lançamento daquela conta
com `DELETE /transactions/{id}`, e consulte o saldo de novo — ele muda sozinho,
sem ninguém atualizar campo nenhum.