using ITConsulting.DBEngine;
using ITConsulting.Repository.Interfaces.Adminstration;
using ITConsulting.Repository.Interfaces;
using ITConsulting.Repository.Repositorys.Administration;
using ITConsulting.Repository.Repositorys;
using ITConsulting.Service.Interfaces.Administration;
using ITConsulting.Service.Interfaces;
using ITConsulting.Service.Services.Administration;
using ITConsulting.Service.Services;
using ITConsulting.Framework.Helper;
using ITConsulting.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using static ITConsulting.Framework.AuthAPIController;
using System.Reflection;
using System.Text;


namespace ITConsulting.API
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddDIServicesSetup(this IServiceCollection services)
        {
            services.AddControllers();

            // To access the files in web Browsers
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // Sql Server Repository
            services.AddTransient<IDapperHandler, DapperHandler>();

            // Repository
            services.AddTransient<IAuthenticateRepository, AuthenticateRepository>();
            services.AddTransient<IUserDetailsRepository, UserDetailsRepository>();
            services.AddTransient<IMultiFactorAuthRepository, MultiFactorAuthRepository>();


            // Service
            services.AddTransient<IAuthenticateService, AuthenticateService>();
            services.AddTransient<IUserDetailsService, UserDetailsService>();
            services.AddTransient<IMultiFactorAuthService, MultiFactorAuthService>();


            return services;
        }
        public static IServiceCollection AddSessionSetup(this IServiceCollection services)
        {
            services.AddDistributedMemoryCache(); // Adds a default in-memory implementation of IDistributedCache
            services.AddSession(options =>
            {
                options.Cookie.Name = "OfficeAIBot_Session";
                // Set a short timeout for easy testing.
                options.IdleTimeout = TimeSpan.FromHours(24);
                options.Cookie.HttpOnly = true;
                // Make the session cookie essential
                options.Cookie.IsEssential = true;
            });
            return services;
        }
        public static IServiceCollection AddAuthenticationSetup(this IServiceCollection services, IConfiguration configuration)
        {
            var appSettingsSection = configuration?.GetSection("JWTSetting");
            services.Configure<JWTSetting>(appSettingsSection);
            var appSettings = appSettingsSection.Get<JWTSetting>();

            var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(appSettings.SecurityKey));
            var allowOrigin = appSettings.AllowOrigin;
            var allowedOrigins = allowOrigin == "*" ? ["*"] : allowOrigin.Split(",");

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(jwt =>
            {
                jwt.RequireHttpsMetadata = false;
                jwt.SaveToken = true;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = securityKey,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                };
            });

            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins",
                    builder =>
                    {
                        if (allowedOrigins.Contains("*"))
                        {
                            builder.AllowAnyOrigin();
                        }
                        else
                        {
                            builder.WithOrigins(allowedOrigins);
                        }
                        builder.AllowAnyMethod()
                               .AllowAnyHeader();
                    });
            });

            services.AddControllers();
            return services;
        }

        private static readonly string[] separator = ["GO"];
        public static IServiceCollection SetupScriptMigration(this IServiceCollection? services, IConfiguration configuration)
        {
            if (services != null)
            {
                try
                {
                    var appSettingsSection = configuration?.GetSection("JWTSetting");
                    services.Configure<JWTSetting>(appSettingsSection);

                    JWTSetting? appSettings = appSettingsSection.Get<JWTSetting>();
                    string? ScriptPath = appSettings.ScriptPath;

                    // read files list in the folder path
                    string[] files = Directory.GetFiles(ScriptPath.ToString(), "*.sql");

                    object? LastScriptUpdate = services.BuildServiceProvider().GetService<IDapperHandler>().ExecuteScalar("SELECT top 1 isnull(ScriptNoEnd,0)  FROM [dbo].[MigrationHistory] order by 1 desc");

                    string FirstFilesName = "";
                    string LastFilesName = "";
                    string LastScriptNo = "";
                    // read files one by one and execute the script
                    foreach (string file in files)
                    {
                        FileInfo file1 = new FileInfo(file);
                        string currentScriptNo = file1.Name.Replace("Script_", "").Replace(".sql", "").Replace("_", "").ToString();
                        if (string.IsNullOrEmpty(currentScriptNo))
                        {
                            currentScriptNo = "100";
                        }
                        // convert string to int and check the script no is greater than last script no
                        if (int.Parse(currentScriptNo) > int.Parse(LastScriptUpdate.ToString()))
                        {
                            string script = File.ReadAllText(file);
                            // split the script and get the script no
                            string[] scriptlist = script.Split(separator, StringSplitOptions.None);
                            //get the scrip using for loop
                            foreach (string scriptitem in scriptlist)
                            {
                                try
                                {
                                    if (string.IsNullOrEmpty(scriptitem))
                                    {
                                        continue;
                                    }

                                    services.BuildServiceProvider().GetService<IDapperHandler>().ExecuteScript(scriptitem);
                                }
                                catch (Exception wx)
                                {
                                    new ErrorLog().WriteLog(wx);
                                }
                            }
                            if (FirstFilesName == "")
                            {
                                FirstFilesName = file1.Name;
                            }

                            LastFilesName = LastFilesName + ";" + file1.Name;
                            LastScriptNo = currentScriptNo;
                        }

                        // move the file to archive folder
                        // file1.MoveTo(file.Replace(file1.Name, "/Archive/" + file1.Name));
                        // services.BuildServiceProvider().GetService<ISQLServerHandler>().ExecuteScript(script);
                    }

                    string scripts = "INSERT INTO dbo.MigrationHistory (ScriptNoStart,ScriptNoEnd,ScriptName,ListOfScriptFileName) VALUES ("
                        + (int.Parse(LastScriptUpdate.ToString()) + 1).ToString() + "," + LastScriptNo + ",'" + FirstFilesName + "','" + LastFilesName + "');";

                    services.BuildServiceProvider().GetService<IDapperHandler>().ExecuteScript(scripts);
                }
                catch (Exception ex)
                {
                    new ErrorLog().WriteLog(ex);
                }
            }
            return services;
        }


    }
}

