# Quick Start Guide

This guide will help you get the Template MCP Server up and running in minutes.

## Architecture Overview

```mermaid
graph LR
    A[VS Code] -->|Stdio/HTTP| B[MCP Server]
    B --> C[3 Sample Tools]
    C --> D[Services Layer]

    style A fill:#e1f5ff
    style B fill:#fff4e1
    style C fill:#e8f5e9
    style D fill:#f3e5f5
```

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio Code (optional, for Copilot integration)

## 5-Minute Setup

### 1. Restore and Build

```powershell
# Navigate to the project directory
cd c:\Users\U00001\source\repos\MCP\templateMCP

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build
```

### 2. Run the Server

**Option A: Using PowerShell Scripts**

For HTTP mode:

```powershell
.\Scripts\Start-Http.ps1
```

For Stdio mode (VS Code integration):

```powershell
.\Scripts\Start-Stdio.ps1
```

**Option B: Manual Start**

```powershell
# Set transport type
$env:TEMPLATE_MCP_TRANSPORT = "Http"

# Run the application
dotnet run
```

The server will start and listen on `http://localhost:5000`

### 3. Test the Server

**Using PowerShell**:

```powershell
# Test the initialize tool
$body = @{
    jsonrpc = "2.0"
    id = 1
    method = "tools/call"
    params = @{
        name = "template_initialize_connection"
        arguments = @{
            connectionName = "DefaultConnection"
        }
    }
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/mcp" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body
```

**Using curl**:

```bash
curl -X POST http://localhost:5000/mcp \
  -H "Content-Type: application/json" \
  -d '{
    "jsonrpc": "2.0",
    "id": 1,
    "method": "tools/call",
    "params": {
      "name": "template_get_sample_data",
      "arguments": {
        "connectionName": "DefaultConnection"
      }
    }
  }'
```

## VS Code Integration

### 1. Configure MCP

Copy the `Scripts/.mcp.json` file to your VS Code workspace's `.vscode` folder:

```powershell
# Create .vscode directory if it doesn't exist
New-Item -ItemType Directory -Force -Path .\.vscode

# Copy the MCP configuration
Copy-Item .\Scripts\.mcp.json .\.vscode\
```

### 2. Update Paths

Edit `.vscode/.mcp.json` and update the project path:

```json
{
  "mcpServers": {
    "templateMCP": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "c:\\Users\\U00001\\source\\repos\\MCP\\templateMCP\\templateMCP.csproj"
      ],
      "env": {
        "TEMPLATE_MCP_TRANSPORT": "Stdio"
      }
    }
  }
}
```

### 3. Restart VS Code

Restart VS Code to load the MCP server configuration.

### 4. Test with Copilot

In VS Code, ask Copilot:

- "Initialize the template connection"
- "Get sample data from template"
- "Execute a test operation"

## Available Tools

### 1. template_initialize_connection

Initializes a connection.

**Parameters**:

- `connectionName` (optional): Default is "DefaultConnection"

**Example**:

```json
{
  "name": "template_initialize_connection",
  "arguments": {
    "connectionName": "DefaultConnection"
  }
}
```

### 2. template_get_sample_data

Returns sample data.

**Parameters**:

- `connectionName` (optional): Default is "DefaultConnection"

**Example**:

```json
{
  "name": "template_get_sample_data",
  "arguments": {
    "connectionName": "DefaultConnection"
  }
}
```

### 3. template_execute_operation

Executes a sample operation.

**Parameters**:

- `operation` (required): The operation to execute
- `parameters` (optional): JSON parameters, default is "{}"

**Example**:

```json
{
  "name": "template_execute_operation",
  "arguments": {
    "operation": "TestOperation",
    "parameters": "{\"key\": \"value\"}"
  }
}
```

## Docker Deployment

### Build and Run

```powershell
# Build the Docker image
docker build -t templatemcp:latest .

# Run the container
docker run -d `
  --name templatemcp `
  -p 3001:3001 `
  -e TEMPLATE_MCP_TRANSPORT="Http" `
  templatemcp:latest
```

### Using Docker Compose

```powershell
# Start the service
docker-compose up -d

# View logs
docker-compose logs -f

# Stop the service
docker-compose down
```

The server will be available at `http://localhost:3001`

## Configuration

### Connection Strings

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=YourDB;Integrated Security=true;",
    "AnotherConnection": "Server=remote;Database=RemoteDB;User Id=user;Password=pass;"
  }
}
```

### Logging

Adjust logging levels in `appsettings.json`:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information", // Change to "Debug" for more detail
      "Override": {
        "Microsoft": "Warning"
      }
    }
  }
}
```

### CORS

Configure allowed origins in `appsettings.json`:

```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:3000", "https://your-app.com"]
  }
}
```

## Troubleshooting

### Port Already in Use

If port 5000 or 3001 is already in use, set a different port:

```powershell
$env:ASPNETCORE_URLS = "http://localhost:8080"
dotnet run
```

### Logs Not Appearing

Check the `Logs/` directory. If it doesn't exist:

```powershell
New-Item -ItemType Directory -Force -Path .\Logs
```

### Connection String Not Found

Ensure the connection string name matches exactly in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "your-connection-string"
  }
}
```

## Next Steps

1. **Customize Tools**: Edit `Tools/SampleTools.cs` to add your own functionality
2. **Add Services**: Create services in the `Services/` folder for business logic
3. **Add Authentication**: Implement API key authentication following the mssqlMCP pattern
4. **Add Tests**: Write unit tests in the `Tests/` folder
5. **Review Architecture**: Read `ARCHITECTURE.md` for detailed architectural information

## Support

For more information:

- See [README.md](README.md) for comprehensive documentation
- See [ARCHITECTURE.md](ARCHITECTURE.md) for architecture details
- Review the [mssqlMCP project](https://github.com/MCPRUNNER/mssqlMCP) for advanced patterns

## Common Commands

```powershell
# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run

# Run tests
dotnet test

# Publish for deployment
dotnet publish -c Release -o ./publish

# Clean build artifacts
dotnet clean
```

Happy coding! 🚀
