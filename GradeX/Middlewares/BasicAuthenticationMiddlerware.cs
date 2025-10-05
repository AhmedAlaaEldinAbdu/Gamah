using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GradeX.Api.Middlewares
{
    public class AuthorizeBasicAuthAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string authHeader = context.HttpContext.Request.Headers["Authorization"];
            if (authHeader != null)
            {
                var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

                AuthenticationHeaderValue authHeaderVal = AuthenticationHeaderValue.Parse(authHeader);
                if (authHeaderVal.Scheme.Equals("basic", StringComparison.OrdinalIgnoreCase) && authHeaderVal.Parameter != null)
                {
                    try
                    {
                        Encoding encoding = Encoding.GetEncoding("iso-8859-1");
                        string usernameAndPassword = encoding.GetString(Convert.FromBase64String(authHeaderVal.Parameter));
                        string username = usernameAndPassword.Split(new char[] { ':' })[0];
                        string password = usernameAndPassword.Split(new char[] { ':' })[1];
                        if (username == configuration.GetValue<string>("BasicAuth:UserName")
                            && password == configuration.GetValue<string>("BasicAuth:Password"))
                        {
                            context.HttpContext.Items["BasicAuth"] = true;
                        }
                        else
                        {
                            context.Result = new UnauthorizedResult();
                            return;
                        }    
                    }
                    catch (Exception ex)
                    {
                        context.Result = new UnauthorizedResult();
                        return;
                    }
                }
                else
                {
                    context.Result = new UnauthorizedResult();
                    return;
                }
            }
            else
            {
                context.Result = new UnauthorizedResult();
                return;
            }
        }
    }

}