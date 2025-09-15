using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationDocumentRequestData
    {
        public ApplicationDocumentRequestData()
        {
            Images = new List<ImageData>();
        }
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }

        /// <summary>
        ///     URL/Base64
        /// </summary>
		public string DocumentContent { get; set; }
        public List<string> DocumentContents { get; set; }

        public int SortOrder { get; set; }

        public bool IsDownloadFile => IsPortableDocumentFormat 
            ? File != null && File.Length > 0 
            : Image != null;

        public bool IsHasByteFile => Images.Count > 0;

        [IgnoreDataMember] 
        public ImageData Image { get; set; }

        [IgnoreDataMember]
        public List<ImageData> Images { get; set; }

        [IgnoreDataMember]
        public byte[] File { get; set; }

        [IgnoreDataMember]
        public bool IsPortableDocumentFormat => FunctionBase.GetFileExtension(DocumentContent) 
            .EndsWith(FileExtensionEnum.PDF, StringComparison.OrdinalIgnoreCase);
    }
}