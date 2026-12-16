using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SupportChatBot.Data.Entities;
namespace SupportChatBot.Data.Services;
public class WorkspaceService(IDbContextFactory<AppDbContext> factory,UserSession session){
 readonly PasswordHasher<User> hasher=new();
 public async Task<string> Login(string name,string password,bool register){await using var db=await factory.CreateDbContextAsync();name=name.Trim();if(name.Length<3||password.Length<8)return "Имя от 3 символов, пароль от 8.";var u=await db.Users.FirstOrDefaultAsync(x=>x.Name==name);if(register){if(u!=null)return "Имя занято";u=new User{Name=name,Role="User"};u.PasswordHash=hasher.HashPassword(u,password);db.Users.Add(u);await db.SaveChangesAsync();}else if(u==null||hasher.VerifyHashedPassword(u,u.PasswordHash,password)==PasswordVerificationResult.Failed)return "Неверное имя или пароль";session.Id=u.Id;session.Name=u.Name;session.Role=u.Role;session.Avatar=u.Avatar;return "";}
 public async Task Avatar(string avatar){await using var db=await factory.CreateDbContextAsync();var u=await db.Users.FindAsync(session.Id);if(u!=null){u.Avatar=avatar;session.Avatar=avatar;await db.SaveChangesAsync();}}
 public async Task<List<Ticket>> Tickets(){await using var db=await factory.CreateDbContextAsync();return await db.Tickets.Where(t=>session.IsAdmin||t.UserId==session.Id).OrderByDescending(t=>t.Id).ToListAsync();}
 public async Task Create(string subject,string details,Priority priority){if(session.Id==0||string.IsNullOrWhiteSpace(subject))return;await using var db=await factory.CreateDbContextAsync();db.Tickets.Add(new Ticket{UserId=session.Id,Subject=subject,Details=details,Priority=priority});await db.SaveChangesAsync();}
 public async Task Update(Ticket ticket){if(!session.IsAdmin)return;await using var db=await factory.CreateDbContextAsync();var t=await db.Tickets.FindAsync(ticket.Id);if(t==null)return;t.Status=ticket.Status;t.Resolution=ticket.Resolution;t.Priority=ticket.Priority;await db.SaveChangesAsync();}
 public async Task<List<User>> Users(){if(!session.IsAdmin)return new();await using var db=await factory.CreateDbContextAsync();return await db.Users.ToListAsync();}
 public async Task ChangeRole(int id,string role){if(!session.IsAdmin||id==session.Id||role is not ("User" or "Admin"))return;await using var db=await factory.CreateDbContextAsync();var u=await db.Users.FindAsync(id);if(u!=null){u.Role=role;await db.SaveChangesAsync();}}
}
