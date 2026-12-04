using SearchEngine.Business.Products;
using SearchEngine.Core.Common;
using SearchEngine.Core.Interfaces;
using SearchEngine.DataAccess.Loaders;
using SearchEngine.DataAccess.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

// Veri dosyası yolu, çalışma dizininden bağımsız olsun diye ContentRootPath'e göre çözülür.
var productsFilePath = Path.GetFullPath(Path.Combine(
    builder.Environment.ContentRootPath,
    builder.Configuration["Data:ProductsFilePath"]
        ?? throw new InvalidOperationException("Data:ProductsFilePath yapılandırması eksik.")));
var testQueriesFilePath = Path.GetFullPath(Path.Combine(
    builder.Environment.ContentRootPath,
    builder.Configuration["Data:TestQueriesFilePath"]
        ?? throw new InvalidOperationException("Data:TestQueriesFilePath yapılandırması eksik.")));
var experimentsDirectory = Path.GetFullPath(Path.Combine(
    builder.Environment.ContentRootPath,
    builder.Configuration["Data:ExperimentsDirectory"]
        ?? throw new InvalidOperationException("Data:ExperimentsDirectory yapılandırması eksik.")));

var ctrExperimentsDirectory = Path.GetFullPath(Path.Combine(
    builder.Environment.ContentRootPath,
    builder.Configuration["Data:CtrExperimentsDirectory"]
        ?? throw new InvalidOperationException("Data:CtrExperimentsDirectory yapılandırması eksik.")));

// Ürünler bellekte bir kez yüklenir; bu yüzden tüm servisler Singleton.
builder.Services.AddSingleton<JsonProductLoader>();
builder.Services.AddSingleton<IProductRepository>(sp =>
    new InMemoryProductRepository(sp.GetRequiredService<JsonProductLoader>(), productsFilePath));
builder.Services.AddSingleton<JsonTestQueryLoader>();
builder.Services.AddSingleton<ITestQueryRepository>(sp => new InMemoryTestQueryRepository(
    sp.GetRequiredService<JsonTestQueryLoader>(), testQueriesFilePath, sp.GetRequiredService<IProductRepository>()));
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddSingleton<ITextPreprocessor, SearchEngine.Business.Preprocessing.TextPreprocessor>();
builder.Services.AddSingleton<IZoneIndexService, SearchEngine.Business.Indexing.ZoneIndexService>();
builder.Services.AddSingleton<IWeightedZoneScorer, SearchEngine.Business.Ranking.WeightedZoneScorer>();
builder.Services.AddSingleton<IProductFilterService, SearchEngine.Business.Filtering.ProductFilterService>();
builder.Services.AddSingleton<ISearchService, SearchEngine.Business.Search.SearchService>();
builder.Services.AddSingleton<IPrecisionEvaluator, SearchEngine.Business.Analytics.PrecisionEvaluator>();
builder.Services.AddSingleton(ClickModelParameters.Default);
builder.Services.AddSingleton<IClickModel>(sp => new SearchEngine.Business.Analytics.PositionBasedClickModel(
    sp.GetRequiredService<ClickModelParameters>()));
builder.Services.AddSingleton<ICtrResultStore>(_ => new JsonCtrResultStore(ctrExperimentsDirectory));
builder.Services.AddSingleton<ICtrExperimentRunner>(sp => new SearchEngine.Business.Analytics.CtrExperimentRunner(
    sp.GetRequiredService<ISearchService>(), sp.GetRequiredService<ITestQueryRepository>(),
    sp.GetRequiredService<IProductRepository>(), sp.GetRequiredService<ITextPreprocessor>(),
    sp.GetRequiredService<IClickModel>(), sp.GetRequiredService<ClickModelParameters>(),
    warmupRuns: 5, measuredRunsPerQuery: 20));
builder.Services.AddSingleton<IPrecisionExperimentRunner, SearchEngine.Business.Analytics.PrecisionExperimentRunner>();
builder.Services.AddSingleton<IExperimentResultStore>(_ => new JsonExperimentResultStore(experimentsDirectory));
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerGen();

var app = builder.Build();
_ = app.Services.GetRequiredService<IZoneIndexService>();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
