using SupportChatBot.Components;
using SupportChatBot.Data;
using SupportChatBot.Data.Services;
using SupportChatBot.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddDbContextFactory<AppDbContext>(o => o.UseSqlite("Data Source=resolve2.db"));
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<UserSession>();
builder.Services.AddScoped<WorkspaceService>();
var app = builder.Build();
using (var scope = app.Services.CreateScope()) { using var db = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext(); db.Database.EnsureCreated(); DbSeeder.Seed(db); }
app.UseStaticFiles(); app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode(); app.Run();