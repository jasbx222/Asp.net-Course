namespace MyApi.Extantions;

    using Microsoft.AspNetCore.Mvc;
    using MyApi.Data;
    using MyApi.Models;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public static class ClaimsExtantion{
    public static string GetUserId(this ClaimsPrincipal user)
        {
var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return userId;
        }

}

