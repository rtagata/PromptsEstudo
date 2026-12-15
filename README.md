# PromptsEstudo

Estudo de prompts e structured outputs em C# / .NET 10, parte da trilha de aplicações profissionais de LLM. Modelo local gratuito via Ollama, phi3:mini.

## Estrutura

Cada passo da lição em um arquivo, `Program.cs` só chama os passos em ordem.

- `Passo1SystemPrompt.cs` - system prompt, user prompt e temperatura
- `Passo2Template.cs` - template reutilizável de prompt
- `Passo3FewShot.cs` - few-shot, ensinar o modelo pelo exemplo
- `Passo4StructuredOutput.cs` - JSON que vira objeto C#
- `Passo5ValidacaoSaida.cs` - validação da saída e nova tentativa
- `RevisaoResultado.cs` - tipo que recebe o JSON desserializado

## O que é cada passo

### Passo 1 - System prompt, user prompt e temperatura

O programa chama o Ollama local em C# pela primeira vez. O system prompt é a regra fixa da aplicação, quem o modelo é e como deve responder. O user prompt é o pedido da vez, revisar um código com bug de divisão por zero. Temperatura baixa, 0.2, deixa o modelo direto e repetível, que é o certo para tarefa técnica. A lição do teste é que modelo pequeno acerta o conteúdo, mas mistura idioma, alonga a resposta e não segue formato sem instrução explícita.

### Passo 2 - Template reutilizável

Em vez de escrever prompt solto toda vez, uma função monta o prompt sempre do mesmo jeito, recebendo só o que muda, o código para revisar. O template exige português brasileiro, no máximo 5 linhas e formato fixo de bug e correção. A lição é que instrução explícita de idioma, tamanho e formato melhora muito a resposta, e prompt de aplicação é código reutilizável e versionado, não texto improvisado.

### Passo 3 - Few-shot, ensinar pelo exemplo

Em vez de só descrever o formato, o passo mostra dois exemplos prontos de pergunta e resposta certa, um código com bug e um sem bug, e depois pede a revisão de um código novo. O modelo imita o formato perfeitamente, mas erra o conteúdo e não enxerga o bug de referência nula. A lição é central: formato perfeito não garante conteúdo certo, e é por isso que aplicação profissional combina LLM com validação, análise estática e evals.

### Passo 4 - Structured output, JSON que vira objeto C#

O modelo é instruído a responder só JSON válido, sem markdown, num formato combinado com campos de tem bug, descrição, gravidade e correção, com temperatura zero. O C# desserializa a resposta direto para um objeto tipado, `RevisaoResultado`. A lição é que sistema não consome texto solto: consome dado estruturado, que pode ser gravado, filtrado e usado em regra de negócio.

### Passo 5 - Validação da saída e nova tentativa

Nunca confiar direto na saída do LLM. O passo simula três respostas: JSON válido cercado de markdown, que é limpo e aceito; JSON com gravidade inválida, que é rejeitado; e JSON válido sem bug, aceito. A validação limpa markdown, desserializa com try/catch, confere campos obrigatórios e valores permitidos. Se estiver inválido, o caminho profissional é pedir de novo ao modelo mostrando o erro, até um limite de tentativas, e depois devolver erro controlado.

### Passo 6 - Fechamento e publicação

README documentando cada passo, repositório separado criado e projeto publicado no GitHub. A lição é que estudo profissional termina documentado e versionado, como qualquer entrega de trabalho.

## Como rodar

Requer Ollama rodando local com o modelo phi3:mini.

    dotnet run

## Próximo tema

MCP avançado: servidor HTTP com ASP.NET Core, autenticação, autorização, banco de dados, observabilidade, resiliência e Docker.