using System;

namespace Dreamspace.Npcs
{
    public static class NpcSchedule
    {
        // O expediente condiciona o atendimento comercial. A conversa continua disponível.
        public static bool IsOpen(int opens, int closes, DateTime local)
        {
            if (opens < 0 || opens > 23) throw new ArgumentOutOfRangeException(nameof(opens));
            if (closes < 0 || closes > 24) throw new ArgumentOutOfRangeException(nameof(closes));
            if (opens == closes) return true;
            return opens < closes
                ? local.Hour >= opens && local.Hour < closes
                : local.Hour >= opens || local.Hour < closes;
        }

        // Cômputo gregoriano da Páscoa. Receber a data civil permite testar qualquer ano.
        private static DateTime Easter(int year)
        {
            int a = year % 19, b = year / 100, c = year % 100;
            int h = (19 * a + b - b / 4 - (b - (b + 8) / 25 + 1) / 3 + 15) % 30;
            int l = (32 + 2 * (b % 4) + 2 * (c / 4) - h - c % 4) % 7;
            int n = h + l - 7 * ((a + 11 * h + 22 * l) / 451) + 114;
            return new DateTime(year, n / 31, n % 31 + 1);
        }

        public static string Occasion(DateTime local)
        {
            int distance = local.DayOfYear - Easter(local.Year).DayOfYear;
            if (distance == 0) return "Caça Sagrada";
            if (distance == -46) return "Noite de Vex";
            if (distance >= -49 && distance <= -47) return "Festa das Mil Máscaras";
            switch (100 * local.Month + local.Day)
            {
                case 101: return "Reinício do Núcleo";
                case 105: return "Dia do Criador";
                case 321: return "Dança das Auroras";
                case 612: return "Festival dos Laços";
                case 624: return "Festival da Colheita";
                case 907: return "Libertação de Nytherra";
                case 1031: return "Noite das Máscaras";
                case 1102: return "Noite das Almas";
                case 1225: return "Festival do Criador";
                default: return "";
            }
        }

