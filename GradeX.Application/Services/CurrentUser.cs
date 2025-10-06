using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;
using Rega.Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Services
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        public Guid Id
        {
            get => Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
            set { }
        }


        public string Auth0Id
        {
            get => User?.FindFirstValue("sub") ?? string.Empty;
            set { }
        }

        public string UserName
        {
            get => User?.FindFirstValue("FullName") ?? string.Empty;
            set { }
        }

        public List<string> PermissionsList
        {
            get => User?.FindAll("Permission").Select(c => c.Value).ToList() ?? new List<string>();
            set { }
        }

        public List<string> Roles
        {
            get => User?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList() ?? new List<string>();
            set { }
        }
    }
}
