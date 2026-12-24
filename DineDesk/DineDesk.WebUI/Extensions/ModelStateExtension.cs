using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json.Linq;

namespace DineDesk.WebUI.Extensions
{
    public static class ModelStateExtension
    {
        public static void AddApiErrors(this ModelStateDictionary modelState, string jsonContent)
        {
            if(string.IsNullOrWhiteSpace(jsonContent))
            {
                modelState.AddModelError(string.Empty, "İşlem sırasında bir doğrulama hatası oluştu.");
                return;
            }

            try
            {
                var jsonObject = JObject.Parse(jsonContent);
                var errorsToken = jsonObject["errors"] ?? jsonObject["Errors"];

                if(errorsToken is JObject errorsObj)
                {
                    foreach(var prop in errorsObj.Properties())
                    {
                        foreach(var message in prop.Value)
                        {
                            modelState.AddModelError(prop.Name, message.ToString());
                        }
                    }
                }
                else if(errorsToken is JArray errorsArray)
                {
                    foreach(var item in errorsArray)
                    {
                        if(item.Type == JTokenType.Object)
                        {
                            var key = item["propertyName"]?.ToString() ?? item["PropertyName"]?.ToString() ?? string.Empty;
                            var msg = item["errorMessage"]?.ToString() ?? item["ErrorMessage"]?.ToString() ?? string.Empty;
                            modelState.AddModelError(key, msg);
                        }
                        else
                        {
                            modelState.AddModelError(string.Empty, item.ToString());
                        }
                    }
                }
            }
            catch
            {
                modelState.AddModelError(string.Empty, jsonContent);
            }
        }
    }
}
