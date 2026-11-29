using System.Net;

namespace Genocs.Microservice.Template.Application.Common.Exceptions;

public class ConflictException(string message) : CustomException(message, null, HttpStatusCode.Conflict);
