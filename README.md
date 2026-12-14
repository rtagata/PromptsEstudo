# PromptsEstudo

Estudo de prompts e structured outputs em C# / .NET 10, parte da trilha de aplicacoes profissionais de LLM. Modelo local gratuito via Ollama, phi3:mini.

## Estrutura

Cada passo da licao em um arquivo, Program.cs so chama os passos em ordem.

- Passo1SystemPrompt.cs - system prompt, user prompt e temperatura
- Passo2Template.cs - template reutilizavel de prompt
- Passo3FewShot.cs - few-shot, ensinar o modelo pelo exemplo
- Passo4StructuredOutput.cs - JSON que vira objeto C#
- Passo5ValidacaoSaida.cs - validacao da saida e nova tentativa
- RevisaoResultado.cs - tipo que recebe o JSON desserializado

## O que foi estudado

1. System prompt e regra fixa da aplicacao, user prompt e o pedido da vez. Temperatura baixa deixa o modelo direto e repetivel.
2. Template reutilizavel monta o prompt sempre do mesmo jeito, com instrucao explicita de idioma, tamanho e formato.
3. Few-shot ensina pelo exemplo: o modelo imita o formato dos exemplos, mas formato perfeito nao garante conteudo certo.
4. Structured output faz o LLM responder so JSON valido, que o C# desserializa para objeto tipado.
5. Validacao da saida: limpar markdown, desserializar com try/catch, validar campo por campo e pedir de novo ao modelo se estiver invalido.

## Como rodar

Requer Ollama rodando local com o modelo phi3:mini.

    dotnet run

## Proximo tema

MCP avancado: servidor HTTP com ASP.NET Core, autenticacao, banco de dados e Docker.