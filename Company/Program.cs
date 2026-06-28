
using AspNetCoreRateLimit;
using Company.Configuration;
using Company.Extentions;
using Company.Filters;
//using Microsoft.AspNetCore.Mvc;
using Company.Logger;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Options;
//using Company.Formatter; 
//using Microsoft.Extensions;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

NewtonsoftJsonPatchInputFormatter GetJsonPatchInputFormatter() =>
    new ServiceCollection().AddLogging().AddMvc().AddNewtonsoftJson().Services.BuildServiceProvider()
    .GetRequiredService<IOptions<MvcOptions>>().Value.InputFormatters.OfType<NewtonsoftJsonPatchInputFormatter>().First();

builder.Services.AddScoped<ValidationFilterAttribute>();
builder.Services.ConfigureDataShaper();
builder.Services.AddControllers(config =>
{
    config.RespectBrowserAcceptHeader = true;
    config.ReturnHttpNotAcceptable = true;
    // config.SuppressModelStateInvalidFilter = true;
    config.InputFormatters.Insert(0, GetJsonPatchInputFormatter());
    config.CacheProfiles.Add("120Duration", new CacheProfile { Duration = 120 });
}).AddXmlDataContractSerializerFormatters().AddCustomCSVFormatter().ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureSqlContext(builder.Configuration);
builder.Services.ConfigureCors();
builder.Services.ConfigureResponseCaching();
builder.Services.ConfigureHttpCacheHeader();
//  ”ÃÌ· RepositoryManager
builder.Services.ConfigureRepositoryManager();

builder.Services.ConfigureServiceManager();
builder.Services.ConfigureLoggerManager();
builder.Services.ConfigureEmployeeLinks();
builder.Services.AddCustomMediaType();
builder.Services.ConfigureVersioning();
builder.Services.AddScoped<ValidateMediaTypeAttribute>();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddMemoryCache();
builder.Services.ConfigureRateLimitingOptions();
builder.Services.AddHttpContextAccessor();
builder.Services.ConfigureIdentity();
builder.Services.AddAuthentication();
builder.Services.ConfigureJWT(builder.Configuration);


var app = builder.Build();

var logger = app.Services.GetRequiredService<ILoggerManager>();
app.ConfigureExceptionHandler(logger);


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseDeveloperExceptionPage();
app.UseIpRateLimiting();
app.UseHttpsRedirection();
app.UseCors("CorsPolicy");
app.UseResponseCaching();
//app.UseAuthorization();
app.UseHttpCacheHeaders();
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();
app.Run();
