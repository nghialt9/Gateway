using System.Collections.Generic;

namespace Plugins.PaymentGateway.Enum
{
    public static class BVBankCodeEnum
    {
        #region Connect

        public const string ErrorCode0 = "0";
        public const string ErrorCode1 = "1";
        public const string ErrorCode999 = "999";
        public const string ErrorCode1000 = "1000";
        public const string ErrorCode1001 = "1001";
        public const string ErrorCode1002 = "1002";
        public const string ErrorCode1003 = "1003";
        public const string ErrorCode1004 = "1004";
        public const string ErrorCode1005 = "1005";
        public const string ErrorCode2001 = "2001";
        public const string ErrorCode2002 = "2002";
        public const string ErrorCode2003 = "2003";
        public const string ErrorCode2004 = "2004";
        public const string ErrorCode2006 = "2006";
        public const string ErrorCode2008 = "2008";
        public const string ErrorCode2009 = "2009";
        public const string ErrorCode2010 = "2010";
        public const string ErrorCode2012 = "2012";
        public const string ErrorCode2014 = "2014";
        public const string ErrorCode2016 = "2016";
        public const string ErrorCode2017 = "2017";
        public const string ErrorCode2020 = "2020";
        public const string ErrorCode2201 = "2201";
        public const string ErrorCode01 = "01";
        public const string ErrorCode03 = "03";
        public const string ErrorCode04 = "04";
        public const string ErrorCode05 = "05";
        public const string ErrorCode12 = "12";
        public const string ErrorCode13 = "13";
        public const string ErrorCode14 = "14";
        public const string ErrorCode15 = "15";
        public const string ErrorCode21 = "21";
        public const string ErrorCode25 = "25";
        public const string ErrorCode30 = "30";
        public const string ErrorCode34 = "34";
        public const string ErrorCode39 = "39";
        public const string ErrorCode41 = "41";
        public const string ErrorCode43 = "43";
        public const string ErrorCode51 = "51";
        public const string ErrorCode151 = "151";
        public const string ErrorCode53 = "53";
        public const string ErrorCode54 = "54";
        public const string ErrorCode55 = "55";
        public const string ErrorCode57 = "57";
        public const string ErrorCode58 = "58";
        public const string ErrorCode59 = "59";
        public const string ErrorCode61 = "61";
        public const string ErrorCode62 = "62";
        public const string ErrorCode63 = "63";
        public const string ErrorCode64 = "64";
        public const string ErrorCode65 = "65";
        public const string ErrorCode68 = "68";
        public const string ErrorCode75 = "75";
        public const string ErrorCode76 = "76";
        public const string ErrorCode84 = "84";
        public const string ErrorCode85 = "85";
        public const string ErrorCode89 = "89";
        public const string ErrorCode90 = "90";
        public const string ErrorCode91 = "91";
        public const string ErrorCode92 = "92";
        public const string ErrorCode94 = "94";
        public const string ErrorCode96 = "96";
        public const string ErrorCode97 = "97";

        #endregion

        #region Query Status

        public const string ErrorCode2109 = "2109";
        public const string ErrorCode2110 = "2110";

        #endregion

        #region Inquiry

        public const string ErrorCode2151 = "2151";
        public const string ErrorCode2152 = "2152";
        public const string ErrorCode2153 = "2153";
        public const string ErrorCode2154 = "2154";

