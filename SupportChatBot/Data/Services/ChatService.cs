using Microsoft.EntityFrameworkCore;
using SupportChatBot.Data.Entities;
using SupportChatBot.Data.Interfaces;
namespace SupportChatBot.Data.Services;
public class UserSession { public string Name { get; set; } = "Гость"; public int Id {get;set;} public string Role {get;set;}="User"; public string Avatar {get;set;}="✳"; public bool Dark {get;set;} public bool IsAdmin => Role=="Admin" && Id>0; public void Logout(){Id=0;Name="Гость";Role="User";Avatar="✳";} }
public interface IRequestMatcher { int Score(string question, KnowledgeEntry entry); }
public class KeywordMatcher : IRequestMatcher { public int Score(string question,KnowledgeEntry entry) { var q=question.ToLowerInvariant().Trim(); if(q==entry.Question.ToLowerInvariant().Trim()) return 1000; return entry.Keywords.ToLowerInvariant().Split(' ',StringSplitOptions.RemoveEmptyEntries).Count(k=>q.Contains(k)); } }
public class ChatService(IDbContextFactory<AppDbContext> factory, UserSession session) : IChatService {
private readonly IRequestMatcher matcher = new FuzzyMatcher();
public async Task<SupportRequest> Ask(string name,string question) { await using var db=await factory.CreateDbContextAsync(); if(session.Id==0) throw new InvalidOperationException("Войдите в аккаунт"); var user=await db.Users.FindAsync(session.Id); if(user==null){user=new User{Name=name};db.Users.Add(user);} var entries=await db.Knowledge.ToListAsync(); var best=entries.Select(e=>new {Entry=e,Score=matcher.Score(question,e)}).OrderByDescending(x=>x.Score).FirstOrDefault(); var found=best!=null && best.Score>0; var r=new SupportRequest{User=user,Question=question,Matched=found,Answer=found?best!.Entry.Answer:"Пока не знаю ответа. Запрос сохранён: его можно разобрать и добавить решение в базу знаний.",Category=found?best!.Entry.Category:"Без категории"}; db.Requests.Add(r); await db.SaveChangesAsync(); return r; }
public async Task Feedback(int id,bool helpful){await using var db=await factory.CreateDbContextAsync(); var r=await db.Requests.FindAsync(id); if(r!=null && r.UserId==session.Id){r.Helpful=helpful;await db.SaveChangesAsync();}}
public async Task Learn(string question,string answer,string category,string keywords){await using var db=await factory.CreateDbContextAsync(); if(!session.IsAdmin) throw new UnauthorizedAccessException(); var q=question.Trim(); var e=await db.Knowledge.FirstOrDefaultAsync(x=>x.Question==q); if(e==null){e=new KnowledgeEntry{Question=q};db.Knowledge.Add(e);} e.Answer=answer.Trim();e.Category=category.Trim();e.Keywords=keywords.Trim();await db.SaveChangesAsync();}
public async Task<List<SupportRequest>> History(){await using var db=await factory.CreateDbContextAsync();return await db.Requests.Where(x=>session.IsAdmin || x.UserId==session.Id).Include(x=>x.User).OrderByDescending(x=>x.Id).ToListAsync();}
public async Task<List<KnowledgeEntry>> Knowledge(){await using var db=await factory.CreateDbContextAsync();return await db.Knowledge.OrderBy(x=>x.Category).ToListAsync();}
}
public class FuzzyMatcher : IRequestMatcher {
 public int Score(string question, KnowledgeEntry entry){var exact=new KeywordMatcher().Score(question,entry); if(exact>0)return exact*10; var words=question.ToLowerInvariant().Split(' ',StringSplitOptions.RemoveEmptyEntries); return entry.Keywords.ToLowerInvariant().Split(' ',StringSplitOptions.RemoveEmptyEntries).Count(k=>k.Length>=4 && words.Any(w=>Distance(w,k)<=1));}
 static int Distance(string a,string b){var d=new int[a.Length+1,b.Length+1];for(int i=0;i<=a.Length;i++)d[i,0]=i;for(int j=0;j<=b.Length;j++)d[0,j]=j;for(int i=1;i<=a.Length;i++)for(int j=1;j<=b.Length;j++)d[i,j]=Math.Min(Math.Min(d[i-1,j]+1,d[i,j-1]+1),d[i-1,j-1]+(a[i-1]==b[j-1]?0:1));return d[a.Length,b.Length];}
}
