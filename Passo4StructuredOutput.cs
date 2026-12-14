using System.Net.Http.Json;
using System.Text.Json;

namespace PromptsEstudo;

// ============================================================
// PASSO 4 - STRUCTURED OUTPUT: JSON que vira objeto C#
// O LLM responde so JSON valido, num formato combinado,
// e o C# desserializa direto para um objeto tipado.
// ============================================================
public static class Passo4StructuredOutput
{
    public static async Task ExecutarAsync(HttpClient http)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 4: Structured output ===");

        var pedido = new
        {
            model = "phi3:mini",
            stream = false,
            format = "json",
            options = new { temperature = 0.0 },
            messages = new[]
            {
                new { role = "system", content = "Voce e um revisor de codigo C#. Responda somente com JSON valido, sem markdown e sem texto fora do JSON, neste formato: {\"temBug\": true, \"bug\": \"descricao curta\", \"gravidade\": \"Alto\", \"correcao\": \"correcao curta\"}. Gravidade so pode ser Alto, Medio ou Baixo. Responda em portugues brasileiro." },
                new { role = "user", content = "Revise: public static int Dividir(int a, int b) => a / b;" }
            }
        };

        var respostaHttp = await http.PostAsJsonAsync("/api/chat", pedido);
        respostaHttp.EnsureSuccessStatusCode();

        var json = await respostaHttp.Content.ReadFromJsonAsync<JsonElement>();
        string texto = json.GetProperty("message").GetProperty("content").GetString() ?? "";

        Console.WriteLine("JSON bruto do modelo:");
        Console.WriteLine(texto);

        var opcoesJson = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var revisao = JsonSerializer.Deserialize<RevisaoResultado>(texto, opcoesJson);

        Console.WriteLine();
        Console.WriteLine("Objeto C# desserializado:");
        Console.WriteLine($"TemBug: {revisao?.TemBug}");
        Console.WriteLine($"Bug: {revisao?.Bug}");
        Console.WriteLine($"Gravidade: {revisao?.Gravidade}");
        Console.WriteLine($"Correcao: {revisao?.Correcao}");
    }
}