using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Omu.StoreAwesome.WebUI.Controllers;

namespace Omu.StoreAwesome.Tests
{
    [TestFixture]
    public class JsonLogsReader
    {
        [Test]
        public void Deser()
        {
            var str2 = "{\"Timestamp\":\"2024-02-15T12:55:03.9797576+02:00\",\"Level\":\"Information\",\"MessageTemplate\":\"User profile is available. Using '{FullName}' as key repository and Windows DPAPI to encrypt keys at rest.\",\"Properties\":{\"FullName\":\"C:\\\\Users\\\\Val\\\\AppData\\\\Local\\\\ASP.NET\\\\DataProtection-Keys\",\"EventId\":{\"Id\":63,\"Name\":\"UsingProfileAsKeyRepositoryWithDPAPI\"},\"SourceContext\":\"Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager\"}}";
            
            var obj = JsonConvert.DeserializeObject<JObject>(str2);
            var obj2 = JsonConvert.DeserializeObject<LogItem>(str2);            

        }
    }
}