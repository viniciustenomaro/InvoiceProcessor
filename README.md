# InvoiceProcessor

Aplicação de console que lê um arquivo JSON contendo um lote de documentos fiscais, valida cada documento e gera um arquivo de resumo consolidado com o resultado do processamento.

## Documentos aceitos

Esta aplicação aceita atualmente documentos do(s) tipo(s):
- NFE

## Estrutura do projeto

```
src/
  Domain/          modelos, validações (FluentValidation) e regras de duplicidade
  Application/      caso de uso, serviço de geração do resumo e configuração
  Infrastructure/   leitura/escrita de arquivo em disco
  Host/             ponto de entrada (executável) e appsettings.json
tests/
  Domain.Tests/       testes de unidade das validações (xUnit)
  Application.Tests/  testes de unidade do fluxo de processamento (xUnit + Moq)
```

O projeto executável é `src/Host`. `Infrastructure` referencia `Application`, e `Host` referencia ambos — por isso é ele quem monta e executa a aplicação.

## Pré-requisitos

- .NET SDK 9.0

## Como executar

O caminho do arquivo JSON de entrada é um argumento obrigatório.

```bash
dotnet run --project src/Host -- <caminho-do-arquivo.json>
```

Exemplo, usando o arquivo de exemplo na raiz do repositório:

```bash
dotnet run --project src/Host -- expected_input.json
```

Se nenhum argumento for informado, a aplicação lança `ArgumentException` com a mensagem de uso:

```
caminho do arquivo JSON nao informado. Uso: dotnet run --project src/Host/Host.csproj <caminho-do-arquivo.json>
```

### Pelo VS Code

O repositório já inclui `.vscode/tasks.json` e `.vscode/launch.json`. Basta abrir a aba "Run and Debug" e selecionar **InvoiceProcessor: Debug** (F5) — a build roda automaticamente antes (`preLaunchTask`). Por padrão essa configuração executa contra `expected_input.json`; para testar outro arquivo, altere o `args` em `launch.json`.

## Configuração

O tamanho máximo de documentos processados por batch é configurável em [src/Host/appsettings.json](src/Host/appsettings.json):

```json
{
  "BatchProcessing": {
    "MaxBatchSize": 20
  }
}
```

A duplicidade (mesmo `tipo` + `cnpjEmitente` + `serie` + `numero`) é sempre verificada sobre o lote completo, independentemente de como os documentos são divididos em batches de processamento.

## Resultado esperado

Ao final da execução, um arquivo é gravado em:

```
output/consolidated_resume_ddMMyyyyHHmmss.json
```

`output/` é criado na pasta a partir de onde o comando foi executado (`cwd`) — na raiz do repositório, se você rodar os comandos acima a partir dela.

### Processamento concluído

```json
{
  "loteId": "LOTE-001",
  "totalDocumentos": 2,
  "validos": 1,
  "invalidos": 1,
  "documentos": [
    { "id": "DOC-001", "status": "VALIDO", "erros": [] },
    {
      "id": "DOC-002",
      "status": "INVALIDO",
      "erros": [
        "numero nao informado",
        "valor deve ser maior que zero",
        "cnpjEmitente invalido",
        "cnpjDestinatario invalido"
      ]
    }
  ]
}
```

Documentos duplicados no lote (mesma chave `tipo`+`cnpjEmitente`+`serie`+`numero`) recebem status `INVALIDO` com o erro `"documento duplicado no lote"`.

### Falha antes de processar o lote

Quando o arquivo não existe, está vazio, tem JSON inválido, ou qualquer outra exceção ocorre antes da validação dos documentos, o arquivo consolidado é gerado só com a identificação do arquivo e a mensagem de erro:

```json
{
  "arquivo": "caminho/informado.json",
  "erro": "arquivo nao encontrado: caminho/informado.json"
}
```

## Testes

```bash
dotnet test
```

Executa os testes de unidade de `tests/Domain.Tests` (validações) e `tests/Application.Tests` (caso de uso e serviço de resumo consolidado, com dependências de I/O mockadas via Moq).
