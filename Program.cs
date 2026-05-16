using Inventory.Data;
using Inventory.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer(); // this code is for adding the endpoints to the swagger documentation, it is used to show the available endpoints in the swagger UI and also to allow the user to test the endpoints from the swagger UI
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
