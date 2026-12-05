using Architecture.Application.UseCases.Security.User.Models.DTOs;

namespace Architecture.Application.UseCases.Security.User.Handlers.Queries.ReadAllUsers;

public class ReadAllUsersQuery : QueryList<UserDTO>
{
    public string Query { get; set; }
    public int Take { get; set; }
    public int Skip { get; set; }
    public ReadAllUsersQuery(string query, int take, int skip)
    {
        Query = query;
        Take = take;
        Skip = skip;
    }
}
