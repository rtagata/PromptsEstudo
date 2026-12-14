using System.Text.Json;

namespace PromptsEstudo;

// ============================================================
// PASSO 5 - VALIDACAO DA SAIDA E NOVA TENTATIVA
// Nunca confiar direto na saida do LLM: limpar markdown,
// desserializar com try/catch, validar campo por campo e,
// se estiver invalido, pedir de novo ao modelo corrigindo.
// ============================================================
public static class Passo5ValidacaoSaida
{
    public static void Executar()
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 5: Validacao da saida ===");

        string[] respostasSimuladas =
        [
            "```json\n{\"temBug\": true, \"bug\": \"Divisao por zero\", \"gravidade\": \"Alto\", \"correcao\": \"Validar b antes de dividir\"}\n```",
            "{\"temBug\": true, \"bug\": \"Divisao por zero\", \"gravidade\": \"Altissimo\", \"correcao\": \"Validar b antes de dividir\"}",
            "{\"temBug\": false, \"bug\": \"Nenhum\", \"gravidade\": \"Baixo\", \"correcao\": \"Nenhuma alteracao necessaria\"}"
        ];

        string[] gravidadesValidas = ["Alto", "Medio", "Baixo"];
        var opcoesJson = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        for (int i = 0; i < respostasSimuladas.Length; i++)
        {
            string limpo = respostasSimuladas[i]
                .Replace("```json", "")
                .Replace("```", "")
                .Trim();

            try
            {
                var r = JsonSerializer.Deserialize<RevisaoResultado>(limpo, opcoesJson);

                if (r is null || string.IsNullOrWhiteSpace(r.Bug) || string.IsNullOrWhiteSpace(r.Correcao))
                    throw new InvalidOperationException("Campo obrigatorio vazio.");

                if (!gravidadesValidas.Contains(r.Gravidade))
                    throw new InvalidOperationException($"Gravidade invalida: {r.Gravidade}. So pode ser Alto, Medio ou Baixo.");

                Console.WriteLine($"Resposta {i + 1}: VALIDA - TemBug={r.TemBug}, Gravidade={r.Gravidade}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Resposta {i + 1}: INVALIDA - {ex.Message}");
                Console.WriteLine("Acao: pedir de novo ao modelo, mostrando o erro, ate 3 tentativas.");
            }
        }
    }
}