using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Debug;
using LoanTracker.Console;
using LoanTracker.Repositories;
using LoanTracker.Services;

var dataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LoanTracker", "loans.json");
ILoanRepository repository = new JsonLoanRepository(dataPath);
ILoanService service = new LoanService(repository);

using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.SetMinimumLevel(LogLevel.Debug);
    builder.AddDebug();
});
var logger = loggerFactory.CreateLogger("LoanTracker");

logger.LogInformation("Application started. DataPath={DataPath}", dataPath);

System.Console.WriteLine();
System.Console.WriteLine("  Loan Tracker — keep track of money you lent");
System.Console.WriteLine();
System.Console.WriteLine("  Data stored at: " + dataPath);
System.Console.WriteLine();

var app = new LoanTrackerConsole(service, logger);
app.Run();
