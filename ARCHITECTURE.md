# Template MCP Server Architecture

## Overview

This template follows the same architectural patterns as the [mssqlMCP](https://github.com/MCPRUNNER/mssqlMCP) project, providing a clean, maintainable structure for building Model Context Protocol (MCP) servers in C#.

## Architecture Diagram

```mermaid
graph TD
    A[VS Code / Copilot<br/>MCP Client Application] -->|MCP JSON-RPC 2.0<br/>HTTP or Stdio| B[MCP Server Layer]

    B --> C[ModelContextProtocol.Server<br/>HTTP Transport / Stdio Transport]

    C --> D[MCP Tools Layer]

    D --> E[SampleTools<br/>McpServerToolType]

    E --> F[template_initialize_connection]
    E --> G[template_get_sample_data]
    E --> H[template_execute_operation]

    D -->|Dependency Injection| I[Service Layer]

    I --> J[SampleService<br/>Business Logic]
    I --> K[ConfigurationProvider<br/>Settings Management]
    I --> L[LoggingConfigurationService<br/>Logging Setup]

    style A fill:#e1f5ff
    style B fill:#fff4e1
    style C fill:#fff4e1
    style D fill:#e8f5e9
    style E fill:#e8f5e9
    style I fill:#f3e5f5
    style J fill:#f3e5f5
    style K fill:#f3e5f5
    style L fill:#f3e5f5
```

### Layer Responsibilities

```mermaid
graph LR
    A[Tools Layer] -->|JSON Serialization<br/>Protocol Handling| B[Service Layer]
    B -->|Business Logic<br/>Data Processing| C[Configuration Layer]
    C -->|Settings<br/>Connection Strings| D[Models Layer]

    style A fill:#e8f5e9
    style B fill:#f3e5f5
    style C fill:#fff4e1
    style D fill:#e1f5ff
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

```mermaid
classDiagram
    class ISampleTools {
        <<interface>>
        +Initialize(connectionName) Task~string~
        +GetSampleData(connectionName) Task~string~
        +ExecuteOperation(operation, parameters) Task~string~
    }

    class ISampleService {
        <<interface>>
        +InitializeConnectionAsync(connectionName) Task~object~
        +GetSampleDataAsync(connectionName) Task~object~
        +ExecuteOperationAsync(operation, parameters) Task~object~
    }

    class IConfigurationProvider {
        <<interface>>
        +GetConnectionString(name) string
        +GetConfiguration(key) string
    }

    class ILoggingConfigurationService {
        <<interface>>
        +ConfigureLogger(configuration, transportType, logsDirectory) ILogger
    }

    SampleTools ..|> ISampleTools
    SampleService ..|> ISampleService
    ConfigurationProvider ..|> IConfigurationProvider
    LoggingConfigurationService ..|> ILoggingConfigurationService
```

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

```mermaid
graph TD
    A[Program.cs<br/>DI Container] --> B[Singleton Services]
    A --> C[Transient Services]

    B --> D[IAppConfigurationProvider]
    B --> E[ILoggingConfigurationService]

    C --> F[ISampleService]
    C --> G[ISampleTools]
    C --> H[SampleTools]

    style A fill:#fff4e1
    style B fill:#e8f5e9
    style C fill:#e1f5ff
```

**Registration**:

```csharp
builder.Services.AddSingleton<IAppConfigurationProvider, AppConfigurationProvider>();
builder.Services.AddSingleton<ILoggingConfigurationService, LoggingConfigurationService>();
builder.Services.AddTransient<ISampleService, SampleService>();
builder.Services.AddTransient<ISampleTools, SampleTools>();
```

### 2. Separation of Concerns

```mermaid
graph LR
    A[Tools<br/>MCP Protocol] --> B[Services<br/>Business Logic]
    B --> C[Configuration<br/>Settings]
    B --> D[Models<br/>Data Structures]

    style A fill:#e8f5e9
    style B fill:#f3e5f5
    style C fill:#fff4e1
    style D fill:#e1f5ff
```

- **Tools**: Handle MCP protocol interactions and JSON serialization
- **Services**: Contain business logic and data processing
- **Configuration**: Manage settings and connection strings
- **Models**: Define data structures and DTOs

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

### Transport Architecture

```mermaid
graph TD
    A[MCP Server] --> B{Transport Type}

    B -->|HTTP| C[HTTP Transport<br/>Port 5000]
    B -->|Stdio| D[Stdio Transport<br/>stdin/stdout]

    C --> E[REST API Endpoint<br/>/mcp]
    C --> F[CORS Enabled]
    C --> G[Logs to stdout]

    D --> H[VS Code Integration]
    D --> I[JSON-RPC over pipes]
    D --> J[Logs to stderr]

    style A fill:#fff4e1
    style B fill:#e1f5ff
    style C fill:#e8f5e9
    style D fill:#f3e5f5
```

### HTTP Transport

**Use Case**: REST API access, web integrations

**Configuration**:

```powershell
$env:TEMPLATE_MCP_TRANSPORT = "Http"
```

**Endpoint**: `http://localhost:5000/mcp`

**Features**:

- CORS support
- Standard HTTP logging to stdout
- Server-Sent Events (SSE) support

### Stdio Transport

**Use Case**: VS Code/Copilot integration

**Configuration**:

```powershell
$env:TEMPLATE_MCP_TRANSPORT = "Stdio"
```

**Communication**: Standard input/output streams

**Features**:

- Direct process communication
- Logs routed to stderr (prevents JSON-RPC interference)
- Optimized for IDE integration

## Logging Architecture

### Logging Flow

```mermaid
graph TD
    A[Application] --> B{Transport Mode?}

    B -->|HTTP| C[LoggingConfigurationService]
    B -->|Stdio| C

    C -->|HTTP Mode| D[Read appsettings.json]
    C -->|Stdio Mode| E[Programmatic Config]

    D --> F[Console stdout]
    E --> G[Console stderr]

    C --> H[File Logging]

    F --> I[Development Output]
    G --> I
    H --> J[Logs/templateMCP-DATE.txt<br/>Daily Rolling<br/>30 Day Retention]

    style A fill:#fff4e1
    style B fill:#e1f5ff
    style C fill:#f3e5f5
    style H fill:#e8f5e9
    style J fill:#e8f5e9
```

### Serilog Configuration

Logs are written to:

1. **Console/Stderr**: Real-time output
   - HTTP mode: stdout
   - Stdio mode: stderr only (prevents JSON-RPC interference)
2. **File**: Daily rolling logs in `Logs/` directory (retained for 30 days)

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

### Test Architecture

```mermaid
graph TD
    A[Test Suite<br/>xUnit] --> B[Tools Tests]
    A --> C[Services Tests]
    A --> D[Integration Tests]

    B --> E[SampleToolsTests<br/>9 tests]
    C --> F[SampleServiceTests<br/>5 tests]
    C --> G[LoggingConfigurationServiceTests<br/>5 tests]

    E --> H[Mock ISampleService]
    F --> I[Mock IAppConfigurationProvider]
    G --> J[Mock IConfiguration]

    style A fill:#fff4e1
    style B fill:#e8f5e9
    style C fill:#f3e5f5
    style D fill:#e1f5ff
```

### Unit Tests

Located in `Tests/` folder using xUnit.

**Pattern**:

```csharp
public class SampleToolsTests
{
    private readonly Mock<ILogger<SampleTools>> _mockLogger;
    private readonly Mock<ISampleService> _mockSampleService;

    [Fact]
    public async Task TestMethod()
    {
        // Arrange, Act, Assert
    }
}
```

### Test Coverage

- ✅ Tool methods (9 tests)
- ✅ Service implementations (10 tests)
- ✅ Configuration providers
- ✅ Error handling
- ✅ Logging configuration

**Total: 19 tests, all passing**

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
