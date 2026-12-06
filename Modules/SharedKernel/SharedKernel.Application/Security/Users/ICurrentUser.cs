using System;
using System.Collections.Generic;
using System.Text;

namespace SharedKernel.Application.Security.Users
{
    /// <summary>
    /// The contract which defines the current authenticated user information
    /// </summary>
    public interface ICurrentUser
    {
        bool IsAuthenticated { get; }
        long UserId { get; }
    }
}
