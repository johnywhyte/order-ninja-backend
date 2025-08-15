namespace RestaurantManagementApp.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddDependencyInjection(this IServiceCollection services,
        WebApplicationBuilder builder)
    {
        return services
            .AddDbContextService(builder)
            .AddDataAccessService()
            .AddEmailService(builder);
    }

    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.Migrate();
    }

    private static IServiceCollection AddDbContextService(this IServiceCollection services,
        WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(
                builder.Configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection")),
                x => x.MigrationsAssembly("RestaurantManagementApp.DbService")));
        return services;
    }

    private static IServiceCollection AddDataAccessService(this IServiceCollection services)
    {
        return services
            .AddScoped<ICategoryService, CategoryService>()
            .AddScoped<IMenuItemService, MenuItemService>()
            .AddScoped<ICustomizeOptionService, CustomizeOptionService>()
            .AddScoped<ICartService, CartService>()
            .AddScoped<ICustomerService, CustomerService>()
            .AddScoped<IBookingSlotService, BookingSlotService>()
            .AddScoped<IReservationService, ReservationService>()
            .AddScoped<ITableService, TableService>()
            .AddScoped<IOrderService, OrderService>()
            .AddScoped<IQueueService, QueueService>()
            .AddScoped<IEmailService, BrevoEmailService>();
    }

    private static IServiceCollection AddEmailService(this IServiceCollection services, WebApplicationBuilder builder)
    {
        services.Configure<BrevoSettings>(builder.Configuration.GetSection("Brevo"));
        services.AddHttpClient<IEmailService, BrevoEmailService>();
        return services;
    }

}