        public static string Greeting(string id, int opens, int closes, DateTime local, NpcMemory memory)
        {
            string holiday = Occasion(local);
            bool night = local.Hour >= 19 || local.Hour < 6;
            bool ash = holiday == "Noite de Vex";
            bool souls = holiday == "Noite das Almas";
            bool freedom = holiday == "Libertação de Nytherra";
            // Os dois espectros preservam o silêncio mesmo nos dias de festa.
            if (id == "less")
                return ash || souls ? "O acólito abre as mãos. As marcas sumiram." : "Ele toca as cinzas com a ponta dos dedos.";
            if (id == "iss")
                return night || ash || souls ? "O rapaz sorri na névoa." : "Ele acena do degrau mais baixo.";

            if (ash && id == "kleen") return "Hoje até minha sombra tem outra voz.";
            if (ash && id == "mara") return "Se vir cinza na água, não beba. Venha me procurar.";
            if (ash && id == "pip") return "Uma dose de Noite Engarrafada? Hoje ela sai preta até sem amora.";
            if (souls && id == "mara") return "Hoje deixei flores para quem eu não consegui curar.";
            if (freedom && id == "king") return "O poder não é eterno se não for legítimo.";
            if (freedom && id == "bor") return "Hoje meu martelo bate no passo da Grande Marcha!";
            if (freedom && id == "vela") return "Ainda guardo a lista das cidades que marcharam pelo Sul.";
            if (holiday == "Festa das Mil Máscaras" && id == "dusk") return "É o único dia em que pareço gente comum.";
            if (holiday == "Festival dos Laços" && id == "pip") return "A Mara gosta de flores? É pra uma pesquisa de botânica.";
            if (holiday == "Dia do Criador" && id == "sera") return "Hoje faz anos que ouvi aquela voz em meditação.";

            int trust = memory?.Trust(id) ?? 0;
            int visits = memory?.Visits(id) ?? 0;
            if (visits > 1)
            {
                if (id == "sera" && memory.Has("sera_alarm")) return "Por um instante achei que fosse a Guarda Real.";
                if (id == "sera" && memory.Has("sera_song")) return "Mi, sol, mi… Ainda dá pra ler na manga.";
                if (id == "sera" && memory.Has("sera_secret")) return "Obrigado por guardar o nome que não lhe contei.";
                if (id == "pip" && memory.Has("pip_peek")) return "O caderno agora fica debaixo de chave.";
                if (id == "pip" && memory.Has("pip_private")) return "Deixei a caneca em cima da dedicatória. Só por garantia.";
                if (id == "mara" && memory.Has("mara_volunteer")) return "Lembra em que nota o remédio fica azul?";
                if (id == "mara" && memory.Has("mara_open")) return "A prateleira esvaziou duas vezes só hoje!";
                if (id == "tess" && memory.Has("tess_love")) return "Encontrei tinta à prova de chuva. Agora falta coragem.";
            }
            if (trust < 0) return id == "bol" ? "Guardei o caderno. Pode falar." : "Ainda me lembro do que houve. Diga.";
            if (!IsOpen(opens, closes, local))
            {
                switch (id)
                {
                    case "pip": return "Até a espuma foi dormir. Mas puxa uma cadeira.";
                    case "bor": return "Apaguei a forja. Agora dá pra ouvir você.";
                    case "van": return "As ferramentas estão guardadas. O que quer saber?";
                    case "mara": return "Fechei a casa. Está sentindo alguma dor?";
                    case "tess": return "Caixa fechado. Fofocas por conta da casa.";
                    default: return "Terminei por hoje, mas ainda tenho um minuto.";
                }
            }

            if (trust > 0)
            {
                switch (id)
                {
                    case "sera": return "Esqueci o que ia dizer. Mas reconheci seus passos.";
                    case "mara": return "Que alívio. Preciso de alguém em quem confie.";
                    case "pip": return "Seu copo está aqui. Lavei duas vezes, por precaução.";
                    case "tess": return "Pra você eu conto antes de pôr preço.";
                    case "bol": return "Separei uma página inteira pra você!";
                    case "dusk": return "Pode baixar a guarda. Já olhei atrás de nós.";
                    case "kleen": return "Se ouvir duas respostas, me ajude a escolher.";
                    case "bor": return "Vem cá. Quero sua opinião sobre um encaixe.";
                    case "van": return "Sente o pulso da madeira? Tente de novo.";
                    case "king": return "Dispensei a escolta. Podemos falar à vontade.";
                    case "vela": return "Feche a porta. Você precisa ouvir isto.";
                    case "cain": return "Tenho uma proposta que ainda não mostrei à corte.";
                    case "lyra": return "Guardei uma estrofe para o seu retorno.";
                    case "ayl": return "Deixei sinais pelo caminho. Você os viu?";
                    case "sorel": return "Há uma pergunta que só a você posso fazer.";
                }
            }
            if (visits > 1) return night ? "De volta a esta hora? Aconteceu algo?" : "Que bom que voltou. Em que ponto paramos?";
            switch (id)
            {
                case "sera": return night ? "O arco escuro parece maior à noite." : "Chegue perto. Minha vista já foi melhor.";
                case "mara": return "Cuidado onde pisa. A erva ainda está secando.";
                case "pip": return "Se ouvir um estouro, faz parte da receita.";
                case "tess": return "O que trouxe pra trocar?";
                case "bol": return "Nome e motivo da visita, por gentileza!";
                case "dusk": return "Veio só? Ótimo.";
                case "kleen": return "Kleen. Hoje prefiro que me chame assim.";
                case "bor": return "Cuidado com as faíscas, viajante.";
                case "van": return "Mostre as mãos. Usa mais pena ou cinzel?";
                case "king": return "Aproxime-se. Daqui eu ouço mal o meu povo.";
                case "vela": return "Escolha bem o que deseja deixar em ata.";
                case "cain": return "Quanto vale um minuto seu?";
                case "lyra": return night ? "Escute a lua puxando o mar." : "A maré trouxe você até aqui?";
                case "ayl": return "O vento mudou. Fique perto.";
                case "sorel": return "Que a luz do Criador guie suas palavras.";
                default: return night ? "Boa noite." : local.Hour < 12 ? "Bom dia." : "Boa tarde.";
            }
        }
    }
}
