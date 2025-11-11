# Template MCP Server Architecture

## Overview

This template follows the same architectural patterns as the [mssqlMCP](https://github.com/MCPRUNNER/mssqlMCP) project, providing a clean, maintainable structure for building Model Context Protocol (MCP) servers in C#.

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────┐
│                   VS Code / Copilot                     │
│              (MCP Client Application)                   │
└──────────────────┬──────────────────────────────────────┘
                   │ MCP JSON-RPC 2.0
                   │ (HTTP or Stdio)
┌──────────────────▼──────────────────────────────────────┐
│                  MCP Server Layer                       │
│  ┌─────────────────────────────────────────────────┐   │
│  │         ModelContextProtocol.Server             │   │
│  │    (HTTP Transport / Stdio Transport)           │   │
│  └──────────────────┬──────────────────────────────┘   │
│                     │                                    │
│  ┌──────────────────▼──────────────────────────────┐   │
│  │              MCP Tools Layer                     │   │
│  │  ┌──────────────────────────────────────────┐   │   │
│  │  │    SampleTools (McpServerToolType)       │   │   │
│  │  │  - template_initialize_connection        │   │   │
│  │  │  - template_get_sample_data             │   │   │
│  │  │  - template_execute_operation            │   │   │
│  │  └──────────────────────────────────────────┘   │   │
│  └──────────────────┬──────────────────────────────┘   │
└────────────────────┬────────────────────────────────────┘
                     │ Dependency Injection
┌────────────────────▼────────────────────────────────────┐
│               Service Layer                             │
│  ┌──────────────────────────────────────────────────┐  │
│  │  Configuration Provider                          │  │
│  │  - Connection string management                  │  │
│  │  - Application configuration                     │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
```

## Component Descriptions

### 1. MCP Server Core

**Location**: `Program.cs`

The entry point of the application that:

- Configures dependency injection
- Sets up Serilog logging
- Registers MCP tools
- Configures HTTP/Stdio transport
- Sets up CORS policies
- Handles global error handling

**Key Features**:

- Dual transport support (HTTP and Stdio)
- Environment-based configuration
- Structured logging with Serilog
- Comprehensive error handling

### 2. Tools Layer

**Location**: `Tools/`

Contains MCP tool implementations decorated with `[McpServerToolType]`.

**Pattern**:

```csharp
[McpServerToolType]
public class SampleTools : ISampleTools
{
    [McpServerTool(Name = "tool_name"), Description("Tool description.")]
    public async Task<string> ToolMethod(string parameter)
    {
        // Implementation
        return JsonSerializer.Serialize(result);
    }
}
```

**Key Features**:

- Attribute-based tool registration
- Async/await pattern throughout
- JSON serialization for responses
- Comprehensive error handling and logging

### 3. Interfaces Layer

**Location**: `Interfaces/`

Defines service contracts for dependency injection.

**Components**:

- `ISampleTools`: Tool service interface
- `IConfigurationProvider`: Configuration service interface

**Benefits**:

- Enables unit testing with mocking
- Promotes loose coupling
- Facilitates dependency injection

### 4. Configuration Layer

**Location**: `Configuration/`

Manages application configuration and settings.

**Components**:

- `ConfigurationProvider`: Provides access to connection strings and app settings
- `appsettings.json`: Base configuration
- `appsettings.Development.json`: Development overrides

### 5. Extensions Layer

**Location**: `Extensions/`

Contains extension methods for service registration.

**Purpose**:

- Simplifies service registration in `Program.cs`
- Encapsulates DI configuration
- Follows the builder pattern

### 6. Models Layer

**Location**: `Models/`

Contains data models and DTOs.

**Example**:

```csharp
public class SampleData
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedDate { get; set; }
}
```

## Design Patterns

### 1. Dependency Injection

All services and tools are registered in the DI container:

```csharp
builder.Services.AddSingleton<IConfigurationProvider, ConfigurationProvider>();
builder.Services.AddTransient<ISampleTools, SampleTools>();
```

### 2. Separation of Concerns

- **Tools**: Handle MCP protocol interactions
- **Services**: Contain business logic
- **Configuration**: Manage settings
- **Models**: Define data structures

### 3. Async/Await Pattern

All operations use async/await for non-blocking execution:

```csharp
public async Task<string> GetSampleData(string connectionName)
{
    return await Task.FromResult(JsonSerializer.Serialize(data));
}
```

### 4. Error Handling

Comprehensive error handling at multiple levels:

- Global error handling in `Program.cs`
- Try-catch blocks in tools
- Structured error responses

## Transport Modes

### HTTP Transport

**Use Case**: REST API access, web integrations

**Configuration**:

```powershell
$env:TEMPLATE_MCP_TRANSPORT = "Http"
```

**Endpoint**: `http://localhost:5000/mcp`

