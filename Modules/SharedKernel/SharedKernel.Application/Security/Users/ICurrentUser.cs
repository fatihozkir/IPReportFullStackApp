using System;
using System.Collections.Generic;
using System.Text;

namespace SharedKernel.Application.Security.Users
{
    public interface ICurrentUser
    {
        bool IsAuthenticated { get; }
        long UserId { get; }
    }
}