        #endregion

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            { ErrorCode0    , "Hệ thống đang xử lý giao dịch. Gọi querystatus để kiểm tra trạng thái giao dịch"},
            { ErrorCode1    , "Thành công"},
            { ErrorCode999  , "Lỗi tại hệ thống Gateway"},
            { ErrorCode1000 , "Lỗi tại hệ thống Gateway"},
            { ErrorCode1001 , "Lỗi tại hệ thống Gateway"},
            { ErrorCode1002 , "Lỗi tại hệ thống Gateway"},
            { ErrorCode1003 , "Lỗi tại hệ thống Gateway"},
            { ErrorCode1004 , "Lỗi tại hệ thống Gateway"},
            { ErrorCode1005 , "Lỗi tại hệ thống Gateway"},
            { ErrorCode2001 , "Request Url không hợp lệ"},
            { ErrorCode2002 , "Thời gian giao dịch hết hạn, chỉ xử lý giao dịch trong vòng 2 phút"},
            { ErrorCode2003 , "Tham số Time trong request không hợp lệ"},
            { ErrorCode2004 , "IP/Host TGTT không được chấp nhận"},
            { ErrorCode2006 , "Trùng request ID"},
            { ErrorCode2008 , "Chữ ký số không hợp lệ (Null/empty)"},
            { ErrorCode2009 , "Sai chữ ký số"},
            { ErrorCode2010 , "Giao dịch không hỗ trợ"},
            { ErrorCode2012 , "Mã giao dịch không hợp lệ (Null/empty)"},
            { ErrorCode2014 , "Mã merchant không hợp lệ (Null/empty)"},
            { ErrorCode2016 , "Request data không hợp lệ (Null/empty)"},
            { ErrorCode2017 , "Request data sai format"},
            { ErrorCode2020 , "Mã đổi tác không tồn tại"},
            { ErrorCode2201 , "Số tiền GD vượt quá số tiền tối đa cho mỗi GD"},
            { ErrorCode01   , "Giao dịch này bị từ chối bởi ngân hàng phát hành (NHPH) thẻ và NHPH thẻ đề nghị chủ thẻ liên hệ với NHPH"},
            { ErrorCode03   , "Thẻ không được cho phép giao dịch với loại MCC này"},
            { ErrorCode04   , "Thẻ đã bị thu hồi"},
            { ErrorCode05   , "Lỗi trong việc xử lý giao dịch"},
            { ErrorCode12   , "Giao dịch không hợp lệ"},
            { ErrorCode13   , "Giá trị giao dịch không hợp lệ"},
            { ErrorCode14   , "Số TK/thẻ không hợp lệ"},
            { ErrorCode15   , "Không tìm thấy ngân hàng phát hành"},
            { ErrorCode21   , "Thẻ cần kích hoạt lại"},
            { ErrorCode25   , "Không có giao dịch gốc, đề nghị liên hệ với NHPH"},
            { ErrorCode30   , "Lỗi định dạng thông điệp"},
            { ErrorCode34   , "Thẻ giả mạo, thu hồi thẻ"},
            { ErrorCode39   , "Tài khoản thanh toán tính dụng không hợp lệ"},
            { ErrorCode41   , "Thẻ đã được khách hàng thông báo bị mất, thu hồi thẻ"},
            { ErrorCode43   , "Thẻ đã được khách hàng báo là bị mất cấp, thu hồi thẻ"},
            { ErrorCode51   , "Số dư không đủ để thực hiện thanh toán"},
            { ErrorCode151  , "Số dư không đủ để thực hiện thanh toán"},
            { ErrorCode53   , "Tài khoản tiết kiệm không hợp lệ"},
            { ErrorCode54   , "Thẻ hết hạn"},
            { ErrorCode55   , "Sai PIN/OTP"},
            { ErrorCode57   , "Loại thẻ này không được phép sử dụng giao dịch hiện tại"},
            { ErrorCode58   , "NHPH không cho phép thẻ này duco975 thực hiện tại loại thiết bị hiện tại"},
            { ErrorCode59   , "Từ chối giao dịch do có nghi ngờ giả mạo"},
            { ErrorCode61   , "Số tiền giao dịch vượt quá giới hạn cho phép"},
            { ErrorCode62   , "Thẻ đang giao dịch tại khu vực không được cho phép"},
            { ErrorCode63   , "Lỗi trong việc xử lý liên quan đến an toàn bảo mật"},
            { ErrorCode64   , "Giá trị giao dịch không chính xác so với giao dịch gốc"},
            { ErrorCode65   , "Vượt quá giới hạn số lần rút tiền"},
            { ErrorCode68   , "Giao dịch time-out, Chờ đối soát"},
            { ErrorCode75   , "Vượt quá số lần cho phép nhập sai PIN/OTP"},
            { ErrorCode76   , "Tài khoản không hợp lệ"},
            { ErrorCode84   , "Xác thực giá trị ARQC lỗi"},
            { ErrorCode85   , "NHPH từ chối No CVM, yêu cầu nhập PIN"},
            { ErrorCode89   , "NH phát lệnh không kết nối được Napas"},
            { ErrorCode90   , "Hệ thống của NHPH đang trong quá trình xử lý cuối ngày, đề nghị thực hiện giao dịch sau"},
            { ErrorCode91   , "Không thể kết nối được với NHPH"},
            { ErrorCode92   , "Kết nối mạng không sẵn sàng"},
            { ErrorCode94   , "Giao dịch bị lặp lại"},
            { ErrorCode96   , "Hệ thống chuyển mạch NAPAS có xự cố"},
            { ErrorCode97   , "Đối tác không phản hồi trả sau 15 giây"},
            { ErrorCode2109 , "Mã giao dịch tham chiếu không hơp lệ"},
            { ErrorCode2110 , "Không tìm thấy giao dịch tham chiếu"},
            { ErrorCode2151 , "Số tài khoản không hợp lệ (Null/Empty)"},
            { ErrorCode2152 , "Số tài khoản và số thẻ không hợp lệ (Null/Empty)"},
            { ErrorCode2153 , "Mã ngân hàng không hợp lệ (Null/Empty)"},
            { ErrorCode2154 , "Thông tin onus không hợp lệ (Null/Empty)"},
        };

        public static string GetDescription(string stage)
        {
            if (string.IsNullOrWhiteSpace(stage))
            {
                return string.Empty;
            }

            return Descriptions.ContainsKey(stage) ? Descriptions[stage] : Descriptions[ErrorCode0];
        }
    }
}
