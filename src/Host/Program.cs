using Application.Configuration;
using Application.Interfaces;
using Application.Services;
using Application.UseCases;
using Infrastructure;
using Microsoft.Extensions.Configuration;

if (args.Length == 0)
    throw new ArgumentException("caminho do arquivo JSON nao informado. Uso: dotnet run --project src/Host/Host.csproj <caminho-do-arquivo.json>", nameof(args));

string inputPath = args[0];

IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
    .Build();

BatchProcessingOptions batchProcessingOptions = configuration
    .GetSection("BatchProcessing")
    .Get<BatchProcessingOptions>()
        ?? new BatchProcessingOptions();

IFileReader fileReader = new FileReader();
IFileWriter fileWriter = new FileWriter();
var consolidatedResumeService = new ConsolidatedResumeService(fileWriter);

var useCase = new ProcessInvoiceBatchUseCase(fileReader, consolidatedResumeService, batchProcessingOptions);

await useCase.ExecuteAsync(inputPath);
