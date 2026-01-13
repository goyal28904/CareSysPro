using InfrastructrureLayer;
using InfrastructureLayer;
using InterfaceLayer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Features;
using static System.Net.Mime.MediaTypeNames;

namespace AdminPanel
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // all origin
            services.AddCors(options =>
            {
                options.AddPolicy(name: "MyAllowSpecificOrigins", // Define a named policy
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:7052/",
                                           "https://localhost:7052/") // Specify allowed origins
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            services.Configure<FormOptions>(x =>
            {
                x.ValueCountLimit = 10000;
                x.ValueLengthLimit = int.MaxValue;
                x.MultipartBodyLengthLimit = int.MaxValue;
                x.MultipartHeadersLengthLimit = int.MaxValue;
                x.MemoryBufferThreshold = int.MaxValue;
            });
            services.AddMvc(options =>
            {
                options.EnableEndpointRouting = false;
            });
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Auth/Index";
                options.LogoutPath = "/Auth/Logout";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });

            services.AddControllers();
            services.AddResponseCompression();
            services.AddResponseCaching();
            services.AddDistributedMemoryCache();

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20); // idle timeout
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            services.AddHttpContextAccessor();
            services.AddControllersWithViews().AddRazorRuntimeCompilation();

            //Error log service
            services.Add(new ServiceDescriptor(typeof(IErrorLogContext), new ErrorLogContext()));
            //Dropdown service
            services.Add(new ServiceDescriptor(typeof(IDropdownContext), new DropdownContext(new ErrorLogContext())));
            //Auth service
            services.Add(new ServiceDescriptor(typeof(IAuthContext), new AuthContext(new ErrorLogContext())));           
            //User service
            services.Add(new ServiceDescriptor(typeof(IUserContext), new UserContext(new ErrorLogContext())));
            //Master service
            services.Add(new ServiceDescriptor(typeof(IMasterContext), new MasterContext(new ErrorLogContext())));
            //Admin service
            services.Add(new ServiceDescriptor(typeof(IAdminContext), new AdminContext(new ErrorLogContext())));
            //Tenant(Care Provider) service
            services.Add(new ServiceDescriptor(typeof(ITenantContext), new TenantContext(new ErrorLogContext())));
        }

        public void Configure(IApplicationBuilder app, Microsoft.AspNetCore.Hosting.IHostingEnvironment env)
        {
            // Configure the HTTP request pipeline.
            if (env.IsDevelopment())
            {
                //app.UseDirectoryBrowser();
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseSession();
            app.UseStaticFiles();
            app.UseCookiePolicy();
            app.UseRouting();
            app.UseCors("MyAllowSpecificOrigins");
            app.UseResponseCaching();
            StaticHttpContextAccessor.Helpers.AppContext.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Auth}/{action=Index}/{id?}");
            });
        }
    }
}
