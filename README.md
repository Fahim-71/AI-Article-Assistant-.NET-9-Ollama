# AI Article Assistant

AI Article Assistant is a .NET 9 web application that uses a local Ollama model to provide chat and article-analysis capabilities.

Users can chat with the model, browse sample articles, generate summaries, and extract relevant tags through a responsive browser interface.

## Features

- Interactive AI chat with conversation history
- Article discovery from local `.mdx` files
- AI-generated article summaries
- AI-generated lowercase tags
- Responsive web interface
- REST API endpoints
- Health-check endpoint
- Ollama configuration through `appsettings.json` or environment variables
- Docker and Docker Compose support

## Technology Stack

- .NET 9 and ASP.NET Core
- Microsoft.Extensions.AI
- Ollama
- Llama 3
- HTML, CSS, and JavaScript
- Docker

## Prerequisites

- .NET 9 SDK
- Ollama
- Docker or Docker Desktop (optional)

## Run Locally

### 1. Install Ollama

Download Ollama for your platform, then start the Ollama service.

Pull the model used by the application:

```powershell
ollama pull llama3
```

Verify that Ollama is running:

```text
http://localhost:11434/api/tags
```

### 2. Run the Application

```powershell
cd "after\AI.Tutorial"
dotnet restore
dotnet run --project ".\AI.Tutorial\AI.Tutorial.csproj"
```

Open:

```text
http://localhost:8080
```

The development configuration uses `http://localhost:11434` and the `llama3` model.

## Run with Docker Compose

From the project root:

```powershell
cd "after\AI.Tutorial"
docker compose up --build
```

Open:

```text
http://localhost:8080
```

Before using the application, make sure the Ollama container has downloaded the model:

```powershell
docker exec ai-tutorial-ollama-1 ollama pull llama3
```

The Ollama container name may differ depending on your Docker Compose project name.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/health` | Returns application health status |
| `POST` | `/api/chat` | Sends a chat message and conversation history |
| `POST` | `/api/chat/stream` | Streams chat responses as server-sent events |
| `GET` | `/api/articles` | Lists available article names |
| `GET` | `/api/articles/{name}` | Generates title, summary, and tags for an article |

Example chat request:

```json
{
  "message": "What is .NET?",
  "history": []
}
```

Example chat response:

```json
{
  "response": "A software framework developed by Microsoft..."
}
```

## Configuration

The AI settings are configured in `AI.Tutorial/appsettings.json`:

```json
{
  "AI": {
    "OllamaUrl": "http://ollama:11434",
    "Model": "llama3"
  }
}
```

For local development, `AI.Tutorial/appsettings.Development.json` overrides the Ollama URL with `http://localhost:11434`.

Environment variables can also be used:

```text
AI__OllamaUrl=http://localhost:11434
AI__Model=llama3
```

## Project Structure

```text
AI.Tutorial/
├── AI.Tutorial/
│   ├── Models/
│   ├── Services/
│   ├── wwwroot/
│   ├── posts/
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── Program.cs
├── docker-compose.yml
└── AI.Tutorial.sln
```

## Resume Description

> Built an AI Article Assistant using .NET 9 and ASP.NET Core that integrates with a locally hosted Ollama Llama 3 model. Implemented an interactive chat interface, REST APIs, streaming support, article summarization, structured tag extraction, responsive frontend, and Docker Compose deployment.

## Future Enhancements

- Authentication and per-user chat history
- Database-backed conversation persistence
- Unit and integration tests
- Additional AI providers
- RAG support for uploaded documents
- OpenAPI documentation
- Deployment to Azure or another cloud platform
