using System;
using System.Collections.Generic;
using System.Text;

namespace SharedKernel.Security.DTOs.AccessTokens
{
    public sealed record AccessTokenResult(string Token, DateTimeOffset ExpiresAtUtc);
}
