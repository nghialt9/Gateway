using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    public class F1ApplicationStepData
    {
        //[Column("USERNAME")]
        public string UserName { get; set; }
        //[Column("EMAIL")]
        public string Email { get; set; }
        //[Column("STAGEDATETIME")]
        public DateTime StageDateTime { get; set; }
        //[Column("STAGENAME")]
        public string StageName { get; set; }
    }
}
