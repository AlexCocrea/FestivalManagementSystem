using Microsoft.Extensions.DependencyInjection;
using FestivalApp.Data;
using FestivalApp.Repositories;
using FestivalApp.Services;
using System;
using System.Windows.Forms;
using FestivalApp;
using FestivalApp.Repositories.Implementations;
using FestivalApp.Repositories.Interfaces;

internal static class Program
{
    public static IServiceProvider ServiceProvider { get; private set; }

    [STAThread]
    static void Main()
    {
        var services = new ServiceCollection();

        services.AddDbContext<FestivalContext>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IFestivalRepository, FestivalRepository>();
        services.AddScoped<IFestivalService, FestivalService>();

        services.AddScoped<IEvenimentRepository, EvenimentRepository>();
        services.AddScoped<IEvenimentService, EvenimentService>();

        services.AddScoped<IBiletRepository, BiletRepository>();
        services.AddScoped<IBiletService, BiletService>();

        services.AddScoped<IRezervareRepository, RezervareRepository>();
        services.AddScoped<IRezervareService, RezervareService>();

        services.AddTransient<LoginForm>();
        services.AddTransient<MainFormAdmin>();
        services.AddTransient<MainFormArtist>();
        services.AddTransient<MainFormUser>();


        ServiceProvider = services.BuildServiceProvider();

        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
        
        Application.Run(loginForm);
    }
}
