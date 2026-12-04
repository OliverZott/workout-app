using CommunityToolkit.Maui;
using Plugin.LocalNotification;
using Serilog;
using Syncfusion.Maui.Toolkit.Hosting;


#if ANDROID
using Android.Content.Res;
using Microsoft.Maui.Handlers;
#endif


namespace workout_app;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        // Set up first so errors during startup are logged too
        builder.Logging.ClearProviders();
        // Pass everything through; the levels are decided in SerilogConfig only
        builder.Logging.SetMinimumLevel(LogLevel.Trace);
        builder.Logging.AddSerilog(SerilogConfig.CreateLogger(), dispose: true);
        GlobalExceptionLogger.Register();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureSyncfusionToolkit()
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });


#if ANDROID
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<Shell, TabReselectShellRenderer>());

        // Remove underline from all Pickers on Android (adapted from Entry solution in [SO answer](https://stackoverflow.com/a/79552152/1323381))
        PickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
            handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        });

        EntryHandler.Mapper.AppendToMapping(nameof(Entry), (handler, view) =>
        {
            handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        });

        EditorHandler.Mapper.AppendToMapping(nameof(Editor), (handler, view) =>
        {
            handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        });
#endif



        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<MainPageModel>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<SettingsPageModel>();

        builder.Services.AddTransientWithShellRoute<WeightChartPage, WeightChartPageModel>(nameof(WeightChartPage));
        builder.Services.AddTransientWithShellRoute<WeightInsertPage, WeightInsertPageModel>(nameof(WeightInsertPage));
        builder.Services.AddTransientWithShellRoute<BloodPressureChartPage, BloodPressureChartPageModel>(nameof(BloodPressureChartPage));
        builder.Services.AddTransientWithShellRoute<BloodPressureInsertPage, BloodPressureInsertPageModel>(nameof(BloodPressureInsertPage));
        builder.Services.AddTransientWithShellRoute<ActivityChartPage, ActivityChartPageModel>(nameof(ActivityChartPage));
        builder.Services.AddTransientWithShellRoute<ActivityInsertPage, ActivityInsertPageModel>(nameof(ActivityInsertPage));
        builder.Services.AddTransientWithShellRoute<DietChartPage, DietChartPageModel>(nameof(DietChartPage));
        builder.Services.AddTransientWithShellRoute<DietInsertPage, DietInsertPageModel>(nameof(DietInsertPage));
        builder.Services.AddTransientWithShellRoute<MotionSensorPage, MotionSensorPageModel>(nameof(MotionSensorPage));
        builder.Services.AddTransientWithShellRoute<MedicationPage, MedicationPageModel>(nameof(MedicationPage));
        builder.Services.AddTransientWithShellRoute<OverviewPage, OverviewPageModel>(nameof(OverviewPage));

        // Components, Services, Utils etc. can be registered here as needed
        builder.Services.AddTransient<DateTimePickerModel>();
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<MedicationReminderService>();
        builder.Services.AddSingleton<WorkoutReminderService>();

        return builder.Build();
    }
}
