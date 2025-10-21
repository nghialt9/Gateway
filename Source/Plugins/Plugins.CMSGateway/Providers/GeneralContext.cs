using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;

using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;

namespace Plugins.CMSGateway.Providers
{
    public class GeneralContext : DataContext
    {
        private GeneralContext() : base(ConnectionEnum.General, DataProviderEnum.SqlServer)
        {
        }

        public DbSet<CMSCityData> Cities { get; set; }
        public DbSet<CMSDistrictData> Districts { get; set; }
        public DbSet<CMSWardData> Wards { get; set; }
        public DbSet<NewWardData> NewWards { get; set; }
        public DbSet<Cities> NewCities { get; set; }



        public static List<CMSCityData> GetCities()
        {
            List<CMSCityData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Cities
                    .ToList();
            }

            return result;
        }

        public static CMSCityData GetCity(string cityCode)
        {
            CMSCityData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Cities
                    .FirstOrDefault(item => item.CityCode == cityCode);
            }

            return result;
        }

        public static List<CMSDistrictData> GetDistricts()
        {
            List<CMSDistrictData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Districts
                    .ToList();
            }

            return result;
        }

        public static CMSDistrictData GetDistrict(string districtCode)
        {
            CMSDistrictData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Districts
                    .FirstOrDefault(item => item.DistrictCode == districtCode);
            }

            return result;
        }

        public static List<CMSWardData> GetWards()
        {
            List<CMSWardData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Wards
                    .ToList();
            }

            return result;
        }

        public static CMSWardData GetWard(string wardCode)
        {
            CMSWardData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Wards
                    .FirstOrDefault(item => item.WardCode == wardCode);
            }

            return result;
        }
        // check dia chi moi
        public static bool GetCombineAddressByCode(string pCityCode, string pWardCode)
        {
            string sql = @"
               SELECT 1
                FROM
                    General.dbo.Cities c (nolock)
                    INNER JOIN General.dbo.Wards w (nolock) ON c.CityCode = w.CityCode
                WHERE
                    c.CityCode = @pCityCode
                    AND w.WardCode = @pWardCode
            ";
            SqlParameter[] sqlParamaters = new SqlParameter[]
            {
                    new SqlParameter("@pCityCode", pCityCode),
                    new SqlParameter("@pWardCode", pWardCode),
            };

            using (GeneralContext context = new GeneralContext())
            {
                DbRawSqlQuery<int> entities = context.Database.SqlQuery<int>(sql, sqlParamaters);
                return entities != null && entities.Any();
            }
        }

        public static List<Cities> GetNewCities()
        {
            List<Cities> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NewCities.ToList();
            }

            return result;

        }
        public static List<NewWardData> GetNewWard()
        {
            List<NewWardData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NewWards.ToList();
            }

            return result;

        }

        public static Cities GetNewCity(string cityCode)
        {
            Cities result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NewCities
                    .FirstOrDefault(item => item.CityCode == cityCode);
            }

            return result;
        }

        public static NewWardData GetNewWard(string wardCode)
        {
            NewWardData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NewWards
                    .FirstOrDefault(item => item.WardCode == (wardCode));
            }

            return result;
        }

    }
}