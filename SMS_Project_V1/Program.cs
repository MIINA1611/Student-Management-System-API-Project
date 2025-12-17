
using Microsoft.AspNetCore.Identity;
using System;
using Microsoft.EntityFrameworkCore;
using myProject.Domain.Model;
using myProject.Infurastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using myProject.Infurastructure.Repository;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using myShop.Infurastructure.Initialize;
using SMS_Project_V1.Infurastructure.Initialize;

namespace SMS_Project_V1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(option =>
                {
                    option.SuppressModelStateInvalidFilter = true;
                });
            builder.Services.AddDbContext<SMS_ProjectAppDpContext>(option =>
            {
                option.UseSqlServer(
                    builder.Configuration.GetConnectionString("SMS_Project_Key"),
                    sqlServerOptions => sqlServerOptions.EnableRetryOnFailure() 
                );
            });
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });
            //===============================================================
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>().
                                          AddEntityFrameworkStores<SMS_ProjectAppDpContext>();
            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:Audience"],
                    ValidIssuer = builder.Configuration["JWT:Issuer"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
                };
            }); ;
            //===============================================================
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();    
            builder.Services.AddScoped<IDBInitializer, DBInitializer>();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

                // ????? ???? ????? (Authorize) ?? Swagger
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
            });
            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                string[] roleNames = { Helper.Admin, Helper.Student, Helper.Instructor };

                foreach (var roleName in roleNames)
                {
                    var roleExist = await roleManager.RoleExistsAsync(roleName);
                    if (!roleExist)
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                }
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                var adminEmail = "minaaymn3748@gmail.com"; 
                var adminPassword = "Admin123*"; 

                var adminUser = await userManager.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    var user = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        Firstname = "Mina",
                        Lastname = "Ayman",
                        EmailConfirmed = true,
                        PhoneNumber = "01287002879" 
                    };

                    var createResult = await userManager.CreateAsync(user, adminPassword);

                    if (createResult.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, Helper.Admin);
                    }
                }
            }       

                app.UseSwagger();
                app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseCors("MyPolicy");
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }

    }
}
