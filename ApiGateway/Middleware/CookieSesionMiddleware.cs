namespace ApiGateway.Middleware
{
    /// <summary>
    /// El frontend envía el JWT en la cookie HttpOnly "ss_sesion" (la crea Auth en el login).
    /// Aquí se copia al header Authorization: así el Gateway lo valida y los microservicios
    /// lo reciben igual que antes, sin cambiar nada en ellos.
    /// </summary>
    public class CookieSesionMiddleware
    {
        public const string NombreCookie = "ss_sesion";

        private readonly RequestDelegate _next;

        public CookieSesionMiddleware(RequestDelegate next) => _next = next;

        public Task InvokeAsync(HttpContext context)
        {
            if (string.IsNullOrEmpty(context.Request.Headers.Authorization)
                && context.Request.Cookies.TryGetValue(NombreCookie, out var token)
                && !string.IsNullOrWhiteSpace(token))
            {
                context.Request.Headers.Authorization = $"Bearer {token}";
            }

            return _next(context);
        }
    }
}
