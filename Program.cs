using Microsoft.AspNetCore.DataProtection;
using MoonTodo;
using MoonTodo.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<BoardStore>();
builder.Services.AddSingleton<ThemeStore>();
if (builder.Configuration["MOON_TODO_KEYS"] is { Length: > 0 } keyPath)
    builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keyPath));
else if (builder.Environment.IsDevelopment())
    builder.Services.AddDataProtection().PersistKeysToFileSystem(
        new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (!app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("UseHttpsRedirection"))
    app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapGet("/board-image/{id:guid}", (Guid id, BoardStore store, HttpContext context) =>
{
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    return store.Find(id)?.Image is { } image
        ? Results.File(image.Bytes, image.ContentType)
        : Results.NotFound();
});
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
