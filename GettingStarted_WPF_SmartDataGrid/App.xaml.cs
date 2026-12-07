using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Licensing;
using Syncfusion.SfSkinManager;
using Syncfusion.UI.Xaml.SmartComponents;
using System.ClientModel;
using System.Configuration;
using System.Data;
using System.Net;
using System.Windows;

namespace GettingStarted_WPF_SmartDataGrid
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            SfSkinManager.ApplyThemeAsDefaultStyle = true;
            SfSkinManager.ApplicationTheme = new Theme("Windows11Light");

           // All secrets come from environment variables. Never commit keys.
            string licenseKey = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
            {
                SyncfusionLicenseProvider.RegisterLicense(licenseKey);
            }

            string apiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");
            string endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT");
            string deployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT");

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(deployment))
            {
                MessageBox.Show(
                    "Set AZURE_OPENAI_API_KEY, AZURE_OPENAI_ENDPOINT and AZURE_OPENAI_DEPLOYMENT, then restart. " +
                    "The grid loads, but prompts will not work without an AI service.",
                    "AI service not configured");
                return;
            }

            AzureOpenAIClient azureClient = new AzureOpenAIClient(new Uri(endpoint), new ApiKeyCredential(apiKey));
            IChatClient chatClient = azureClient.GetChatClient(deployment).AsIChatClient();


            SyncfusionAIExtension.Services.AddSingleton<IChatClient>(chatClient);
            SyncfusionAIExtension.ConfigureSyncfusionAIServices();
        }
    }

}
