using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;

using Oracle.ManagedDataAccess.Client;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Providers;

namespace Plugins.ApplicationGateway.Providers
{
    public class F1Context : DataContext
    {
        private static readonly string SchemaName;

        static F1Context()
        {
            SchemaName = PluginSetting.Get(PluginSettingEnum.F1SchemaName);
            SqlQueryDocuments = string.Format(SqlQueryDocuments, SchemaName);
            SqlQueryCIFNumber = string.Format(SqlQueryCIFNumber, SchemaName);
        }

        private F1Context() : base(ConnectionEnum.CAS, DataProviderEnum.Oracle)
        {
            this.Database.CommandTimeout = 60;
        }

        private static readonly string SqlQueryDocuments = @"
            SELECT                                          
                   Documents.ID As DocumentID,
                   Definitions.DESCRIPTION As DocumentName
            FROM
                {0}.LOAN_APPLICATION Applications
            INNER JOIN
                {0}.PARTY Parties
                ON  Applications.ID = Parties.LOAN_APPLICATION_FK
                AND Parties.PARTY_ROLE = 0
            INNER JOIN
                {0}.PARTY_DOCUMENTS PartyDocuments
                ON  PartyDocuments.party = Parties.ID
            INNER JOIN
                {0}.LENDING_DOCUMENT Documents
                ON Documents.ID = PartyDocuments.PARTY_DOCUMENTS
            INNER JOIN 
                {0}.DOCUMENT_DEFINITION Definitions 
                ON Definitions.ID = Documents.PRIMARY_DOCUMENT_DEFINITION
            WHERE 
                Applications.APPLICATION_NUMBER = :ApplicationNumber
        ";

        public static List<F1DocumentData> GetDocuments(string applicationNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            List<F1DocumentData> documents;
            using (F1Context context = new F1Context())
            {
                documents = context.Database
                    .SqlQuery<F1DocumentData>(SqlQueryDocuments, parameters.ToArray())
                    .ToList();
            }

            return documents;
        }


        private static readonly string SqlQueryCIFNumber = 
            "Select ID From {0}.CUSTOMER Where CUSTOMER_NUMBER = :CustomerNumber";

        public static long GetCIFNumber(string customerNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CustomerNumber", customerNumber));

            DbRawSqlQuery<long> result;
            using (F1Context context = new F1Context())
            {
                return context.Database
                    .SqlQuery<long>(SqlQueryCIFNumber, parameters.ToArray())
                    .FirstOrDefault();
            }
        }
    }
}