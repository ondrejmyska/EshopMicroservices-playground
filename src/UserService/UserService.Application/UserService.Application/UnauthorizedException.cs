namespace UserService.Application;

public class UnauthorizedException(string message) : Exception(message);