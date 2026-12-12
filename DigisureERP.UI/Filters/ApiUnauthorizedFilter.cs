using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DigisureERP.UI.Filters;
    public class ApiUnauthorizedFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not UnauthorizedAccessException)
                return;

            context.HttpContext.Session.Clear();

            var request = context.HttpContext.Request;

            var returnUrl =
                request.PathBase +
                request.Path +
                request.QueryString;

            context.ExceptionHandled = true;

            context.Result = new RedirectToActionResult(
                "Login",
                "Account",
                new
                {
                    returnUrl = returnUrl
                });
        }
    }
