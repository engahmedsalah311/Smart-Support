using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Application.Interfaces
{
    public interface IRefreshTokenGenerator
    {
        string GenerateToken();
        string HashToken(string token);
    }
}
