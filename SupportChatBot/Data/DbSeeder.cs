using SupportChatBot.Data.Entities;
namespace SupportChatBot.Data;
public static class DbSeeder { public static void Seed(AppDbContext db) { if(!db.Users.Any()){var admin=new User{Name="admin",Role="Admin"};admin.PasswordHash=new Microsoft.AspNetCore.Identity.PasswordHasher<User>().HashPassword(admin,"ResolveDemo2026!");db.Users.Add(admin);db.SaveChanges();} if(db.Knowledge.Any()) return; db.Knowledge.AddRange(
new KnowledgeEntry { Question="Не работает интернет", Keywords="интернет wifi wi-fi сеть роутер", Category="Интернет", Answer="Проверьте подключение к Wi-Fi. Переподключитесь к сети и проверьте, открываются ли другие сайты." },
new KnowledgeEntry { Question="Забыл пароль", Keywords="пароль вход аккаунт", Category="Аккаунт", Answer="Воспользуйтесь функцией восстановления пароля на странице входа. Никому не сообщайте код подтверждения." },
new KnowledgeEntry { Question="Компьютер тормозит", Keywords="тормозит медленно зависает компьютер", Category="Устройства", Answer="Сохраните работу, закройте лишние программы и перезагрузите компьютер. Проверьте свободное место на диске." },
new KnowledgeEntry { Question="Не работает принтер", Keywords="принтер печать", Category="Устройства", Answer="Проверьте подключение принтера, наличие бумаги и очередь печати в настройках Windows." },
new KnowledgeEntry { Question="Не запускается программа", Keywords="программа приложение запуск ошибка", Category="Программы", Answer="Перезапустите приложение, проверьте обновления и запишите текст ошибки для специалиста." }); db.SaveChanges(); } }
