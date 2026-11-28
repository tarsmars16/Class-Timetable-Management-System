using ClassTimetableSystem.Data;
using ClassTimetableSystem.Services;
using ClassTimetableSystem.UI;

namespace ClassTimetableSystem;

public class Program
{
    public static void Main(string[] args)
    {
        string dataFilePath = Path.Combine(AppContext.BaseDirectory, "timetable_data.json");
        IDataRepository repository = new JsonDataRepository(dataFilePath);
        ClashDetector clashDetector = new ClashDetector();
        TimetableService service = new TimetableService(repository, clashDetector);
        ConsoleUI ui = new ConsoleUI(service);

        ui.Run();
    }
}