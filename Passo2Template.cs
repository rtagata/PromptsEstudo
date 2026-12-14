using System.Net.Http.Json;
using System.Text.Json;

namespace PromptsEstudo;

// ============================================================
// PASSO 2 - TEMPLATE REUTILIZAVEL
// Em vez de escrever prompt solto toda vez, uma funcao monta
// o prompt sempre do mesmo jeito, recebendo so o que muda:
// o codigo para revisar. Instrucao explicita de idioma,
// tamanho e formato melhora muito a resposta.
// ============================================================
public static class Passo2Template
{
    public static async Task ExecutarAsync(HttpClient http)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 2: Template reutilizavel ===");

        string codigo = "public static int Somar(int a, int b) => a + b;";
        string promptUsuario = MontarPromptRevisao(codigo);

        Console.WriteLine("Prompt montado pelo template:");
        Console.WriteLine(promptUsuario);
        Console.WriteLine();

        var pedido = new
        {
            model = "phi3:mini",
            stream = false,
            options = new { temperature = 0.2 },
            messages = new[]
            {
                new { role = "system", content = "Voce e um revisor de codigo C#. Responda somente em portugues brasileiro. Nunca responda em espanhol ou ingles. Seja direto, no maximo 5 linhas." },
                new { role = "user", content = promptUsuario }
            }
        };

        var respostaHttp = await http.PostAsJsonAsync("/api/chat", pedido);
        respostaHttp.EnsureSuccessStatusCode();

        var json = await respostaHttp.Content.ReadFromJsonAsync<JsonElement>();
        string texto = json.GetProperty("message").GetProperty("content").GetString() ?? "";

        Console.WriteLine("Resposta do modelo:");
        Console.WriteLine(texto);
    }

    private static string MontarPromptRevisao(string codigo)
    {
        return $"""
            Revise o codigo C# abaixo procurando bugs.
            Responda somente em portugues brasileiro, no maximo 5 linhas, neste formato:
            Bug: <descricao curta do bug, ou nenhum>
            Correcao: <correcao curta>

            Codigo: {codigo}
            """;
    }
}