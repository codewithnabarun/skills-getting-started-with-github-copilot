using System.Diagnostics.CodeAnalysis;

namespace Calculator;

[ExcludeFromCodeCoverage]
public sealed record ErrorResponse(string ErrorCode, string Message);