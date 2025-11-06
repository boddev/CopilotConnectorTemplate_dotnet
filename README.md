# Copilot Connector Template - .NET

A .NET-based template for creating Microsoft Graph Connectors that integrate external data sources with Microsoft 365 Copilot and Microsoft Search.

## 🎯 Overview

This template provides a foundational structure for building Graph Connectors using .NET/C#. Graph Connectors enable organizations to ingest content from external systems into the Microsoft Graph, making it searchable and accessible through Microsoft 365 Copilot and Microsoft Search experiences.

## 🚀 Features

- **ASP.NET Core Web API**: RESTful API endpoints for connector operations
- **Docker Support**: Containerized deployment with Dockerfile included
- **Graph API Integration**: Built-in Microsoft Graph SDK integration
- **Authentication**: OAuth 2.0 and Azure AD authentication support
- **Content Ingestion**: Templates for data source connection and content indexing
- **Error Handling**: Comprehensive error handling and logging
- **Configuration Management**: Flexible configuration using appsettings.json

## 📋 Prerequisites

- [.NET 6.0 or later](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [Azure subscription](https://azure.microsoft.com/) (for Graph Connector registration)
- [Microsoft 365 tenant](https://www.microsoft.com/microsoft-365) (for testing)

## 🛠️ Setup & Installation

### 1. Clone the Repository
```bash
git clone https://github.com/boddev/CopilotConnectorTemplate_dotnet.git
cd CopilotConnectorTemplate_dotnet
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Configure Application Settings
Update `appsettings.json` with your Azure AD and Microsoft Graph configuration:

```json
{
  "AzureAd": {
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret"
  },
  "GraphConnector": {
    "ConnectorId": "your-connector-id",
    "DataSourceUrl": "your-data-source-url"
  }
}
```

### 4. Run the Application
```bash
dotnet run --project ApiGraphActivator
```

## 🐳 Docker Deployment

### Build Docker Image
```bash
docker build -t copilot-connector-template .
```

### Run Container
```bash
docker run -p 8080:80 copilot-connector-template
```

## 📊 Project Structure

```
├── ApiGraphActivator/          # Main API project
│   ├── Controllers/           # API controllers
│   ├── Models/               # Data models
│   ├── Services/             # Business logic services
│   ├── Configuration/        # App configuration
│   └── Program.cs           # Application entry point
├── ApiGraphActivator.sln     # Solution file
├── Dockerfile               # Docker configuration
├── .dockerignore           # Docker ignore file
├── .gitignore             # Git ignore file
└── README.md              # This file
```

## 🔧 Configuration

### Azure AD App Registration
1. Register a new application in Azure AD
2. Configure API permissions for Microsoft Graph
3. Generate client secret
4. Update `appsettings.json` with the credentials

### Graph Connector Registration
1. Create a new connector in the Microsoft 365 admin center
2. Configure connection settings
3. Set up schema and property mappings
4. Update connector ID in configuration

## 📚 API Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/connector/status` | GET | Get connector status |
| `/api/connector/schema` | POST | Configure connection schema |
| `/api/connector/items` | POST | Ingest content items |
| `/api/connector/items/{id}` | PUT | Update specific item |
| `/api/connector/items/{id}` | DELETE | Delete specific item |

## 🧪 Testing

### Run Unit Tests
```bash
dotnet test
```

### Manual Testing
Use tools like Postman or curl to test API endpoints:

```bash
curl -X GET http://localhost:5000/api/connector/status
```

## 📖 Documentation

- [Microsoft Graph Connectors Documentation](https://docs.microsoft.com/en-us/microsoftsearch/connectors-overview)
- [Microsoft Graph .NET SDK](https://docs.microsoft.com/en-us/graph/sdks/sdks-overview)
- [Azure AD Authentication](https://docs.microsoft.com/en-us/azure/active-directory/)

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🔗 Related Projects

- [Microsoft Graph Connectors Samples](https://github.com/microsoftgraph/msgraph-connectors-samples)
- [Microsoft 365 Copilot Documentation](https://docs.microsoft.com/en-us/microsoft-365-copilot/)

## ❓ Support

If you encounter any issues or have questions:

1. Check the [Issues](https://github.com/boddev/CopilotConnectorTemplate_dotnet/issues) section
2. Create a new issue with detailed description
3. Contact the maintainer: [@boddev](https://github.com/boddev)

---

**Built with ❤️ for Microsoft 365 Copilot integration**