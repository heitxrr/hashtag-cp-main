# Gerador de Hashtags (Hashtag Generator)

Projeto minimal em .NET 8 que expõe uma API HTTP simples para gerar hashtags a partir de um texto, usando um modelo local via Ollama.

## O que tem neste repositório

- `GeradorHashtags.cs` — implementação principal da Minimal API (.NET) com o endpoint POST `/hashtags`.
- `GeradorHashtagsApi.csproj` — projeto .NET para compilar/rodar a API.
- `hashtag-cp-main.sln` — solução .NET atualizada.
- `teste-api.http` — arquivo de teste HTTP (ex: para usar no VS Code REST Client).
- `demo.ps1` — script PowerShell interativo para facilitar o demo: checar modelos, iniciar Ollama, construir/rodar a API e enviar um teste.
- `backup_old_files/` — cópias de segurança de arquivos originais (renomeados durante alterações).

## Pré-requisitos

- .NET (SDK) 8 instalado e disponível no PATH.
- Ollama CLI e serviço local (https://ollama.ai).
- PowerShell (Windows) para rodar o `demo.ps1` (opcional).

Observação: o projeto usa por padrão o endpoint do Ollama em `http://localhost:11434` e o modelo padrão configurável via variável de ambiente `OLLAMA_MODEL`.

## Variáveis de ambiente úteis

- `OLLAMA_URL` — URL base do serviço Ollama (padrão: `http://localhost:11434`).
- `OLLAMA_MODEL` — nome do modelo a usar (ex.: `phi4-mini`).

Você pode definir temporariamente na sessão PowerShell:

```powershell
$env:OLLAMA_URL = 'http://localhost:11434'
$env:OLLAMA_MODEL = 'phi4-mini'
```

## Como rodar (passo a passo)

1) Verifique se o Ollama está instalado e rodando (ou inicie-o):

```powershell
# listar modelos instalados
ollama ls

# iniciar servidor Ollama (se necessário)
ollama serve
```

2) (Opcional) Baixe um modelo se não existir (ex.: `phi4-mini`):

```powershell
ollama pull phi4-mini
```

3) Compilar o projeto:

```powershell
dotnet build .\GeradorHashtagsApi.csproj -c Debug
```

4) Rodar a API (em outra janela de PowerShell, se quiser ver logs):

```powershell
dotnet run --project .\GeradorHashtagsApi.csproj
```

Por padrão a API ficará disponível em `http://localhost:5000` (Kestrel). O endpoint de interesse é `POST /hashtags`.

5) Testar a API com um POST (exemplo em PowerShell):

```powershell
$body = @{ text='Explorando as belas paisagens do Brasil'; count=6; model='phi4-mini' } | ConvertTo-Json
Invoke-WebRequest -Uri http://localhost:5000/hashtags -Method Post -ContentType 'application/json' -Body $body
```

Você deve receber um JSON com o formato:

```json
{
	"model": "phi4-mini",
	"count": 6,
	"hashtags": ["#Exemplo1","#Exemplo2", ...],
	"warning": null
}
```

## Uso do `demo.ps1` (opcional, recomendado para gravação de vídeo)

Execute o script interativo que ajuda a:

```powershell
powershell -ExecutionPolicy Bypass -File .\demo.ps1
```

Ele verifica o Ollama, oferece baixar o modelo, pode iniciar `ollama serve` em nova janela, compila/roda a API em outra janela e envia um pedido de teste automaticamente.

## Troubleshooting rápido

- Erro "No .NET SDKs were found": instale o .NET SDK 8 a partir de https://dotnet.microsoft.com/ e confirme `dotnet --info`.
- Erro de porta 11434 ocupada: encontre o PID com `netstat -ano | Select-String ":11434"` e finalize (`taskkill /PID <pid> /F`).
- Se Ollama responder "model not found", execute `ollama pull <model>`.

## Próximos passos recomendados

- Extrair um `IOllamaClient` para isolar a chamada HTTP e facilitar testes unitários.
- Adicionar testes xUnit para a lógica de limpeza/deduplicação de hashtags.
- Limpar ou arquivar a pasta `backup_old_files/` se não for mais necessária.

---

Se quiser, eu atualizo este README com comandos específicos para gravação de vídeo (roteiro curto) ou crio os testes/cliente `IOllamaClient` — diga qual próximo passo você prefere.

