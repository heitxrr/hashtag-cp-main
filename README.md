# Hashtag Generator API

A Minimal API built with .NET 8+ that generates hashtags using Ollama's local LLM models.

## Features

- ✅ POST `/hashtags` endpoint for generating hashtags
- ✅ Integration with Ollama REST API using structured outputs
- ✅ Configurable hashtag count (default: 10, max: 30)
- ✅ Support for multiple Ollama models
- ✅ Automatic validation and deduplication
- ✅ Comprehensive error handling
- ✅ Swagger/OpenAPI documentation

## Prerequisites

1. **.NET 8 SDK** installed
2. **Ollama** running locally on `http://localhost:11434`
3. Download a model (e.g., `llama3.2:3b`):
   \`\`\`bash
   ollama pull llama3.2:3b
   \`\`\`

## Getting Started

### 1. Run the API

\`\`\`bash
dotnet run
\`\`\`

The API will start on `http://localhost:5000` (or `https://localhost:5001` for HTTPS).

### 2. Test the API

You can use the included `teste-api.http` file with VS Code REST Client extension, or use cURL:

\`\`\`bash
curl -X POST http://localhost:5000/hashtags \
  -H "Content-Type: application/json" \
  -d '{
    "text": "Exploring the beautiful landscapes of Brazil",
    "count": 8,
    "model": "llama3.2:3b"
  }'
\`\`\`

### 3. View API Documentation

Open your browser and navigate to:
- Swagger UI: `http://localhost:5000/swagger`

## API Reference

### POST /hashtags

Generates hashtags based on the provided text.

**Request Body:**
\`\`\`json
{
  "text": "Your text here",
  "count": 8,
  "model": "llama3.2:3b"
}
\`\`\`

**Parameters:**
- `text` (required): The text to generate hashtags from
- `count` (optional): Number of hashtags to generate (default: 10, max: 30)
- `model` (optional): Ollama model to use (default: "llama3.2:3b")

**Response (200 OK):**
\`\`\`json
{
  "model": "llama3.2:3b",
  "count": 8,
  "hashtags": [
    "#Brazil",
    "#Travel",
    "#Nature",
    "#Adventure",
    "#Landscape",
    "#Photography",
    "#Explore",
    "#Beautiful"
  ]
}
\`\`\`

**Error Response (400 Bad Request):**
\`\`\`json
{
  "error": "Text is required and cannot be empty."
}
\`\`\`

## Validation Rules

- Text cannot be empty
- Count must be between 1 and 30
- All hashtags start with `#`
- No spaces in hashtags
- No duplicate hashtags
- Exactly N hashtags returned (or warning if fewer)

## Supported Models

Any Ollama model can be used. Popular options:
- `llama3.2:3b` (recommended, lightweight)
- `phi4-mini` (very fast)
- `mistral:7b`
- `gemma:7b`

## Project Structure

\`\`\`
.
├── GeradorHashtags.cs     # Main API implementation
├── GeradorHashtagsApi.csproj
├── appsettings.json
├── teste-api.http         # HTTP test file
└── README.md
\`\`\`

## Troubleshooting

**Error: "Failed to connect to Ollama"**
- Make sure Ollama is running: `ollama serve`
- Verify it's accessible at `http://localhost:11434`

**Error: "model not found"**
- Pull the model first: `ollama pull llama3.2:3b`

**Hashtags have spaces or duplicates**
- The API automatically cleans and deduplicates hashtags
- If issues persist, try a different model

## License

MIT
 
## Como usar o Ollama (Windows)

1. Baixe e instale o Ollama para Windows a partir do site oficial (ou use o instalador fornecido pelo projeto Ollama).

2. No PowerShell, puxe o modelo que deseja usar (exemplo):

```powershell
ollama pull llama3.2:3b
```

3. Inicie o servidor Ollama local (padrão: porta 11434):

```powershell
ollama serve
```

4. Execute a API .NET (no diretório do projeto):

```powershell
dotnet run
```

5. Teste o endpoint em PowerShell usando Invoke-RestMethod:

```powershell
$body = @{text = 'Explorando as belas paisagens do Brasil'; count = 8; model = 'llama3.2:3b'} | ConvertTo-Json
Invoke-RestMethod -Uri http://localhost:5000/hashtags -Method Post -ContentType 'application/json' -Body $body
```

Notas:
- Se o `dotnet build` falhar aqui, verifique se o .NET 8 SDK está instalado: https://aka.ms/dotnet/download
- Se o servidor Ollama não estiver acessível, confirme que `ollama serve` está rodando e que a porta `11434` está aberta.

