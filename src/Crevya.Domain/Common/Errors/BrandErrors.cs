namespace Crevya.Domain.Common.Errors;

public static class BrandErrors
{
    public static readonly Error InvalidUserId =
        new("Brand.InvalidUserId", "User id cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyName =
        new("Brand.EmptyName", "Brand name cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyDescription =
        new("Brand.EmptyDescription", "Brand description cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyTargetAudience =
        new("Brand.EmptyTargetAudience", "Brand target audience cannot be empty.", ErrorType.Validation);

    public static readonly Error NotFound =
        new("Brand.NotFound", "Brand was not found.", ErrorType.NotFound);
}

