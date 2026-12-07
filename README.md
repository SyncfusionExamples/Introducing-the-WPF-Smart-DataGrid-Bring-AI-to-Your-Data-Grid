# Introducing the WPF Smart DataGrid: Bring AI to Your Data Grid

This WPF sample demonstrates how to integrate Azure OpenAI with the Syncfusion Smart DataGrid to add AI-assisted interactions to an order management grid.

![AI features demo](AIFeatures.gif)

## Features

- Displays 200 generated order records with customer, product, date, quantity, freight, shipping, and payment details.
- Uses natural-language prompts to help users explore and work with grid data.
- Provides AI suggestions for common questions.
- Supports sorting, filtering, grouping, and standard column customization.
- Highlights AI-related changes with an orange highlight brush.
- Blocks assist requests containing `delete` to prevent destructive actions in the demo.

## Prerequisites

- Windows 10 or later
- Visual Studio 2022 or later
- .NET 10 SDK (`net10.0-windows`)
- An Azure OpenAI resource with a deployed chat model
- A Syncfusion license key

The project uses the following main packages:

- `Azure.AI.OpenAI` 2.1.0
- `Microsoft.Extensions.AI.OpenAI` 11.0.1
- `Syncfusion.SfSkinManager.WPF` 35.2.15
- `Syncfusion.SfSmartComponents.WPF` 35.2.15
- `Syncfusion.Themes.Windows11Light.WPF` 35.2.15

## Getting started

1. Clone this repository:

   ```bash
   git clone https://github.com/SyncfusionExamples/Introducing-the-WPF-Smart-DataGrid-Bring-AI-to-Your-Data-Grid.git
   cd Introducing-the-WPF-Smart-DataGrid-Bring-AI-to-Your-Data-Grid
   ```

2. Open `GettingStarted_WPF_SmartDataGrid/GettingStarted_WPF_SmartDataGrid.slnx` in Visual Studio.

3. Restore the NuGet packages and build the solution.

4. Set the following environment variables with your Azure OpenAI and Syncfusion credentials:

   | Variable | Description |
   |---|---|
   | `AZURE_OPENAI_API_KEY` | Azure OpenAI API key |
   | `AZURE_OPENAI_ENDPOINT` | Azure OpenAI resource endpoint |
   | `AZURE_OPENAI_DEPLOYMENT` | Deployed chat model name |
   | `SYNCFUSION_LICENSE_KEY` | Syncfusion license key |

   Example for PowerShell:

   ```powershell
   $env:AZURE_OPENAI_API_KEY="<your-api-key>"
   $env:AZURE_OPENAI_ENDPOINT="https://<your-resource>.openai.azure.com/"
   $env:AZURE_OPENAI_DEPLOYMENT="<your-deployment-name>"
   $env:SYNCFUSION_LICENSE_KEY="<your-license-key>"
   ```

   Restart Visual Studio after setting the variables so that the environment values are available to the application.

5. Run the project.

> Never commit API keys or license keys to source control. The application reads credentials from environment variables and skips service setup when required values are missing.

## Using the AI features

Select the AI assistant or use the prompt area in the Smart DataGrid, then enter a natural-language question. The sample includes these suggestions:

- "Which orders have a payment status of Not Paid?"
- "Which customers have placed the most orders?"
- "What are the orders shipped to Brazil?"
- "What is the total quantity of products ordered across all orders?"

You can also enter prompts such as:

- "Sort the Quantity column"
- "Show orders with a quantity greater than 25"
- "Group the grid by Payment Status"

Requests that contain `delete` are deliberately canceled and display a warning message.

## Project structure

- `App.xaml.cs` - Applies the Windows 11 light theme, registers the Syncfusion license, and configures Azure OpenAI.
- `MainWindow.xaml` - Declares the Smart DataGrid, columns, suggestions, and AI options.
- `MainWindow.xaml.cs` - Blocks delete-related assist requests.
- `Model/OrderInfo.cs` - Defines the order data model.
- `ViewModel/ViewModel.cs` - Generates demo order data and provides AI suggestions.
- `AIFeatures.gif` - Demonstrates the sample AI features.

## Azure OpenAI configuration

The application creates an `AzureOpenAIClient`, obtains the chat client for the configured deployment, and registers it with the Syncfusion AI services in `App.xaml.cs`.

```csharp
AzureOpenAIClient azureClient = new AzureOpenAIClient(
    new Uri(endpoint),
    new ApiKeyCredential(apiKey));

IChatClient chatClient = azureClient
    .GetChatClient(deployment)
    .AsIChatClient();

SyncfusionAIExtension.Services.AddSingleton<IChatClient>(chatClient);
SyncfusionAIExtension.ConfigureSyncfusionAIServices();
```
