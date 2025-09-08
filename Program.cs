using ChatProject.Chats;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddSignalR();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Chat API"));
    app.MapOpenApi();
}

app.MapHub<PublicChat>("/publicChat");

app.UseHttpsRedirection();

app.Run();