# Estoque de loja

Trabalho prático individual de Desenvolvimento em C# e .NET Core (UNIPAM).

**Integrante:** HENRIQUE SILVA AMORIM/LUIS FELIPE SOUZA DE CARVALHO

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

Com a aplicação em execução, abra [Categorias](http://localhost:5080/Categorias). Se a lista estiver vazia, cadastre **Papelaria** com estoque mínimo **5**. Copie o número da coluna **ID** da categoria que deseja usar.

1. No Postman Desktop, clique em **Import** e selecione o arquivo [EstoqueLoja.postman_collection.json](EstoqueLoja.postman_collection.json) da raiz do projeto.
2. Em **Collections**, clique em **Estoque de loja** e abra **Variables**. Preencha `categoriaId` com o número copiado da tela e salve. Deixe `produtoId` vazio. A coleção preenche esse campo com o ID que a API devolver ao cadastrar a caneta.
3. Abra as requisições numeradas, na ordem abaixo, e clique em **Send** em cada uma. Confira o status ao lado da resposta.

| Passo | Requisição | O que conferir |
| --- | --- | --- |
| 1 | Listar produtos · GET | **200 OK**. Em um banco novo, a lista vazia `[]` é esperada. |
| 2 | Cadastrar caneta · POST | **201 Created**. A resposta contém o ID da caneta e o nome da categoria selecionada. |
| 3 | Consultar caneta · GET por ID | **200 OK** com os dados da caneta criada no passo 2. |
| 4 | Alterar quantidade · PUT | **200 OK** com `quantidade` igual a `20`. |
| 5 | Recusar quantidade negativa · POST | **400 Bad Request** com a mensagem de validação. |
| 6 | Excluir caneta · DELETE | **204 No Content** e resposta vazia. |
| 7 | Conferir exclusão · GET por ID | **404 Not Found**, pois a caneta foi excluída no passo anterior. |

### Exemplos para envio manual

Para montar as requisições manualmente, selecione **Body → raw → JSON**. Os exemplos abaixo usam uma categoria de ID `1`. Troque o valor de `categoriaId` pelo número que você copiou em **Categorias**.

**POST** `http://localhost:5080/api/produtos`

```json
{ "nome": "Caneta de teste", "preco": 2.50, "quantidade": 12, "categoriaId": 1 }
```

**PUT** — copie a URL do cabeçalho `Location` da resposta do POST. Ela já termina com o ID do produto criado.

```json
{ "nome": "Caneta de teste", "preco": 2.50, "quantidade": 20, "categoriaId": 1 }
```
