namespace VOMS.Web.Routing
{
    public static class IdentityAreaRoutes
    {
        public static void MapIdentityAreaRoutes(this IEndpointRouteBuilder endpoints)
        {

            endpoints.MapControllerRoute(
                name: "login",
                pattern: "login",
                defaults: new { area = "Identity", controller = "Account", action = "Login" });




        }
    }
}
