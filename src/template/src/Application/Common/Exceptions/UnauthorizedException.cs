using System.Net;

namespace Genocs.Microservice.Template.Application.Common.Exceptions;

public class UnauthorizedException(string message) : CustomException(message, null, HttpStatusCode.Unauthorized);
