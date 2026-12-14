using PromptsEstudo;

// ============================================================
// PROGRAMA PRINCIPAL
// So cria o cliente HTTP do Ollama local e chama cada
// passo da licao em ordem, cada um no seu arquivo.
// ============================================================
var http = new HttpClient { BaseAddress = new Uri("http://localhost:11434") };

await Passo1SystemPrompt.ExecutarAsync(http);
await Passo2Template.ExecutarAsync(http);
await Passo3FewShot.ExecutarAsync(http);
await Passo4StructuredOutput.ExecutarAsync(http);
Passo5ValidacaoSaida.Executar();