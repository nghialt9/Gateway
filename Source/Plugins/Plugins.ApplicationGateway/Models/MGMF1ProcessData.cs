using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Models
{
    public class MGMF1ProcessData
    {
        public long MGMF1ID { get; set; }

        public long MGMF0ID { get; set; }

        public string MGMCode { get; set; }

        public string MGMCodeHash { get; set; }

        public string FullName { get; set; }

        public string IdentityNumber { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }
        public long ApprovedLimit { get; set; }

        public int Step { get; set; } = MGMStepEnum.Created;

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }

        public string DateGetShare => DateTimeCreate.ToString()
            .ToDateTime(PatternEnum.DateTime)
            .FormatDateTime("dd.MM.yyyy");

        public bool IsRegisteredCard => Step == MGMStepEnum.Approved;
        public string Organization { get; set; }

        /// <summary>
        /// Account of CLC
        /// </summary>
        public string CLCAccount { get; set; }

        public string MGMF0FullName { get; set; }
        public string MGMF0PhoneNumber { get; set; }
        public string MGMF0CIFNumber { get; set; }

    }
}