using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDTO.TransferDTO
{
    public class RequestDTO
    {
        public string Action { get; set; } = "";
        public string? Payload { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    }
    public enum RequestAction
    {
        DTA_Login,
        DTA_Register,
        DTA_ForgotPassword,
        GetBooks,
        GetBookDetails,
        BorrowBook,
        ReturnBook,
        GetUserInfo,
        UpdateUserInfo
    }
}
