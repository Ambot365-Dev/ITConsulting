using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Framework
{
    public class AuthAPIController
    {
        public static class Property
        {
            public const string APIController = "api/[controller]/[action]";
            public const string AllowOrigin = "AllowOrigin";
        }
        public static class SwaggerModuleDoc
        {
            public const string OfficeAIBotAdministration = "OfficeAIBot.Administration";
            public const string OfficeAIBotWebSiteRequest = "OfficeAIBot.WebSiteRequest";
            public const string OfficeAIBotCustomers = "OfficeAIBot.Customers";
            public const string OfficeAIBotDocumentLibrary = "OfficeAIBot.DocumentLibrary";
            public const string OfficeAIBotAuth = "OfficeAIBot.Auth";
            public const string OfficeAIBotCommon = "OfficeAIBot.Common";
            public const string OfficeAIBotSupportTicket = "OfficeAIBot.SupportTicket";
            public const string OfficeAIBotInvoice = "OfficeAIBot.Invoice";
            public const string OfficeAIBotInvoiceItem = "OfficeAIBot.InvoiceItem";
            public const string OfficeAIBotService = "OfficeAIBot.BotService";
            public const string OfficeAIBotServiceManager = "OfficeAIBot.ServiceManager";
            public const string OfficeAIBotDashboards = "OfficeAIBot.OfficeAIBotDashboards";
            public const string OfficeAIBotSalesLead = "OfficeAIBot.SalesLead";
            public const string OfficeAIBotCEOUtils = "OfficeAIBot.CEOUtils";
        }
        public static class InputType
        {
            public const string ApplicationJson = "application/json";
            public const string Text = "Text";
        }
    }
}
