using Microsoft.EntityFrameworkCore;
using RepoPattern;

var builder = WebApplication.CreateBuilder(args);





// "Program.cs" create obj of all needed classes => "EmployeeController" create requested of methods from "IEmployeeRepository" interface => "IEmployeeRepository" interface methods implemented in "EmployeeRepository" class =>
//"EmployeeRepository" class use "AppDbContext" class to interact with the database and return data as needed.


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // here we tell the app to use sql server and get the connection string from appsetting.json file

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>(); //builder.services it work to tell the app which object you should created
                                                                       // AddScoped<> evey request has own object request came object created request completed obj deleted
                                                                       //<IEmployeeRepository, EmployeeRepository> when some one called interfcae method so mapping dircet send it him ot that 
                                                                       // interface method body means in over case EmployeeRepository
                                                                       // simple lang we mapping the code when interface called it automaticaly send user to has class




builder.Services.AddControllers();


// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
