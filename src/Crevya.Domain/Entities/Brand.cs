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
            return Result.Failure<Brand>(BrandErrors.InvalidUserId);

        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Brand>(BrandErrors.EmptyName);

        if (string.IsNullOrWhiteSpace(description))
            return Result.Failure<Brand>(BrandErrors.EmptyDescription);

        if (string.IsNullOrWhiteSpace(targetAudience))
            return Result.Failure<Brand>(BrandErrors.EmptyTargetAudience);

        var brand = new Brand
        {
            UserId = userId,
            Name = name.Trim(),
            Description = description.Trim(),
            TargetAudience = targetAudience.Trim(),
            ToneOfVoice = toneOfVoice,
            ContentLanguage = contentLanguage
        };

        return Result.Success(brand);
    }
}

