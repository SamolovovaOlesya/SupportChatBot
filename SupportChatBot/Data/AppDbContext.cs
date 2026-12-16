using Microsoft.EntityFrameworkCore;
using SupportChatBot.Data.Entities;
namespace SupportChatBot.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) { public DbSet<Ticket> Tickets => Set<Ticket>(); public DbSet<User> Users => Set<User>(); public DbSet<KnowledgeEntry> Knowledge => Set<KnowledgeEntry>(); public DbSet<SupportRequest> Requests => Set<SupportRequest>(); }
