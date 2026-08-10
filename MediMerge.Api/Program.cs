using MediMerge.Api.Extensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiLayer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseCors(ApiServiceCollectionExtensions.LocalDevCorsPolicy);
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
