using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace VOMS.API.Services
{
    public static class JwtTokenBearerConfigurationExtensions
    {
        public static void AddJwtTokenBearerAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            // AddSwaggerGen Method

            services.AddSwaggerGen(

                options =>
                {
                    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                    {
                        Title = "VOMS API",
                        Version = "v1",
                        Description = "Vehicle Operations Management System API"
                    });

                    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.ApiKey,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        Description = "Input Your Bearer Token In This Format - Bearer { your token here } To Access This Api"
                    });

                    options.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                             new OpenApiSecurityScheme{

                                 Reference = new OpenApiReference
                                 {
                                     Type = ReferenceType.SecurityScheme,
                                     Id = "Bearer",
                                 },

                                 In = ParameterLocation.Header,
                                 Name = "Authorization",
                                 Scheme = "Bearer",
                             },

                            new List<string>()
                        },


                    });
                });



            //AddAuthentication Method



            services.AddSingleton<TokenValidationParameters>(provider =>
            {
                var config = provider.GetRequiredService<IConfiguration>();
                return new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = config["JwtSettings:Issuer"],
                    ValidAudience = config["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JwtSettings:Key"]!))
                };
            });

            // 🔹 Step 2: Authentication (this will auto-use TokenValidationParameters above)
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer((options) =>
            {
                var sp = services.BuildServiceProvider();
                var tokenParams = sp.GetRequiredService<TokenValidationParameters>();

                options.RequireHttpsMetadata = false;
                options.SaveToken = false;
                options.TokenValidationParameters = tokenParams;

                options.Events = new JwtBearerEvents()
                {
                    OnAuthenticationFailed = context =>
                    {
                        context.NoResult();
                        context.Response.StatusCode = 500;
                        context.Response.ContentType = "text/plain";
                        return context.Response.WriteAsync(context.Exception.ToString());
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "text/plain";
                        return context.Response.WriteAsync("User Unauthorized");
                    },
                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = 403;
                        context.Response.ContentType = "text/plain";
                        return context.Response.WriteAsync("Access is Denied Due To Insufficient Permissions");

                    }
                };

            }

            );



        }


    }
}