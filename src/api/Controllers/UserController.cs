using api.Models.DTOs.Requests;
using api.Models.DTOs.Responses;
using api.Services.Interfaces;

namespace api.Controllers;

public static class UserController
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/user").WithTags("User");

        // Swagger API Reference
        group.MapPost("/register", RegisterImpl)
            .WithName("RegisterUser")
            .WithSummary("ユーザー登録")
            .WithDescription("新しいユーザーを登録します。")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .Produces<string>(StatusCodes.Status400BadRequest);

        group.MapGet("/list", GetAllUsersImpl)
            .WithName("GetAllUsers")
            .WithSummary("ユーザー一覧情報取得")
            .WithDescription("登録済みのユーザー一覧を返します。")
            .Produces<IEnumerable<UserResponse>>(StatusCodes.Status200OK);

        group.MapGet("/search", GetUserByEmailImpl)
            .WithName("GetUserByEmail")
            .WithSummary("メールアドレスによるユーザー検索")
            .WithDescription("メールアドレスを指定してユーザー情報を取得します。")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .Produces<string>(StatusCodes.Status400BadRequest)
            .Produces<string>(StatusCodes.Status404NotFound);

        return app;
    }

    // Endpoint Implementation
    private static IResult RegisterImpl(RegisterUserRequest request, IUserService userService)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName))
        {
            return Results.BadRequest("メールアドレス、名、姓は必須です。");
        }

        var user = userService.RegisterUser(request);
        var location = $"/api/user/search?email={Uri.EscapeDataString(user.Email)}";
        return Results.Created(location, user);
    }

    private static IResult GetAllUsersImpl(IUserService userService)
    {
        return Results.Ok(userService.GetAllUsers());
    }

    private static IResult GetUserByEmailImpl(string email, IUserService userService)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Results.BadRequest("メールアドレスは必須です。");
        }

        var user = userService.GetUserByEmail(email);
        if (user is null)
        {
            return Results.NotFound($"メールアドレス {email} のユーザーが見つかりません。");
        }

        return Results.Ok(user);
    }
}
