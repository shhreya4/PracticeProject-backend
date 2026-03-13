using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using PracticeProject.Data;
using PracticeProject.Services;

//Set Up Manager of the project.
var builder = WebApplication.CreateBuilder(args);

// Add MVC Controller and services to the container.
builder.Services.AddControllers();

// Swagger services
//builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEmployeeService, EmployeeService>();

//Connecting frontend and backend
builder.Services.AddCors(options =>
{
    options.AddPolicy("Allow Frontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});



var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseCors("Allow Frontend");
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");

        options.RoutePrefix = string.Empty;
    });


}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();