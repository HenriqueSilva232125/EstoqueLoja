# Estoque de loja

Trabalho prático individual de Desenvolvimento em C# e .NET Core (UNIPAM).

**Integrante:** HENRIQUE SILVA AMORIM

Uma categoria agrupa vários produtos. Cada produto pertence a uma categoria e tem preço e quantidade disponível. O estoque mínimo da categoria serve de referência para destacar produtos que precisam de reposição.

## Executar localmente

Instale o SDK .NET 10 e tenha uma instância do PostgreSQL em execução. Abra o terminal na pasta que contém `EstoqueLoja.sln`. A conexão de exemplo em `Estoque.Web/appsettings.json` usa o servidor local na porta 5432, banco `trabalho_dotnet` e usuário e senha de desenvolvimento `postgres`. O usuário precisa ter permissão para criar o banco ou acesso a um banco já criado.

Para usar outra conexão, defina a variável de ambiente `ConnectionStrings__Estoque` no terminal antes de executar os comandos. Evite salvar credenciais pessoais no repositório.

```sh
dotnet restore
dotnet tool restore
dotnet ef database update --project Estoque.Data --startup-project Estoque.Web
dotnet run --project Estoque.Web --urls http://localhost:5080
```

Abra [a lista de categorias](http://localhost:5080/Categorias), cadastre **Papelaria** com estoque mínimo **5** e anote o ID exibido. Em **Produtos**, cadastre um caderno com quantidade **3** e selecione Papelaria. A listagem mostra a categoria e a indicação **Abaixo do mínimo**. Edite a quantidade para **8** para simular uma reposição. A indicação passa a **Em dia**.

## Organização do código

| Projeto | Responsabilidade |
| --- | --- |
| Estoque.Domain | Entidades Categoria e Produto, contrato do repositório e exceções. |
| Estoque.Data | Contexto EF Core, mapeamento 1:N, migrations PostgreSQL e repositório. A listagem carrega a categoria com `Include`. |
| Estoque.Application | Serviço compartilhado pela interface web e pela API. Valida os dados antes de gravar. |
| Estoque.Web | Telas Razor de categorias e produtos, formulários com Tag Helpers e controlador REST. |

### Regras para demonstrar

- Tente excluir Papelaria enquanto o caderno estiver vinculado. O serviço bloqueia a exclusão e a tela explica como prosseguir.
- Tente salvar um produto com preço zero ou quantidade negativa. A operação é recusada. O preço deve ser positivo e ter no máximo duas casas decimais.
- O estoque mínimo da categoria deve ser zero ou maior. Transferir um produto para outra categoria atualiza a referência usada para o aviso de reposição.

## Testar a API no Postman

Use `http://localhost:5080` como endereço base. Para POST e PUT, selecione **Body → raw → JSON**. Substitua `categoriaId` pelo ID de uma categoria existente. Use o ID devolvido pelo POST nas chamadas seguintes.

| Método | Caminho | Resultado esperado |
| --- | --- | --- |
| GET | `/api/produtos` | 200 e uma lista JSON |
| GET | `/api/produtos/{id}` | 200 com o produto ou 404 |
| POST | `/api/produtos` | 201 com o produto e cabeçalho Location |
| PUT | `/api/produtos/{id}` | 200 com o produto atualizado ou 404 |
| DELETE | `/api/produtos/{id}` | 204 sem corpo ou 404 |

**POST** `/api/produtos`

```json
{ "nome": "Caneta azul", "preco": 2.50, "quantidade": 12, "categoriaId": 1 }
```

**PUT** `/api/produtos/{id}`

```json
{ "nome": "Caneta azul", "preco": 2.75, "quantidade": 20, "categoriaId": 1 }
```

Para verificar o tratamento de erros, repita o POST com quantidade `-1`. A resposta deve ser 400 com a mensagem de validação. Após excluir um produto, consulte o mesmo ID para obter 404.
