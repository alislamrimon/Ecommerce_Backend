namespace Ecommerce.Api.Extensions
{
    /// <summary>
    /// 
    /// </summary>
    public static class SwaggerConfiguration
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public static WebApplication ConfigureSwagger(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "AgrsApi V1"));
            }
            return app;
        }
    }
}
