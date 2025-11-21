using CareerBotAPI_full.Models;

namespace CareerBotAPI_full.Services
{
    public class CareerRecommendationService
    {
        public List<Recommendation> GenerateFor(UserProfile profile)
        {
            var interests = (profile.Interesses ?? "").ToLower();
            var exp = (profile.Experiencia ?? "").ToLower();

            var scores = new Dictionary<string, int>();

            // Função rápida para somar pontos
            void AddScore(string career, int points)
            {
                if (!scores.ContainsKey(career))
                    scores[career] = 0;

                scores[career] += points;
            }

            // ---------------------------
            // 1) ÁREA DE DADOS
            // ---------------------------
            if (interests.Contains("dados") || interests.Contains("sql") || interests.Contains("data"))
                AddScore("Analista de Dados", 5);

            if (exp.Contains("excel") || exp.Contains("bi") || exp.Contains("dashboard"))
                AddScore("Analista de Dados", 3);


            // ---------------------------
            // 2) RH / COMUNICAÇÃO
            // ---------------------------
            if (interests.Contains("rh") || interests.Contains("pessoas") || interests.Contains("comunicação"))
                AddScore("Analista de RH", 5);

            if (exp.Contains("atendimento") || exp.Contains("liderança"))
                AddScore("Analista de RH", 2);


            // ---------------------------
            // 3) TECNOLOGIA / DEV
            // ---------------------------
            if (interests.Contains("dev") || interests.Contains("programação") || interests.Contains("tecnologia"))
                AddScore("Desenvolvedora Web Júnior", 5);

            if (exp.Contains("html") || exp.Contains("css") || exp.Contains("sistema"))
                AddScore("Desenvolvedora Web Júnior", 3);


            // ---------------------------
            // Adicionar as recomendações
            // ---------------------------

            var recs = new Dictionary<string, Recommendation>
            {
                {
                    "Analista de Dados",
                    new Recommendation
                    {
                        Carreira = "Analista de Dados",
                        MiniAcao = "1) Aprender SQL; 2) Criar dashboards; 3) Portfólio no GitHub."
                    }
                },
                {
                    "Analista de RH",
                    new Recommendation
                    {
                        Carreira = "Analista de RH",
                        MiniAcao = "1) Curso básico de RH; 2) Técnicas de entrevista; 3) Otimizar LinkedIn."
                    }
                },
                {
                    "Desenvolvedora Web Júnior",
                    new Recommendation
                    {
                        Carreira = "Desenvolvedora Web Júnior",
                        MiniAcao = "1) HTML/CSS/JS; 2) Criar site; 3) Aprender Git."
                    }
                }
            };

            // Ordenar por score
            var finalList = scores
                .OrderByDescending(s => s.Value)
                .Where(s => s.Value > 0)
                .Take(3)
                .Select(s => recs[s.Key])
                .ToList();

            // Fallback caso nada tenha sido encontrado
            if (!finalList.Any())
            {
                finalList.Add(new Recommendation
                {
                    Carreira = "Assistente Administrativo",
                    MiniAcao = "1) Aprender Excel; 2) Melhorar organização; 3) Criar currículo objetivo."
                });

                finalList.Add(new Recommendation
                {
                    Carreira = "Marketing Digital",
                    MiniAcao = "1) Criar conteúdo; 2) SEO; 3) Social Media."
                });

                finalList.Add(new Recommendation
                {
                    Carreira = "Atendente / Suporte",
                    MiniAcao = "1) Comunicação; 2) Informática básica; 3) Atendimento ao cliente."
                });
            }

            return finalList;
        }
    }
}
