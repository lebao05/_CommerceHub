using Notification.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("NotificationDb")
    ?? throw new InvalidOperationException("Connection string 'NotificationDb' not found.");

builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

app.Run();
