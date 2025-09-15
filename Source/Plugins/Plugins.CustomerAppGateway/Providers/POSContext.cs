using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

using Plugins.CustomerAppGateway.Models;

namespace Plugins.CustomerAppGateway.Providers
{
    public class POSContext : PluginContext
    {
        private static string SqlSearchBranches = @"
            Select 
	            BranchName = Branch.Name,
                BranchAddress = MapAddress.Street + ', ' + MapAddress.Ward + ', ' + MapAddress.District + ', ' + MapAddress.Province,
                Latitude = Convert(Varchar, MapAddress.Latitude),
                Longitude = Convert(Varchar, MapAddress.Longitude),
                LogoUrl = '',
	            LinkUrl = '',
	            IsRedirect = Convert(BIT, 0)
            From Branch With(NoLock)
            Inner Join MapAddress With(NoLock)
            On Branch.AddressId = MapAddress.Id
            Where	
	            @CityCode In ('', CityCode)
            And @DistrictCode In ('', DistrictCode)            
            And 1 = 
	            Case
		            When @BranchName = '' Then 1
		            When [Name] Like N'%' + @BranchName + '%' Collate Latin1_General_CI_AI Then 1
		            Else 0
	            End
            And 1 = 
	            Case
		            When @Street = '' Then 1
		            When Street Like N'%' + @Street + '%' Collate Latin1_General_CI_AI Then 1
		            Else 0
	            End
            Order By Branch.ID
            Offset (@PageIndex * @PageCount) ROWS FETCH NEXT (@PageCount) ROWS ONLY
        ";

        private static string SqlSearchPartners = @"
            SELECT
	            BranchName = [Partner].[Name],
                BranchAddress = '',
                Latitude = '',
                Longitude = '',
	            LogoUrl = LogoUrl,		
	            LinkUrl = RedirectUrl,
	            IsRedirect = Convert(BIT, 1)
            FROM [Partner] WITH(NOLOCK)
            WHERE PartnerTypeId = 1 -- Điểm thanh toán
            ORDER BY [Partner].Id
            Offset (@PageIndex * @PageCount) ROWS FETCH NEXT (@PageCount) ROWS ONLY
        ";

        public static List<POSData> Search(POSSearchData posSearch)
        {
            string sql;
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("PageIndex", posSearch.PageIndex));
            parameters.Add(new SqlParameter("PageCount", posSearch.PageCount));

            if (posSearch.BranchType == 0)
            {
                parameters.Add(new SqlParameter("Street", posSearch.Street));
                parameters.Add(new SqlParameter("CityCode", posSearch.City));
                parameters.Add(new SqlParameter("DistrictCode", posSearch.District));
                parameters.Add(new SqlParameter("BranchName", posSearch.BrandName));

                sql = POSContext.SqlSearchBranches;
            }
            else
            {
                sql = POSContext.SqlSearchPartners;
            }
            
            List<POSData> result;
            using (POSContext context = new POSContext())
            {
                result = context.Database
                    .SqlQuery<POSData>(sql, parameters.ToArray())
                    .ToList();
            }

            return result;
        }
    }
}