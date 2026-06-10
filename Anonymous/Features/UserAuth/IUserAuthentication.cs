using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Features.UserAuth
{
    public interface IUserAuthentication
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto request);
        Task<bool> CheckUniqueUsername(string username);
        Task<int> DeleteUser(Guid userId);
    }
}
