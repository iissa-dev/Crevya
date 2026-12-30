namespace Crevya.Domain.Common.Dtos;

public sealed record AiGenerationResult(
    string Content,
    AiTelemetry Telemetry);
