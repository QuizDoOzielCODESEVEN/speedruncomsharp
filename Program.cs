var bots = new Dictionary<string, SpeedrunBot>();

while (true)
{
    Console.WriteLine("\n=== Speedrun.com Bot Manager ===");
    Console.WriteLine("1. Criar bot");
    Console.WriteLine("2. Logar bot");
    Console.WriteLine("3. Criar categoria em jogo");
    Console.WriteLine("4. Postar em fórum");
    Console.WriteLine("5. Fazer anúncio em jogo");
    Console.WriteLine("0. Sair");
    Console.Write("Opção: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            Console.Write("Nome do bot: "); var name = Console.ReadLine()!.Trim();
            Console.Write("API Key do speedrun.com: "); var key = Console.ReadLine()!.Trim();
            bots[name] = new SpeedrunBot(name, key);
            Console.WriteLine($"Bot '{name}' criado.");
            break;

        case "2":
            var b2 = GetBot(bots); if (b2 != null) await b2.Login();
            break;

        case "3":
            var b3 = GetBot(bots);
            if (b3 != null)
            {
                Console.Write("ID do jogo: "); var gameId = Console.ReadLine()!.Trim();
                Console.Write("Nome da categoria: "); var catName = Console.ReadLine()!.Trim();
                Console.Write("Regras (opcional): "); var rules = Console.ReadLine()!.Trim();
                await b3.CreateCategory(gameId, catName, rules);
            }
            break;

        case "4":
            var b4 = GetBot(bots);
            if (b4 != null)
            {
                Console.Write("ID do thread: "); var threadId = Console.ReadLine()!.Trim();
                Console.Write("Mensagem: "); var msg = Console.ReadLine()!.Trim();
                await b4.PostForum(threadId, msg);
            }
            break;

        case "5":
            var b5 = GetBot(bots);
            if (b5 != null)
            {
                Console.Write("ID do jogo: "); var gameId = Console.ReadLine()!.Trim();
                Console.Write("Mensagem do anúncio: "); var msg = Console.ReadLine()!.Trim();
                await b5.PostAnnouncement(gameId, msg);
            }
            break;

        case "0": return;
        default: Console.WriteLine("Opção inválida."); break;
    }
}

static SpeedrunBot? GetBot(Dictionary<string, SpeedrunBot> bots)
{
    if (bots.Count == 0) { Console.WriteLine("Nenhum bot criado ainda."); return null; }
    Console.WriteLine("Bots disponíveis: " + string.Join(", ", bots.Keys));
    Console.Write("Nome do bot: ");
    bots.TryGetValue(Console.ReadLine()!.Trim(), out var bot);
    return bot;
}
