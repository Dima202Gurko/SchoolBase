using System.Security.Claims;

namespace SchoolBase.Infrastructure.Auth
{
    public static class HttpContextExtensions
    {
        public static string? GetUserId(this HttpContext context) =>
            context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public static string? GetUserRole(this HttpContext context) =>
            context.User?.FindFirst(ClaimTypes.Role)?.Value;

        public static bool IsManager(this HttpContext context) =>
            context.GetUserRole() == "Manager";

        public static bool IsStudent(this HttpContext context) =>
            context.GetUserRole() == "Student";

        public static int? GetStudentId(this HttpContext context)
        {
            var claim = context.User?.FindFirst("StudentId")?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }
    }
}
