namespace Crevya.Domain.Common.Dtos;

public sealed record AiTelemetry(
    string ProviderUsed,
    string ModelUsed,
    int ResponseTimeMs);
