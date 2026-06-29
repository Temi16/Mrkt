using Mrkt.Contracts.Models.Auth;
using Mrkt.Domain.Entities;

namespace Mrkt.Application.Mapping;

public static class UserMappings
{
    public static UserInfo ToUserInfo(this User user) =>
        new(user.Id, user.FullName, user.Email, user.Phone, user.Role);
}
