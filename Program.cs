using SpendlyraApi.Repositories;
using SpendlyraApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers e Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Repositórios em memória (comentado para demonstração da troca de camada)
// builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
// builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
// builder.Services.AddScoped<IAccountRepository, AccountRepository>();

// 3. Repositórios SQLite (arquivo spendlyra.db)
builder.Services.AddScoped<ITransactionRepository, TransactionSqliteRepository>();
builder.Services.AddScoped<ICategoryRepository, CategorySqliteRepository>();
builder.Services.AddScoped<IAccountRepository, AccountSqliteRepository>();

// 4. Serviços (regras de negócio)
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAccountService, AccountService>();

var app = builder.Build();

// Cria o banco e as tabelas caso ainda não existam
Database.Create();

// 5. Interface visual do Swagger (/swagger)
app.UseSwagger();
app.UseSwaggerUI();

// 6. Telas HTML/CSS/JS da pasta wwwroot (/)
app.UseDefaultFiles();
app.UseStaticFiles();

// 7. Rotas dos Controllers
app.MapControllers();

Console.WriteLine("Plataforma: http://localhost:5199");
Console.WriteLine("Swagger UI: http://localhost:5199/swagger");

app.Run();