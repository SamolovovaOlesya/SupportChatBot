namespace SupportChatBot.Data.Entities;
public abstract class BaseEntity { public int Id { get; set; } }
public class User : BaseEntity { public string Name { get; set; } = ""; public string PasswordHash { get; set; } = ""; public string Role { get; set; } = "User"; public string Avatar { get; set; } = "✳"; }
public class KnowledgeEntry : BaseEntity { public string Question { get; set; } = ""; public string Answer { get; set; } = ""; public string Category { get; set; } = ""; public string Keywords { get; set; } = ""; }
public class SupportRequest : BaseEntity { public int UserId { get; set; } public User? User { get; set; } public string Question { get; set; } = ""; public string Answer { get; set; } = ""; public string Category { get; set; } = ""; public DateTime Created { get; set; } = DateTime.Now; public bool Matched { get; set; } public bool? Helpful { get; set; } }

public enum TicketStatus { New, InProgress, Resolved, Closed }
public enum Priority { Low, Normal, High }
public class Ticket : BaseEntity { public int UserId {get;set;} public string Subject {get;set;}=""; public string Details {get;set;}=""; public string Resolution {get;set;}=""; public TicketStatus Status {get;set;} public Priority Priority {get;set;}=Priority.Normal; public DateTime Created {get;set;}=DateTime.Now; }
