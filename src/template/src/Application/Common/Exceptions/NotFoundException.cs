using System.Net;

namespace Genocs.Microservice.Template.Application.Common.Exceptions;

public class NotFoundException(string message) : CustomException(message, null, HttpStatusCode.NotFound);
