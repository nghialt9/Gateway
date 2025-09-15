using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class DocumentQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            var f1Documents = ApplicationBusiness.GetDocuments(GetFieldValue(PluginFieldEnum.ApplicationNumber));

            if (f1Documents != null)
            {
                List<Dictionary<string, string>> documents = new List<Dictionary<string, string>>();
                foreach (var f1Document in f1Documents)
                {
                    Dictionary<string, string> document = new Dictionary<string, string>();
                    document.Add("Id", f1Document.DocumentID.ToString());
                    document.Add("PrimaryDocument", "");
                    document.Add("Description", f1Document.DocumentName);
                    documents.Add(document);
                }
                ResponseCode = ResponseEnum.Success;
                Content = documents;
                return;
            }
        }
    }
}