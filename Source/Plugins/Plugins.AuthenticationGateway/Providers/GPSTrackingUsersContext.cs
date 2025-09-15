using System.Collections.Generic;
using System.Linq;
using Plugins.AuthenticationGateway.Models;

namespace Plugins.AuthenticationGateway.Providers
{
    public class GPSTrackingUsersContext : NewHRMContext
    {
        #region Query
        private const string QueryGetUserByCondition = @"
            SELECT 
                [EmployeeId],
                [FullName],
                [Sex],
                [Birthday],
                [Mobile],
                [UserName],
                [WorkLocationProvince],
                [PhotoUrl]
            FROM[NewHRM].[dbo].[{0}]
            where 
                {1} = '{2}'
                and EmployeeStatusId != 'NV'
        ";

        private const string QueryGetUserByEmployeeId = @"
            SELECT 
                [EmployeeId],
                [FullName],
                [Sex],
                [Birthday],
                [Mobile],
                [UserName],
                [WorkLocationProvince],
                [PhotoUrl],
                [CodeNumber],
                [OfficialDate],
                [EmployeeStatusName],
                [DateOffWork],
                [DepartmentName0],
                [JobPositionName],
                [TitleName],
                [Manager0]
            FROM[NewHRM].[dbo].[{0}]
            where 
                EmployeeId = {1} 
                and EmployeeStatusId != 'NV'
        ";

        private const string QueryGetUsers = @"
            SELECT 
                [EmployeeId],
                [FullName],
                [Sex],
                [Birthday],
                [Mobile],
                [UserName],
                [WorkLocationProvince],
                [PhotoUrl]
            FROM[NewHRM].[dbo].[{0}]
            WHERE EmployeeStatusId != 'NV'
            ORDER BY FullName";
        #endregion

        public static GPSTrackingUserData GetAccountByUserName(string userName, bool isAdmin)
        {
            GPSTrackingUserData saleAccount;
            using (NewHRMContext context = new NewHRMContext())
            {
                string sql = isAdmin ? 
                    string.Format(QueryGetUserByCondition, "vw_Employee_DSM_DVML", "UserName", userName)
                    : string.Format(QueryGetUserByCondition, "vw_EmployeeAndManager_DVML", "UserName",  userName);

                saleAccount = context.Database
                    .SqlQuery<GPSTrackingUserData>(sql)
                    .FirstOrDefault();
            }

            return saleAccount;
        }
        public static GPSTrackingUserFullData GetAccountByEmployeeId(int employeeId, bool isAdmin)
        {
            GPSTrackingUserFullData saleAccount;
            using (NewHRMContext context = new NewHRMContext())
            {
                string sql = isAdmin ?
                    string.Format(QueryGetUserByEmployeeId, "vw_Employee_DSM_DVML", employeeId)
                    : string.Format(QueryGetUserByEmployeeId, "vw_EmployeeAndManager_DVML", employeeId);

                saleAccount = context.Database
                    .SqlQuery<GPSTrackingUserFullData>(sql)
                    .FirstOrDefault();
            }

            return saleAccount;
        }
        public static List<GPSTrackingUserData> GetListSales(GPSTrackingListUsersData queryData, bool isAdmin)
        {
            List<GPSTrackingUserData> listSales;
            using (NewHRMContext context = new NewHRMContext())
            {
                string sql = isAdmin ?
                    string.Format(QueryGetUsers, "vw_Employee_DSM_DVML")
                    : string.Format(QueryGetUsers, "vw_EmployeeAndManager_DVML");

                listSales = context.Database
                    .SqlQuery<GPSTrackingUserData>(sql)
                    .ToList();
            }

            return listSales;
        }
        public static List<GPSTrackingUserData> QueryListByUserAdmin(string userName)
        {
            List<GPSTrackingUserData> listSales;
            using (NewHRMContext context = new NewHRMContext())
            {
                string sql = string.Format(
                    QueryGetUserByCondition, "vw_EmployeeAndManager_DVML", "Manager0", userName);

                listSales = context.Database
                    .SqlQuery<GPSTrackingUserData>(sql)
                    .ToList();
            }

            return listSales;
        }
    }
}