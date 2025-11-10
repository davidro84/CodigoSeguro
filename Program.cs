using CodigoSeguro.Data;
using CodigoSeguro.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

/*
 * APLICACIÓN WEB SEGURA - CODIGO SEGURO
 * =====================================
 * 
 * Esta aplicación implementa las mejores prácticas de seguridad según OWASP Top 10 2021.
 * 
 * CONTROLES DE SEGURIDAD IMPLEMENTADOS:
 * 
 * 1. OWASP A01:2021 - Broken Access Control
 *    - Autenticación JWT con roles (Admin/User)
 *    - Autorización basada en roles con políticas
 *    - Endpoints protegidos con [Authorize]
 * 
 * 2. OWASP A02:2021 - Cryptographic Failures
 *    - Contraseñas hasheadas con BCrypt (WorkFactor 12)
 *    - JWT firmado con HMAC-SHA256
 *    - HSTS habilitado para forzar HTTPS
 *    - No almacenamiento de datos sensibles en texto plano
 * 
 * 3. OWASP A03:2021 - Injection
 *    - Consultas parametrizadas con Entity Framework Core
 *    - Validación y sanitización de entrada con InputValidationService
 *    - AntiXSS para prevención de Cross-Site Scripting
 * 
 * 4. OWASP A04:2021 - Insecure Design
 *    - Principio de privilegio mínimo
 *    - Manejo global de excepciones
 *    - No exposición de detalles de implementación
 * 
 * 5. OWASP A05:2021 - Security Misconfiguration
 *    - Headers de seguridad (X-Frame-Options, X-Content-Type-Options, CSP)
 *    - Configuración segura por defecto
 *    - Ocultación de detalles del servidor
 * 
 * 6. OWASP A07:2021 - Identification and Authentication Failures
 *    - Rate limiting (10 req/min por endpoint)
 *    - JWT con expiración (60 minutos)
 *    - BCrypt para contraseñas (resistente a rainbow tables)
 *    - Logging de intentos de autenticación
 * 
 * 7. OWASP A09:2021 - Security Logging and Monitoring Failures
 *    - Logging detallado de eventos de seguridad
 *    - Auditoría de autenticación y autorización
 *    - Registro de intentos fallidos
 */

var builder = WebApplication.CreateBuilder(args);

// OWASP A01:2021 – Broken Access Control
// OWASP A05:2021 – Security Misconfiguration
// Add services to the container with security headers
builder.Services.AddControllersWithViews();

// OWASP A07:2021 – Identification and Authentication Failures
// Registrar servicios de autenticación
builder.Services.AddScoped<IAuthService, AuthService>();

// OWASP A07:2021 – Authentication
// Configurar autenticación JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey no configurada");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

// OWASP A01:2021 – Autorización por roles
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserOrAdmin", policy => policy.RequireRole("User", "Admin"));
});

// OWASP A07:2021 – Identification and Authentication Failures
// Rate Limiting para prevenir ataques de fuerza bruta
builder.Services.AddRateLimiter(options =>
{
    // Política global
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));
    
    // Política nombrada "fixed" para los controladores
    options.AddFixedWindowLimiter("fixed", options =>
    {
        options.PermitLimit = 10;
        options.Window = TimeSpan.FromMinutes(1);
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.QueueLimit = 0;
    });
});

// OWASP A03:2021 – Injection
// Configure Database con cadena de conexión segura
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=CodigoSeguro.db"));

// OWASP A09:2021 – Security Logging and Monitoring Failures
// Configurar logging detallado
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

var app = builder.Build();

// Crear la base de datos automáticamente
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

// OWASP A05:2021 – Security Misconfiguration
// Configure the HTTP request pipeline con headers de seguridad
app.Use(async (context, next) =>
{
    // OWASP A05: Security Headers
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Content-Security-Policy"] = 
        "default-src 'self'; script-src 'self' 'unsafe-inline' 'unsafe-hashes'; style-src 'self' 'unsafe-inline'; img-src 'self' data:;";
    
    // OWASP A02:2021 – Cryptographic Failures
    // Strict-Transport-Security - HSTS (HTTP Strict Transport Security)
    // Fuerza a los navegadores a usar siempre HTTPS
    if (context.Request.IsHttps)
    {
        context.Response.Headers["Strict-Transport-Security"] = 
            "max-age=31536000; includeSubDomains; preload";
    }
    
    await next();
});

// OWASP A04:2021 – Insecure Design
// Manejo global de excepciones sin exponer detalles sensibles
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
    // Aplicar HSTS también en desarrollo
    app.UseHsts();
}

// IMPORTANTE: Redirigir todo el tráfico HTTP a HTTPS
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// OWASP A07: Rate Limiting
app.UseRateLimiter();

// OWASP A07: Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
