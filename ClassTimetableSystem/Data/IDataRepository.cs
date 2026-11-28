using ClassTimetableSystem.Models;

namespace ClassTimetableSystem.Data;

public interface IDataRepository
{
    TimetableDatabase Load();
    void Save(TimetableDatabase database);
}