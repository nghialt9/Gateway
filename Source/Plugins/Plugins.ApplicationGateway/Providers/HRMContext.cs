using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class HRMContext : DataContext
    {
        private HRMContext() : base(ConnectionEnum.HRM)
        {
            this.Database.CommandTimeout = 60;
        }

        public static bool VerifyStaff(string identityNumber, string phoneNumber)
        {
            string sql = "Select TrangThai From [dbo].[FCGetCardLoanRequestByIdCardOrPhone](@IdentityNumber, @PhoneNumber) where TrangThai != 'NV'";
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("IdentityNumber", identityNumber));
            parameters.Add(new SqlParameter("PhoneNumber", phoneNumber));

            string result;
            using (HRMContext context = new HRMContext())
            {
                result = context.Database
                    .SqlQuery<string>(sql, parameters.ToArray()).FirstOrDefault();
            }

            return FunctionBase.IsNullOrWhiteSpace(result) == false;
        }

        private static string SqlStaffQuery = @"
            SELECT top 1
                MaNV EmployeeID
	            ,HoTen FullName
                , CASE WHEN cards.GioiTinh=N'Nam' THEN 'MALE' WHEN cards.GioiTinh=N'Nữ' THEN 'FEMALE' ELSE '' END Gender
                , REPLACE(NgaySinh, '-', '') BirthDay
                , SDT PhoneNumber
                , CompanyEmail Email
                , Cmnd IdentityNumber
                , CmndCu OldIdentityNumber
                , REPLACE(NgayCapCmnd, '-', '') IssueDate
                , CASE WHEN CHARINDEX(N'CTCCS', NoiCapCmnd) > 0 OR CHARINDEX(N'CỤC CS', NoiCapCmnd) > 0 OR CHARINDEX(N'CỤC CẢNH SÁT', NoiCapCmnd) > 0 THEN N'CCS' ELSE NoiCapCmnd END IssuePlace
                , CASE WHEN TinhTrangHonNhan=N'Đã có gia đình' THEN 'Married' WHEN TinhTrangHonNhan=N'Độc thân' THEN 'Single' ELSE 'other' END MaritalStatus
                , CAST(SoNguoiPhuThuocTaiChinh AS INT) NumberOfDependents
                , 'nhan_vien_vietcredit' KhachHangVietCredit
                , 'cn_hcm' ClcCtvVietCredit
                , CASE WHEN TrinhDo IN (N'Tiến sĩ', N'Thạc sĩ') THEN 'POST-GRADUATION' WHEN TrinhDo=N'Đại học' THEN 'GRADUATION' WHEN TrinhDo=N'Cao đẳng' THEN 'PHD' WHEN TrinhDo=N'Trung cấp' THEN 'Primary' ELSE 'HSC' END Education
                , 0 ResidentTimeYear
                , 1 ResidentTimeMonth
                , 'Other' ResidentHouseType
                , N'Công ty Tài chính Cổ phần Tín Việt' CompanyName
                , 'Aut Body' CompanyType
                , '02862858185' CompanyPhoneNumber
                , REPLACE(REPLACE(REPLACE(SUBSTRING(bacluong, 1, CHARINDEX(' ', bacluong)), 'G', ''), '-', ''), 'R', '') NetSalary
                , CASE WHEN CHARINDEX('G1-', BacLuong) > 0 OR CHARINDEX('G2-', BacLuong) > 0  OR CHARINDEX('G3-', BacLuong) > 0  OR CHARINDEX('G4-', BacLuong) > 0  OR CHARINDEX('G5-', BacLuong) > 0  OR CHARINDEX('G5-', BacLuong) > 0 THEN N'Ban giám đốc/board of director'
                WHEN CHARINDEX('G7-', BacLuong) > 0 OR CHARINDEX('G8-', BacLuong) > 0 THEN N'Trưởng phòng/manager/deputy manager'
                WHEN CHARINDEX('G9-', BacLuong) > 0 OR CHARINDEX('G10-', BacLuong) > 0 THEN N'Trưởng bộ phận/team leader'
                WHEN CHARINDEX('G11-', BacLuong) > 0 THEN N'Chuyên viên/senior officer'
                ELSE N'Nhân viên/junior officer'
                END JobTitle
                , PhongBan Department
                , CASE
                WHEN LoaiHopDong=N'Hợp đồng xác định thời hạn' THEN N'Bằng hoặc lớn hơn 1 năm - Equal or more than 1 year'
                WHEN LoaiHopDong=N'Hợp đồng không xác định thời hạn' THEN N'Không xác định thời hạn - Permanent'
                ELSE N'Hợp đồng thử việc hoặc học việc - Temporary'
                END LabourContractType
                , CAST(FLOOR(SoNamLamViec) AS INT) YearInJob
                , CAST(SoThangLamViec AS INT)  % 12 MonthInJob
                , CAST(FLOOR(SoNamLamViec) AS INT) YearInProfession
                , CAST(SoThangLamViec AS INT)  % 12 MonthInProfession
                , N'Lương chuyển khoản ngân hàng có BHXH - Bank transfer salary with Insurance' IncomeType
                , N'Lương cố định' SalaryType
                , 30 SalaryDay
                , CASE WHEN CHARINDEX(N'MIPEC Tower', DiaChiCongTac) > 0 THEN N'{""Street"":""Tầng 17, tòa nhà MIPEC Tower, 229"",""WardCode"":"""",""DistrictCode"":""006"",""CityCode"":""01""}' ELSE N'{""Street"":""Tầng 09, tòa nhà Dreamplex 195, 195 Điện Biên Phủ"",""WardCode"":""26938"",""DistrictCode"":""765"",""CityCode"":""79""}' END CompanyAddress
                , CAST(CAST(MaxCardLoanAmount AS DECIMAL) AS BIGINT) RequestLimit
                , 'Office Address' CardDeliveryAddress
                , N'{""Street"":""' + DiaChiHienTai + '"",""WardCode"":""' + DiaChiHienTai_PhuongXa + '"",""DistrictCode"":""' + DiaChiHienTai_QuanHuyen + '"",""CityCode"":""' + DiaChiHienTai_TinhThanh + '""}' AlternativeAddress
	            , N'{""Street"":""' + cards.DiaChiHoKhau + '"",""WardCode"":""' + DiaChiHoKhau_PhuongXa + '"",""DistrictCode"":""' + DiaChiHoKhau_QuanHuyen + '"",""CityCode"":""' + DiaChiHoKhau_TinhThanh + '""}' HomeAddress
                , ISNULL((SELECT TOP 1 N'{""Relationship"":""' + CASE WHEN QuanHe=N'Bố' THEN 'Father' WHEN QuanHe=N'Mẹ' THEN 'Mother' WHEN QuanHe=N'Vợ' THEN 'Spouse' WHEN QuanHe=N'Anh trai' OR QuanHe=N'Em trai' THEN 'Brother/Anh em' WHEN QuanHe=N'Chị gái' OR QuanHe=N'Em gái' THEN 'Sister/Chị em' WHEN QuanHe=N'Con trai' THEN 'Son/Con trai' WHEN QuanHe=N'Con gái' THEN 'Daughter/Con gái' END  + '"",""FullName"":""' + HoTenNguoiThan + '""}' [References]
                    FROM vw_relative
                    WHERE SoDtNguoiThan IS NOT NULL), '') [References]
            FROM [FCGetCardLoanRequestByIdCardOrPhone](@IdentityNumber, @PhoneNumber) cards
            join vw_relative re
            on re.MSNV = cards.MANV
            WHERE cards.TrangThai='DLV'";

        public static HRMStaffData QueryStaff(string phoneNumber, string identityNumber)
        {
            List<object> parameters = new List<object>
            {
                new SqlParameter("PhoneNumber", phoneNumber),
                new SqlParameter("IdentityNumber", identityNumber)
            };

            HRMStaffData result;
            using (HRMContext context = new HRMContext())
            {
                result = context.Database
                .SqlQuery<HRMStaffData>(SqlStaffQuery, parameters.ToArray()).FirstOrDefault();
            }

            return result;
        }
    }  
}