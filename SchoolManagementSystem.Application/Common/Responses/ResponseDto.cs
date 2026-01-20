using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Common.Responses
{
    public class ResponseDto<T> : ResponseDtoBase
    {
        public T Data { get; set; }
        public static ResponseDto<T> Success(T data, string message = "")
        {
            return new ResponseDto<T>
            {
                IsSuccess = true,
                Data = data,
                Message = message,
                ErrorCode = ErrorCode.None
            };
        }

        public static ResponseDto<T> Error(ErrorCode errorCode, string message = "")
        {
            return new ResponseDto<T>
            {
                IsSuccess = false,
                Data = default,
                Message = message,
                ErrorCode = errorCode
            };
        }
    }
}
