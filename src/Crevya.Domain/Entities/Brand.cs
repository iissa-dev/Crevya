using Crevya.Domain.Common;
using Crevya.Domain.Enums;

namespace Crevya.Domain.Entities;

public class Brand : BaseEntity
{
    public Guid UserId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string TargetAudience { get; private set; } = string.Empty;

    public ToneOfVoice ToneOfVoice { get; private set; } = ToneOfVoice.Casual;

    public ContentLanguage ContentLanguage { get; private set; } = ContentLanguage.JordanianArabic;

    private Brand() { }

    public static Result<Brand> Create(
        Guid userId,
        string name,
        string description,
        string targetAudience,
        ToneOfVoice toneOfVoice,
        ContentLanguage contentLanguage)
    {
        if (userId == Guid.Empty)
            return Result.Failure<Brand>(new Error("InvalidUserId", "User id cannot be empty.", ErrorType.Validation));

        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Brand>(new Error("InvlaidToken", "name Cannot be empty.", ErrorType.Validation));

        if (string.IsNullOrWhiteSpace(description))
            return Result.Failure<Brand>(new Error("InvlaidToken", "description Cannot be empty.", ErrorType.Validation));

        if (string.IsNullOrWhiteSpace(targetAudience))
            return Result.Failure<Brand>(new Error("InvlaidToken", "targetAudience Cannot be empty.", ErrorType.Validation));

        var brand = new Brand
        {
            UserId = userId,
            Name = name,
            Description = description,
            TargetAudience = targetAudience,
            ToneOfVoice = toneOfVoice,
            ContentLanguage = contentLanguage
        };

        return Result.Success(brand);
    }
}
