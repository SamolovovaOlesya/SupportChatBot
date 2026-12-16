using SupportChatBot.Data.Entities;
namespace SupportChatBot.Data.Interfaces;
public interface IChatService { Task<SupportRequest> Ask(string name,string question); Task Feedback(int id,bool helpful); Task Learn(string question,string answer,string category,string keywords); Task<List<SupportRequest>> History(); Task<List<KnowledgeEntry>> Knowledge(); }
