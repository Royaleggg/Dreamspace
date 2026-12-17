using System;
using System.Collections.Generic;
using Dreamspace.Npcs;
using UnityEngine;

// Executar VerifyNpcs.Run() em um script do Editor. Não carrega cenas nem grava salvamentos.
public static class VerifyNpcs
{
    static readonly DateTime Noon = new DateTime(2026, 12, 16, 12, 0, 0);

    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("NPCs / " + message);
    }

    static NpcDialogue Talk(NpcMemory memory, string id)
    {
        return new NpcDialogue(id, "  Íris  ", memory, Noon);
    }

    static NpcChoice Option(NpcDialogue d, string next)
    {
        foreach (var c in d.Options) if (c.Next == next) return c;
        return null;
    }

    static NpcChoice Step(NpcDialogue d, string next)
    {
        string transition = d.Speaker.Id + "/" + d.Current.Id + " -> " + next;
        var choice = Option(d, next);
        Check(choice != null && d.Choose(choice), "Opção ausente " + transition);
        Check(next == "" ? d.Ended : !d.Ended && d.Current.Id == next, "Destino " + transition);
        if (choice.Once != "") Check(d.Memory.Has(choice.Once), "Flag " + transition);
        if (choice.HeardBy != "")
            Check(d.Memory.LatestRumor(choice.HeardBy) == choice.Rumor, "Rumor " + transition);
        if (choice.News != "")
            Check(d.News == choice.News && d.Memory.LatestRumor("chronicle") == choice.News, "Jornal " + transition);
        return choice;
    }

    static NpcDialogue Path(NpcMemory memory, string id, params string[] steps)
    {
        var d = Talk(memory, id);
        foreach (var next in steps) Step(d, next);
        return d;
    }

    static string ValidateGraph()
    {
        var expected = new HashSet<string>("sera mara pip tess bol dusk kleen bor van king vela cain less iss lyra ayl sorel".Split(' '));
        var flags = new HashSet<string>();
        var required = new HashSet<string>();
        int nodes = 0, choices = 0;
        foreach (var npc in NpcRoster.All)
        {
            Check(expected.Remove(npc.Id), "ID duplicado ou inesperado " + npc.Id);
            Check(npc.Nodes.Count > 0 && npc.Nodes[0].Id == "start", "Início " + npc.Id);
            var first = Talk(new NpcMemory(), npc.Id);
            Check(first.Options.Count > 0 && first.Greeting.Length > 0, "Recepção " + npc.Id);
            var ids = new HashSet<string>();
            foreach (var node in npc.Nodes)
                Check(ids.Add(node.Id) && !string.IsNullOrWhiteSpace(node.Id), "Nó duplicado " + npc.Id);
            var queue = new Queue<string>();
            var seen = new HashSet<string>();
            queue.Enqueue("start");
            while (queue.Count > 0)
            {
                var key = queue.Dequeue();
                if (!seen.Add(key)) continue;
                nodes++;
                var node = npc.Node(key);
                string context = npc.Id + "/" + key;
                Check(!string.IsNullOrWhiteSpace(node.Text), "Texto vazio " + context);
                bool exit = false;
                foreach (var c in node.Choices)
                {
                    choices++;
                    Check(!string.IsNullOrWhiteSpace(c.Text), "Opção vazia " + context);
                    if (c.Next != "")
                    {
                        Check(ids.Contains(c.Next), "Destino inválido " + context + " -> " + c.Next);
                        queue.Enqueue(c.Next);
                    }
                    else if (c.Once == "" && c.Requires == "" && c.MinTrust == -100) exit = true;

                    if (c.Once.Length > 0) Check(flags.Add(c.Once), "Flag duplicada " + c.Once);
                    Check((c.HeardBy == "") == (c.Rumor == ""), "Rumor incompleto " + context);
                    if (c.HeardBy != "") Check(NpcRoster.Find(c.HeardBy).Id == c.HeardBy, "Receptor " + context);
                    Check(c.MinTrust >= -100 && c.MinTrust <= 100, "Confiança " + context);

                    var probe = new NpcMemory();
                    probe.AdjustTrust(npc.Id, c.MinTrust);
                    if (c.Requires.Length > 0)
                    {
                        string flag = c.Requires.TrimStart('!');
                        required.Add(flag);
                        if (c.Requires[0] != '!')
                        {
                            Check(!c.Available(npc.Id, probe), "Pré-requisito ignorado " + context);
                            probe.Grant(flag);
                        }
                    }
                    Check(c.Available(npc.Id, probe), "Opção bloqueada " + context);
                    if (c.MinTrust > -100)
                    {
                        probe.AdjustTrust(npc.Id, -1);
                        Check(!c.Available(npc.Id, probe), "Confiança insuficiente " + context);
                        probe.AdjustTrust(npc.Id, 1);
                    }
                    if (c.Requires.StartsWith("!"))
                    {
                        probe.Grant(c.Requires.Substring(1));
                        Check(!c.Available(npc.Id, probe), "Rota rival " + context);
                    }
                    if (c.Once != "")
                    {
                        probe.Grant(c.Once);
                        Check(!c.Available(npc.Id, probe), "Repetição " + context);
                    }
                }
                Check(exit, "Falta saída livre " + context);
            }
            Check(ids.SetEquals(seen), "Nó sem ligação " + npc.Id);
        }
        Check(expected.Count == 0, "Elenco incompleto");
        foreach (string flag in required) Check(flags.Contains(flag), "Sem origem para " + flag);
        return NpcRoster.All.Count + " NPCs, " + nodes + " nós, " + choices + " opções, " + flags.Count + " decisões";
    }

    static void CheckReplay()
    {
        var memory = new NpcMemory();
        var d = Talk(memory, "sera");
        Check(d.Line.Contains("Íris") && !d.Line.Contains("{nome}"), "Nome na fala");
        int events = 0;
        d.Answered += c => events++;
        Check(!d.Choose(null) && !d.Choose(new NpcChoice("Falsa", "", once: "falsa", trust: 99)), "Opção forjada");
        var core = Step(d, "core");
        var rival = Option(d, "alarm");
        Step(d, "proof");
        var exit = Step(d, "");
        Check(d.Options.Count == 0 && !d.Choose(exit), "Diálogo encerrado");
        Check(events == 3 && memory.History("sera").Count == 3 && memory.Trust("sera") == 22, "Efeitos repetidos");
        Check(!memory.Has("falsa") && !memory.Has("sera_alarm") && memory.Trust("tess") == 0, "Vazamento de estado");
        var again = Talk(memory, "sera");
        Check(Option(again, "sleeve") != null && !again.Choose(core), "Opção antiga");
        Step(again, "core");
        Check(!again.Choose(rival) && Option(again, "alarm") == null, "Rival disponível");
        var waiting = Talk(memory, "pip");
        var first = Option(waiting, "jars");
        Path(memory, "pip", "jars");
        string before = JsonUtility.ToJson(memory);
        Check(first != null && !waiting.Choose(first) && before == JsonUtility.ToJson(memory), "Escolha expirada");
    }

    static void CheckCourt()
    {
        var lost = new NpcMemory();
        Path(lost, "sorel", "fire", "burn", "");
        Check(!lost.Has("sorel_receipt") && Option(Talk(lost, "cain"), "ledger") == null, "Recibo queimado");
        Check(Option(Path(lost, "sorel", "fire"), "receipt") == null, "Recuperação indevida");
        var reaction = Path(lost, "vela", "loss");
        foreach (var c in reaction.Options)
            if (c.Once == "vela_loss") { Check(reaction.Choose(c), "Resposta de Vela"); break; }
        Check(lost.Trust("vela") == -15 && lost.Trust("sorel") == 15, "Cumplicidade");

        foreach (bool publish in new[] { true, false })
        {
            var m = new NpcMemory();
            Check(Option(Talk(m, "king"), "pact") == null, "Audiência prematura");
            Path(m, "sorel", "fire", "receipt", "");
            Check(Option(Path(m, "sorel", "fire"), "burn") == null, "Queima após recuperação");
            Path(m, "cain", "ledger", "");
            Path(m, "king", "pact", publish ? "public" : "private", "");
            var closed = Path(m, "king", "pact");
            Check(Option(closed, "public") == null && Option(closed, "private") == null, "Pacto repetido");
            Path(m, "vela", publish ? "archive" : "quiet", "");
            Check(m.Has("king_record") == publish && m.Has("king_quiet") != publish, "Rota do rei");
            Check(m.Trust("king") == (publish ? -15 : 15), "Confiança do rei");
            Check((m.LatestRumor("chronicle") != "") == publish, "Sigilo da ata");
            Check((Option(Talk(m, "king"), "record") != null) == publish, "Audiência após decisão");
        }
    }

    static void CheckVillage()
    {
        var m = new NpcMemory();
        Check(Option(Talk(m, "mara"), "open") == null, "Prateleira prematura");
        Path(m, "pip", "jars", "");
        Check(m.LatestRumor("mara") != "" && m.LatestRumor("bor") == "", "Recado de Pip");
        Path(m, "mara", "horne", "");
        Path(m, "bor", "rack", "");
        Path(m, "mara", "open", "recipe", "tune", "");
        Path(m, "pip", "toast", "");
        Check(m.Trust("mara") == 40 && !m.Has("mara_pay") && m.Has("mara_volunteer"), "Receita");
        Path(m, "sera", "core", "stones", "");
        Path(m, "tess", "wire", "notes", "");
        Path(m, "lyra", "note", "");
        Path(m, "sera", "song", "");
        Path(m, "tess", "love", "");
        Path(m, "bol", "letter", "wait", "");
        Path(m, "dusk", "brother", "");
        Path(m, "bol", "reply", "");
        Path(m, "van", "trial", "");
        Path(m, "bor", "hilt", "");
        Path(m, "van", "answer", "book", "");
        Path(m, "van", "order", "");
        Path(m, "ayl", "storm", "");
        Path(m, "lyra", "wind", "");
        Path(m, "ayl", "safe", "");

        var saved = JsonUtility.FromJson<NpcMemory>(JsonUtility.ToJson(m));
        saved.Normalize();
        Check(saved.Has("mara_open") && saved.Visits("mara") == 3 && saved.Trust("mara") == 40, "Retorno de Mara");
        Check(saved.LatestRumor("mara") == m.LatestRumor("mara"), "Rumor salvo");
        Check(saved.History("mara").Count == m.History("mara").Count && saved.History("mara")[0] == m.History("mara")[0], "Memória salva");
        Check(Option(Talk(saved, "mara"), "open") == null, "Recompensa repetida após recarga");
        Path(saved, "mara", "donors", "recipe", "");
    }

    static void CheckCastle()
    {
        var m = new NpcMemory();
        Path(m, "less", "ashes", "circle", "water", "");
        Path(m, "less", "circle", "blessed", "");
        Path(m, "kleen", "transfer", "");
        Check(Option(Talk(m, "kleen"), "hat") == null, "Revelação antecipada");
        Path(m, "iss", "thanks", "peace", "still", "");
        Path(m, "less", "name", "");
        Path(m, "kleen", "price", "");
        Path(m, "kleen", "hat", "witness", "");
        Path(m, "sorel", "noxara", "");
        Check(m.Trust("kleen") == 20 && m.Has("less_water") && m.Has("iss_peace"), "Castelo");
    }

    static void CheckCalendar()
    {
        for (int h = 0; h < 24; h++)
        {
            var when = Noon.Date.AddHours(h).AddMinutes(59);
            Check(NpcRoster.Find("pip").OpenAt(when) == (h >= 16 || h < 2), "Pip " + h);
            Check(NpcRoster.Find("mara").OpenAt(when) == (h >= 8 && h < 17), "Mara " + h);
            Check(NpcRoster.Find("sera").OpenAt(when), "Seravin " + h);
        }
        Check(NpcSchedule.Occasion(new DateTime(2026, 1, 5)) == "Dia do Criador", "5 de janeiro");
        Check(NpcSchedule.Occasion(new DateTime(2026, 9, 7)) == "Libertação de Nytherra", "7 de setembro");
        Check(NpcSchedule.Occasion(new DateTime(2026, 2, 18)) == "Noite de Vex", "Cinzas 2026");
        Check(NpcSchedule.Occasion(new DateTime(2027, 2, 10)) == "Noite de Vex", "Cinzas 2027");
    }

    public static string Run()
    {
        string result = ValidateGraph();
        CheckReplay();
        CheckCourt();
        CheckVillage();
        CheckCastle();
        CheckCalendar();
        return "OK — " + result + ". Rotas, memória, rumores, confiança e calendário verificados.";
    }
}
