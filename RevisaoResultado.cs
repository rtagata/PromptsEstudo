namespace PromptsEstudo;

// Tipo que recebe o JSON do LLM ja desserializado.
public sealed record RevisaoResultado(bool TemBug, string Bug, string Gravidade, string Correcao);