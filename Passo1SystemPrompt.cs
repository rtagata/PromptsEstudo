using System.Net.Http.Json;
using System.Text.Json;

namespace PromptsEstudo;

// ============================================================
// PASSO 1 - SYSTEM PROMPT, USER PROMPT E TEMPERATURA
// System prompt e a regra fixa da aplicacao, user prompt
// e o pedido da vez. Temperatura baixa deixa o modelo
// direto e repetivel, bom para revisao de codigo.
// ============================================================
public static class Passo1SystemPrompt
{
    public static async Task ExecutarAsync(HttpClient http)
    {
        Console.WriteLine("=== Passo 1: System prompt ===");

        var pedido = new
        {
            model = "phi3:mini",
            stream = false,
            options = new { temperature = 0.2 },
            messages = new[]
            {
                new { role = "system", content = "Voce e um revisor de codigo C# experiente. Responda em portugues, de forma direta, apontando o bug e a correcao." },
                new { role = "user", content = "Revise este codigo procurando bugs: public static int Dividir(int a, int b) => a / b;" }
            }
        };

        var respostaHttp = await http.PostAsJsonAsync("/api/chat", pedido);
        respostaHttp.EnsureSuccessStatusCode();

        var json = await respostaHttp.Content.ReadFromJsonAsync<JsonElement>();
        string texto = json.GetProperty("message").GetProperty("content").GetString() ?? "";

        Console.WriteLine(texto);
    }
}