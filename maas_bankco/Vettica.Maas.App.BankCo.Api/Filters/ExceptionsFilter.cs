using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Vettica.Maas.App.BankCo.Business.Exceptions;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;

namespace Vettica.Maas.App.BankCo.Api.Filters
{
    /// <summary>
    /// ExceptionsFilter
    /// </summary>
    public class ExceptionsFilter : IExceptionFilter
    {
        /// <summary>
        /// OnException
        /// </summary>
        /// <param name="context"></param>
        public void OnException(ExceptionContext context)
        {
            var errorDetail = SetDataError(context);

            context.Result = new ObjectResult(errorDetail);
            context.HttpContext.Response.StatusCode = errorDetail.ErrorCode;
        }


        private GenericResponseDto SetDataError(ExceptionContext context)
        {
            var exceptionType = context.Exception.GetType();

            switch (exceptionType.Name)
            {
                case nameof(BusinessException):
                    {
                        var ex = (BusinessException)context.Exception;
                        return new GenericResponseDto
                        {
                            HttpCode = (ex.Code != 0 ? ex.Code : StatusCodes.Status400BadRequest).ToString(),
                            ErrorCode = ex.Code != 0 ? ex.Code : StatusCodes.Status400BadRequest,
                            Mensaje = ex.Message,
                            HttpMessage = ex.Message,
                            MoreInformation = ex.StackTrace.Substring(0, ex.StackTrace.Length > 512 ? 512 : ex.StackTrace.Length),
                            Ok = false
                        };
                    }

                case nameof(ArgumentException):
                    {
                        var ex = (ArgumentException)context.Exception;
                        return new GenericResponseDto
                        {
                            HttpCode = StatusCodes.Status422UnprocessableEntity.ToString(),
                            ErrorCode = StatusCodes.Status422UnprocessableEntity,
                            Mensaje = ex.Message,
                            HttpMessage = ex.Message,
                            MoreInformation = ex.StackTrace.Substring(0, ex.StackTrace.Length > 512 ? 512 : ex.StackTrace.Length),
                            Ok = false
                        };
                    }

                case nameof(AutoMapperMappingException):
                    {
                        var ex = (AutoMapperMappingException)context.Exception;
                        return new GenericResponseDto
                        {
                            HttpCode = StatusCodes.Status422UnprocessableEntity.ToString(),
                            ErrorCode = StatusCodes.Status422UnprocessableEntity,
                            Mensaje = ex.Message,
                            HttpMessage = ex.Message,
                            MoreInformation = ex.StackTrace.Substring(0, ex.StackTrace.Length > 512 ? 512 : ex.StackTrace.Length),
                            Ok = false
                        };
                    }
                default:
                    return new GenericResponseDto
                    {
                        HttpCode = StatusCodes.Status422UnprocessableEntity.ToString(),
                        ErrorCode = StatusCodes.Status500InternalServerError,
                        Mensaje = context.Exception.Message,
                        HttpMessage = context.Exception.Message,
                        MoreInformation = context.Exception.StackTrace.Substring(0, context.Exception.StackTrace.Length > 512 ? 512 : context.Exception.StackTrace.Length),
                        Ok = false
                    };

            }
        }
    }
}
