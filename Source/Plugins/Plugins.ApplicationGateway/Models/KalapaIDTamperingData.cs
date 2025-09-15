using System;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class KalapaIDTamperingData
    {
        public ErrorInfo Error { get; set; }
        public string Session { get; set; }
        public IdCardInfo IdCardInfo { get; set; }

        [JsonProperty("qr_code")]
        public QRCode QRCode { get; set; }
        public string Verify { get; set; }
        public SelfieCheck SelfieCheck { get; set; }
        public FraudCheck FraudCheck { get; set; }
    }

    public class ErrorInfo
    {
        public ErrorCodeMessage Front { get; set; }
        public ErrorCodeMessage Back { get; set; }
        public ErrorCodeMessage Selfie { get; set; }
        public ErrorCodeMessage Antifraud { get; set; }
    }

    public class ErrorCodeMessage
    {
        public int? Code { get; set; }
        public string Message { get; set; }
    }

    public class IdCardInfo
    {
        public string Birthday { get; set; }
        public string DOI { get; set; }
        public string Ethnicity { get; set; }
        public string Features { get; set; }
        public string Home { get; set; }
        [JsonProperty("id_number")]
        public string IdNumber { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string POI { get; set; }
        public string Religion { get; set; }
        public string Resident { get; set; }
        public string Type { get; set; }
        [JsonProperty("home_entities")]
        public HomeEntities HomeEntities { get; set; }
        [JsonProperty("resident_entities")]
        public ResidentEntities ResidentEntities { get; set; }
    }

    public class Verify
    {
        public IdCardInfo IdCardInfo { get; set; }
        public bool? Verified { get; set; }
        public object AdditionalInfo { get; set; }
    }

    public class HomeEntities
    {
        public string District { get; set; }
        public string Province { get; set; }
        public string Ward { get; set; }
    }
    public class ResidentEntities
    {
        public string District { get; set; }
        public string Province { get; set; }
        public string Ward { get; set; }
        public string Unknown { get; set; }
    }
    public class SelfieCheck
    {
        [JsonProperty("is_matched")]
        public bool IsMatched { get; set; }
        [JsonProperty("matching_score")]
        public int? MatchingScore { get; set; }
    }
    public class FraudCheck
    {
        public FraudCheckData Data { get; set; }
    }
    public class FraudCheckData
    {
        public string Decision { get; set; }
        public List<DataRule> Rules { get; set; }
    }
    public class DataRule
    {
        public string Code { get; set; }
        public RuleInfo Info { get; set; }
        public string Description { get; set; }
        [JsonProperty("description_vi")]
        public string DescriptionVi { get; set; }
        [JsonProperty("is_pass")]
        public int? IsPass { get; set; }
    }
    public class RuleInfo
    {
        public int? Level { get; set; }
        public int? Sensitivity { get; set; }
    }
    public class QRCode
    {
        [JsonProperty("decoded_text")]
        public string DecodedText { get; set; }

        [JsonProperty("verify")]
        public string Verify { get; set; }
    }
}