using BoooksAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
string sqlcn = builder.Configuration.GetConnectionString("sqlDB");

builder.Services.AddDbContext<BookDBContext>((options) =>
{
    options.UseSqlServer(sqlcn);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/Books", async (BookDBContext dBContext) =>
{

    var books = await dBContext.Books.ToListAsync();
     foreach(var book in books)
    {
        book.Price -= 5;
    };
    return books;
})
.WithName("GetBooks")
.WithOpenApi();


app.MapGet("/Books/{Id}", async (BookDBContext dBContext, int Id) =>
{

    var book = await dBContext.Books.Where(O => O.Id == Id).FirstOrDefaultAsync();
    book.Price -= 5;
    return book;
})
.WithName("GetBookById")
.WithOpenApi();

app.MapPost("/Books", async (CreateBookRequest bookRequest, BookDBContext dBContext) =>
{
    Book  newBook = new Book() { 
                                    Name= bookRequest.Name,
                                    Author= bookRequest.Author,
                                    Price= bookRequest.Price,
                                    Publication= bookRequest.Publication
    };
    
    dBContext.Books.Add(newBook);
    await dBContext.SaveChangesAsync();
    return Results.Created($"Books/{newBook.Id}", newBook);
})
.WithName("CreateBook")
.WithOpenApi();
 
var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<BookDBContext>();
//dbContext.Database.EnsureCreated();
 
app.Run();

public record CreateBookRequest(string Name, string Author, int Price, string Publication);