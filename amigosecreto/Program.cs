using amigosecreto.Endpoints;
using amigosecreto.Extensions;
using amigosecreto.Mappers.User;
using amigosecreto.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddAutoMapper(cfg => { }, typeof(UserProfile));
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
        c.RoutePrefix = string.Empty; // Swagger na raiz
    });
}
if (app.Environment.IsProduction())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.MapUserEndpoints();
app.MapGiftsEndpoints();
app.MapGroupsEndpoints();
app.MapGroupMembersEndpoint();
app.MapDrawsEndpoints();
app.Run();
