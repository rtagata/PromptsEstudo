using System.Net.Http.Json;
using System.Text.Json;

namespace PromptsEstudo;

// ============================================================
// PASSO 3 - FEW-SHOT: ensinar o modelo pelo exemplo
// Em vez de so descrever o formato, mostramos 2 exemplos
// prontos de pergunta e resposta certa. O modelo imita o
// padrao no codigo novo, que ele nunca viu.
// ============================================================
public static class Passo3FewShot
{
    public static async Task ExecutarAsync(HttpClient http)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 3: Few-shot ===");

        var pedido = new
        {
            model = "phi3:mini",
            stream = false,
            options = new { temperature = 0.2 },
            messages = new[]
            {
                new { role = "system", content = "Voce e um revisor de codigo C#. Responda somente em portugues brasileiro, no formato dos exemplos." },
                new { role = "user", content = "Revise: public static int Dividir(int a, int b) => a / b;" },
                new { role = "assistant", content = "Bug: Divisao por zero quando b e zero\nGravidade: Alto\nCorrecao: Validar b diferente de zero antes de dividir" },
                new { role = "user", content = "Revise: public static int Somar(int a, int b) => a + b;" },
                new { role = "assistant", content = "Bug: Nenhum\nGravidade: Baixo\nCorrecao: Nenhuma alteracao necessaria" },
                new { role = "user", content = "Revise: public static string ObterNome(string nome) => nome.ToUpper();" }
            }
        };

        var respostaHttp = await http.PostAsJsonAsync("/api/chat", pedido);
        respostaHttp.EnsureSuccessStatusCode();

        var json = await respostaHttp.Content.ReadFromJsonAsync<JsonElement>();
        string texto = json.GetProperty("message").GetProperty("content").GetString() ?? "";

        Console.WriteLine("Resposta do modelo com few-shot:");
        Console.WriteLine(texto);
    }
}