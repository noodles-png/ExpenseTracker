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
    var errors = new List<string>();
    
    if (string.IsNullOrWhiteSpace(t.Description))
        errors.Add("Description is required");
    
    if (t.Amount <= 0)
        errors.Add("Amount must be greater than 0");
    
    if (t.Type != "income" && t.Type != "expense")
        errors.Add("Type is required");
    
    if (string.IsNullOrWhiteSpace(t.Category))
        errors.Add("Category is required");
    
    if (string.IsNullOrWhiteSpace(t.Date))
        errors.Add("Date is required");
    
    // Returns HTTP Status 400 with list of errors
    if (errors.Count > 0)
        return Results.BadRequest(new{ Errors = errors });
    
    db.Add(t);
    // 201 for Created, 200 for OK
    return Results.Created($"/api/transactions/{t.Id}", t);
});

// PUT - Edits transaction
app.MapPut("/api/transactions/{id}", (int id, Transaction t) =>
{
    var errors = new List<string>();
    
    if (string.IsNullOrWhiteSpace(t.Description))
        errors.Add("Description is required");
    
    if (t.Amount <= 0)
        errors.Add("Amount must be greater than 0");
    
    if (t.Type != "income" && t.Type != "expense")
        errors.Add("Type is required");
    
    if (string.IsNullOrWhiteSpace(t.Category))
        errors.Add("Category is required");
    
    if (string.IsNullOrWhiteSpace(t.Date))
        errors.Add("Date is required");
    
    if (errors.Count > 0)
        return Results.BadRequest(new{ Errors = errors });
    
    db.Update(id, t);
    return Results.NoContent();
});
    
// DELETE - Deletes transaction
          app.MapDelete("/api/transactions/{id}", (int id) =>
          {
              db.Delete(id);
              return Results.NoContent();
          });
          
app.Run();          