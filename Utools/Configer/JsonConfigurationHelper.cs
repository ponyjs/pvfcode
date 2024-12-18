namespace Utools.Configer
{
    public class JsonConfigurationHelper
    {
        //public T GetAppSettings<T>(string key) where T : class, new()
        //{
        //    var baseDir = AppContext.BaseDirectory;
        //    var indexSrc = baseDir.IndexOf("src");
        //    var subToSrc = baseDir.Substring(0, indexSrc);
        //    var currentClassDir = subToSrc + "src" + Path.DirectorySeparatorChar + "StutdyEFCore.Data";

        //    IConfiguration config = new ConfigurationBuilder()
        //        .SetBasePath(currentClassDir)
        //        .Add(new JsonConfigurationSource { Path = "appsettings.json", Optional = false, ReloadOnChange = true })
        //        .Build();
        //    var appconfig = new Microsoft.Extensions.DependencyInjection.ServiceCollection()
        //        .AddOptions()
        //        .Configure<T>(config.GetSection(key))
        //        .BuildServiceProvider()
        //        .GetService<IOptions<T>>()
        //        .Value;
        //    return appconfig;
        //}
    }
}