### Stdio Transport

**Use Case**: VS Code/Copilot integration

**Configuration**:

```powershell
$env:TEMPLATE_MCP_TRANSPORT = "Stdio"
```

**Communication**: Standard input/output streams

## Logging Architecture

### Serilog Configuration

Logs are written to:

1. **Console**: Real-time output during development
2. **File**: Daily rolling logs in `Logs/` directory

**Log Levels**:

- Debug: Detailed debugging information
- Information: General informational messages
- Warning: Warning messages
- Error: Error messages

**Configuration** (`appsettings.json`):

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning"
      }
    }
  }
}
```

## CORS Configuration

Configurable cross-origin resource sharing for web integrations.

**Settings**:

- Allowed Origins
- Allowed Methods
- Allowed Headers
- Credentials Support
- Exposed Headers

## Extensibility Points

### Adding New Tools

1. Create a new class in `Tools/`
2. Decorate with `[McpServerToolType]`
3. Add tool methods with `[McpServerTool]` attribute
4. Register in `Program.cs`

### Adding Services

1. Create an interface in `Interfaces/`
2. Create implementation in `Services/`
3. Register in DI container
4. Inject into tools or other services

### Adding Models

1. Create model classes in `Models/`
2. Use in tool methods for structured data

## Security Considerations

### Current Implementation

- CORS protection
- Input validation in tools
- Error message sanitization

### Recommended Additions

Based on mssqlMCP patterns:

- API key authentication
- Connection string encryption
- Rate limiting
- Request validation middleware

## Testing Strategy

### Unit Tests

Located in `Tests/` folder using xUnit.

**Pattern**:

```csharp
public class SampleToolsTests
{
    private readonly Mock<ILogger<SampleTools>> _mockLogger;
    private readonly Mock<IConfigurationProvider> _mockConfigProvider;

    [Fact]
    public async Task TestMethod()
    {
        // Arrange, Act, Assert
    }
}
```

### Test Coverage

- Tool methods
- Service implementations
- Configuration providers
- Error handling

## Deployment

### Docker Support

**Build Image**:

```bash
docker build -t templatemcp:latest .
```

**Run Container**:

```bash
docker run -p 3001:3001 templatemcp:latest
```

**Docker Compose**:

```bash
docker-compose up -d
```

## Performance Considerations

1. **Async Operations**: All I/O operations use async/await
2. **Connection Pooling**: Implemented in database connections
3. **Logging**: Asynchronous file writing
4. **Resource Cleanup**: Proper disposal patterns

## Comparison with mssqlMCP

### Similarities

- Same package versions
- Same MCP protocol implementation
- Similar project structure
- Identical DI patterns
- Same logging approach

### Differences

- Simplified tool set (sample vs. SQL Server tools)
- No database-specific implementations
- No encryption/security features (basic template)
- Fewer services and middleware

## Next Steps for Production

1. **Add Authentication**: Implement API key authentication
2. **Add Encryption**: Secure sensitive data
3. **Add Validation**: Input validation middleware
4. **Add Monitoring**: Health checks and metrics
5. **Add Documentation**: OpenAPI/Swagger
6. **Add CI/CD**: Build and deployment pipelines

## References

- [mssqlMCP Repository](https://github.com/MCPRUNNER/mssqlMCP)
- [Model Context Protocol Specification](https://modelcontextprotocol.io/)
- [ModelContextProtocol.AspNetCore](https://www.nuget.org/packages/ModelContextProtocol.AspNetCore/)
