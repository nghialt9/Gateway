using ServiceGateway.Library.Global;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    public class RestrictionsHistoryGroupData
    {
        public RestrictionsHistoryGroupData()
        {
            Data = new List<RestrictionsHistoryData>();
        }
        public string Key { get; set; }
        public List<RestrictionsHistoryData> Data { get; set; }
    }
}