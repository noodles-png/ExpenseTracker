using ExpenseTracker;
using ExpenseTracker.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

// Initializes the database
var db = new Database();
db.Init();

// Creates a summary (total income, total expenses and balance)
app.MapGet("/api/transactions/summary", () => db.GetSummary());

// Filters transactions by Category/Type 
app.MapGet("/api/transactions/categories", () => db.GetByCategory());

// GET - calls db.GetAll if GET is used on the URL; "() =>" = Lambda without param
app.MapGet("/api/transactions", () => db.GetAll());

// POST - Creates new transactions
app.MapPost("/api/transactions", (Transaction t) =>
{
    db.Add(t);
    // 201 for Created, 200 for OK
    return Results.Created($"/api/transactions/{t.Id}", t);
});

// DELETE - Deletes transaction
app.MapDelete("/api/transactions/{id}", (int id) =>
{
    db.Delete(id);
    return Results.NoContent();
});

// PUT - Edits transaction
app.MapPut("/api/transactions/{id}", (int id, Transaction t) =>
{
    db.Update(id, t);
    return Results.NoContent();
});
    
app.Run();