using Task_Management_System.Repositories;
using Task_Management_System.Services;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.


builder.Services.AddSingleton<DbConnection>();

builder.Services.AddSingleton<DatabaseSetup>();


// Services

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();


builder.Services.AddScoped<ITaskService, TaskService>();

builder.Services.AddScoped<ITaskRepository, TaskRepository>();



// CORS for Frontend connection

builder.Services.AddCors();


// Controllers

builder.Services.AddControllers();


// Swagger

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();



var app = builder.Build();


// Configure HTTP request pipeline


if (app.Environment.IsDevelopment())
{

    app.UseSwagger();

    app.UseSwaggerUI();

}



app.UseHttpsRedirection();



// Allow Frontend access

app.UseCors(x =>
{
    x.AllowAnyOrigin()
     .AllowAnyMethod()
     .AllowAnyHeader();
});



app.UseAuthorization();



app.MapControllers();




// Create Database + Tables

using (var scope = app.Services.CreateScope())
{

    var database = scope.ServiceProvider
                        .GetRequiredService<DatabaseSetup>();


    database.CreateTables();

}



app.Run();