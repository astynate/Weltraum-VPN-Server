using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using Weltraum.Core.Dependencies.Services.Internal.Helpers;
using System.ComponentModel.DataAnnotations;

namespace Weltraum.Services.Internal.Services
{
    public class SerializationHelper : ISerializationHelper
    {
        public string SerializeWithCamelCase(object obj)
        {
            var serializerSettings = new JsonSerializerSettings();
           
            serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            serializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            return JsonConvert.SerializeObject(obj, serializerSettings);
        }
    }
}