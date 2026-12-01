using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SmartSupport.Api.Infrastructure.Http;
using SmartSupport.Api.Infrastructure.MultiTenancy;
using SmartSupport.BuildingBlocks.MultiTenancy;
using SmartSupport.BuildingBlocks.Security;
using SmartSupport.Chat.Infrastructure;
using SmartSupport.Identity.Infrastructure;
using SmartSupport.Identity.Infrastructure.Options;
using SmartSupport.KnowledgeBase.Infrastructure.DependencyInjection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
	options.AddPolicy("SmartAppPolicy", policy =>
	{
		policy
		.WithOrigins("http://localhost:4200")
		.AllowAnyHeader()
		.AllowAnyMethod();
	});
});

var jwtSettings = builder.Configuration
	.GetSection("Jwt")
	.Get<JwtOptions>()
	?? throw new InvalidOperationException(
		"JWT configuration is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) ||
	Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < 32)
{
	throw new InvalidOperationException(
		"JWT SecretKey must be at least 32 bytes for HS256.");
}

// API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Tenant context (resolved only from validated JWT claims)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentTenant, CurrentTenant>();

// Modules
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddKnowledgeBase(builder.Configuration);
builder.Services.AddChatModule(builder.Configuration);

// Swagger
builder.Services.AddSwaggerGen(options =>
{
	options.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "SmartSupport API",
		Version = "v1"
	});

	options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Enter JWT Access Token"
	});

	options.AddSecurityRequirement(document =>
		new OpenApiSecurityRequirement
		{
			[new OpenApiSecuritySchemeReference("Bearer", document)] = []
		});
});

// JWT Authentication
builder.Services
	.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.MapInboundClaims = false;

		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,

			ValidIssuer = jwtSettings.Issuer,
			ValidAudience = jwtSettings.Audience,

			IssuerSigningKey = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),

			NameClaimType = SmartSupportClaimTypes.Name,
			ClockSkew = TimeSpan.Zero
		};
	});

// Authorization
builder.Services.AddAuthorizationBuilder()
	.AddPolicy(SmartSupportPolicies.TenantUser, policy => policy
		.RequireAuthenticatedUser()
		.RequireClaim(SmartSupportClaimTypes.TenantId)
		.RequireClaim(SmartSupportClaimTypes.UserId))
	.AddPolicy(SmartSupportPolicies.TenantAdmin, policy => policy
		.RequireAuthenticatedUser()
		.RequireClaim(SmartSupportClaimTypes.TenantId)
		.RequireClaim(SmartSupportClaimTypes.UserId)
		.RequireClaim(SmartSupportClaimTypes.IsTenantAdmin, "true", "True"));

var app = builder.Build();

// HTTP Pipeline
app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("SmartAppPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
