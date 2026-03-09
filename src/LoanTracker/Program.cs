using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Debug;
using LoanTracker.Console;
using LoanTracker.Repositories;
using LoanTracker.Services;

var dataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LoanTracker", "loans.json");

var services = new ServiceCollection();
services.AddLogging(builder =>
{
    builder.SetMinimumLevel(LogLevel.Debug);
    builder.AddDebug();
});
services.AddSingleton<ILoanRepository>(_ => new JsonLoanRepository(dataPath));
services.AddSingleton<ILoanService, LoanService>();
services.AddSingleton<LoanTrackerConsole>();

using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILogger<LoanTrackerConsole>>();
logger.LogInformation("Application started. DataPath={DataPath}", dataPath);

System.Console.WriteLine();
System.Console.WriteLine("  Loan Tracker - keep track of money you lent");
System.Console.WriteLine();
System.Console.WriteLine("  Data stored at: " + dataPath);
System.Console.WriteLine();

var app = provider.GetRequiredService<LoanTrackerConsole>();
app.Run();
