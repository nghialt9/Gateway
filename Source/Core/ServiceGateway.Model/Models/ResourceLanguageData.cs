using System.Collections.Concurrent;
using System.Collections.Generic;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Model.Models
{
    public class ResourceLanguageData
    {
        private readonly ConcurrentDictionary<string, string> Languages = new ConcurrentDictionary<string, string>();

        public ResourceLanguageData Add(string cultureCode, string content)
        {
            if (string.IsNullOrWhiteSpace(cultureCode) == false)
            {
                Languages.TryAdd(cultureCode, content);
            }

            return this;
        }

        public string Get(string cultureCode)
        {
            if (string.IsNullOrWhiteSpace(cultureCode) ||
                Languages.TryGetValue(cultureCode, out string value) == false)
            {
                Languages.TryGetValue(CultureEnum.English, out value);
            }

            return value;
        }
    }
}