using System;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class VietmapSearchResponseData
    {
        public string code { get; set; }
        public string message { get; set; }
        public VietmapData data { get; set; }
        public static implicit operator VietmapSearchResponseData(string v)
        {
            throw new NotImplementedException();
        }
    }

    public class VietmapSearchData
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
    public class VietmapData
    {
        public string Type { get; set; }
        public string License { get; set; }
        public Features[] features { get; set; }
    }

    public class Features
    {
        public string type { get; set; }
        public string Id { get; set; }
        public Geometry geometry { get; set; }
        public Properties properties { get; set; }
    }

    public class Geometry
    {
        public string type { get; set; }
        public double[] coordinates { get; set; }
    }

    public class Properties
    {
        public string layer { get; set; }
        public string name { get; set; }
        public string housenumber { get; set; }
        public string street { get; set; }
        public double distance { get; set; }
        public string label { get; set; }

    }
}