using FluentValidation;

namespace api.Filters;

public class ValidationFilter<T> : IEndpointFilter
{
    private readonly IValidator<T> _validator;

    public ValidationFilter(IValidator<T> validator)
    {
        _validator = validator;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var arg = context.Arguments.OfType<T>().FirstOrDefault();
        if (arg is not null)
        {
            var result = await _validator.ValidateAsync(arg);
            if (!result.IsValid)
                return Results.BadRequest(result.Errors.Select(e => e.ErrorMessage));
        }
        return await next(context);
    }
}