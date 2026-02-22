using System;

namespace Persons.WebApi;

public class ConnectionStringException(string message) : Exception(message);