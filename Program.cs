using LojaAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CONFIGURAÇÃO DOS SERVIÇOS (A PLANTA)
// ==========================================

// Adiciona suporte a Controllers (os Balconistas)
builder.Services.AddControllers();

// Adiciona o Swagger (O Catálogo/Documentação)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CONFIGURAÇÃO DO BANCO DE DADOS (Injeção de Dependência)
// ⚠️ IMPORTANTE: Troque '1234' pela SUA senha do MySQL
var connectionString = "server=localhost;database=LojaProjeto1;user=root;password=root";

// Avisamos ao sistema que usaremos MySQL versão 8
builder.Services.AddDbContext<LojaContext>(options => 
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// ==========================================
// 2. CONFIGURAÇÃO DO REQUEST (O FLUXO)
// ==========================================

// Ativa o Swagger se estivermos desenvolvendo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Mapeia os Controllers para que as rotas funcionem
app.MapControllers();

app.Run();