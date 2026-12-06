    using Microsoft.AspNetCore.Diagnostics;

    namespace BookingApi.Exceptions
    {
        public class GlobalExceptionHandler : IExceptionHandler
        {
            public async ValueTask<bool> TryHandleAsync(
                HttpContext httpContext,
                Exception exception,
                CancellationToken cancellationToken)
            {
                switch (exception)
                {
                
                    case BadRequestException:
                        httpContext.Response.StatusCode = 400;
                        break;
                    case UnauthorizedException:
                        httpContext.Response.StatusCode = 401;
                        break;
                    case ForbiddenException:
                        httpContext.Response.StatusCode = 403;
                        break;
                    case NotFoundException:
                        httpContext.Response.StatusCode = 404;
                        break;
                    case EmailInUseException:
                        httpContext.Response.StatusCode = 409;
                        break;
                    case ConflictException:
                        httpContext.Response.StatusCode = 409;
                        break;
                    default:
                            return false;
                }

                await httpContext.Response.WriteAsJsonAsync(new { error = exception.Message }, cancellationToken);
                return true;
            }   
        }
    }