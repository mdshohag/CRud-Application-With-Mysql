using CRudApplicationWithMysql.RepositoryLayer;
using CRudApplicationWithMysql.ServiceLayer;

namespace CRudApplicationWithMysql
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            #region Dependecncy Injection

            services.AddScoped<ICRudApplicationSL, CrudApplicationSL>();
            services.AddScoped<ICrudApplicationRL, CrudApplicationRL>();

            #endregion

            #region Swagger

            services.AddSwaggerGen();

            #endregion

        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                
            });


        }
    }

}
