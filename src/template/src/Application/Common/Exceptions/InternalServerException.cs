using System.Net;

namespace Genocs.Microservice.Template.Application.Common.Exceptions;

public class InternalServerException(string message, List<string>? errors = default) : CustomException(message, errors, HttpStatusCode.InternalServerError);
