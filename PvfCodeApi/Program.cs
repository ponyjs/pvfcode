using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using PvfCode.Dot;
using PvfCodeApi.JWTAuthManagement;
using PvfCodeApi.Models.Options;
using PvfCodeApi.Services;
using PvfCodeApi.Services.FluentValidations;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls($"http://*:6888");
// Add services to the container.

//添加jwt验证：
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:Audience"],
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"]))
    };
    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            //此处为权限验证失败后触发的事件
            ////此处代码为终止.Net Core默认的返回类型和数据结果，这个很重要哦，必须
            context.HandleResponse();

            //自定义自己想要返回的数据结果，我这里要返回的是Json对象，通过引用Newtonsoft.Json库进行转换
            var payload = JsonConvert.SerializeObject(new ResultData { Msg = $"登录状态已失效，请重新登录。.{context.Error}" });
            //自定义返回的数据类型
            context.Response.ContentType = "application/json";
            //自定义返回状态码，默认为401 我这里改成 200
            context.Response.StatusCode = StatusCodes.Status200OK;
            //context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            //输出Json数据结果
            await context.Response.WriteAsync(payload);

            //if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            //{
            //    context.Response.Headers.Add("Token-Expired", "true");
            //}
        }
    };
});

//#region JWT

//JwtSetting jwt = new JwtSetting();
////添加策略鉴权模式
//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("Permission", policy => policy.Requirements.Add(new PolicyRequirement()));
//    var defaultAuthorizationPolicyBuilder = new AuthorizationPolicyBuilder(
//                JwtBearerDefaults.AuthenticationScheme);

//    defaultAuthorizationPolicyBuilder =
//        defaultAuthorizationPolicyBuilder.RequireAuthenticatedUser();

//    options.DefaultPolicy = defaultAuthorizationPolicyBuilder.Build();
//})
//.AddAuthentication(s =>
//{
//    //添加JWT Scheme
//    s.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    s.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
//    s.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})

////添加jwt验证：
//.AddJwtBearer(options =>
//{
//    options.SaveToken = true;
//    options.RequireHttpsMetadata = false;
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateLifetime = true,//是否验证失效时间
//        ClockSkew = TimeSpan.FromSeconds(30),

//        ValidateAudience = true,//是否验证Audience
//        ValidAudience = builder.Configuration["JWT:Audience"],
//        //ValidAudience = Const.GetValidudience(),//Audience
//        //这里采用动态验证的方式，在重新登陆时，刷新token，旧token就强制失效了
//        AudienceValidator = (m, n, z) =>
//{
//    return m != null && m.FirstOrDefault().Equals(JwtSetting.ValidAudience);
//},
//        ValidateIssuer = true,//是否验证Issuer
//        ValidIssuer = jwt.Domain,//Issuer，这两项和前面签发jwt的设置一致

//        ValidateIssuerSigningKey = true,//是否验证SecurityKey
//        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecurityKey))//拿到SecurityKey
//    };
//    options.Events = new JwtBearerEvents
//    {
//        OnChallenge = async context =>
//        {
//            //此处为权限验证失败后触发的事件
//            ////此处代码为终止.Net Core默认的返回类型和数据结果，这个很重要哦，必须
//            context.HandleResponse();

//            //自定义自己想要返回的数据结果，我这里要返回的是Json对象，通过引用Newtonsoft.Json库进行转换
//            var payload = JsonConvert.SerializeObject(new ResultData { Msg = $"登录状态已失效，请重新登录。.{context.Error}" });
//            //自定义返回的数据类型
//            context.Response.ContentType = "application/json";
//            //自定义返回状态码，默认为401 我这里改成 200
//            context.Response.StatusCode = StatusCodes.Status200OK;
//            //context.Response.StatusCode = StatusCodes.Status401Unauthorized;
//            //输出Json数据结果
//            await context.Response.WriteAsync(payload);

//            //if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
//            //{
//            //    context.Response.Headers.Add("Token-Expired", "true");
//            //}
//        }
//    };
//});

////注入授权Handler
//builder.Services.AddSingleton<IAuthorizationHandler, PolicyHandler>();

//#endregion JWT

builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    //修改属性名称的序列化方式，首字母小写
    //options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();

    //修改时间的序列化方式
    options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
    options.ReadJsonWithRequestCulture = true;
    options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Include;
    //options.DefaultIfEmpty
    //options.AllowInputFormatterExceptionMessages = true;
});
builder.Services.AddControllersWithViews();

#region 注入模型验证

builder.Services.AddFluentValidation(fu =>
{
    fu.RegisterValidatorsFromAssemblyContaining<RegIsteredAccountValidator>();
    fu.RegisterValidatorsFromAssemblyContaining<LoginAccountResValidator>();
    fu.RegisterValidatorsFromAssemblyContaining<EditUserInfoResValidator>();
});

#endregion 注入模型验证

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(PvfCodeApi.Services.AutoMapperConfig.AutoMapperConfigs));

builder.Services.AddSingleton<ServiceDesktop>();
builder.Services.AddSingleton<ServiceAccount>();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = actionContext =>
    {
        var errors = actionContext.ModelState?
        .Where(e => e.Value?.Errors.Count > 0)
        ?.Select(e => new ResultData //api返回的Model信息
        {
            Msg = e.Value.Errors.First().ErrorMessage,
        })?.FirstOrDefault();
        return new BadRequestObjectResult(errors);
    };
});

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{
    //用于Jwt的各种操作
    builder.RegisterType<JwtSecurityTokenHandler>().InstancePerLifetimeScope();
    //自己写的支持泛型存入Jwt 便于扩展
    builder.RegisterType<TokenHelper>().InstancePerLifetimeScope();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
//app.UseSwagger();
//app.UseSwaggerUI();
app.UseRouting();

app.UseAuthentication();//在前
app.UseAuthorization();//在后

//app.UseAuthentication();
//app.UseAuthorization();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=DesktopPvfUtility}/{action=Index}/{id?}");
app.Run();