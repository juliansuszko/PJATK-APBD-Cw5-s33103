namespace PJATK_APBD_Cw5_s33103.Models;

public class DataStorage
{
    public static int roomsMaxId = 5;
    public static int reservationsMaxId = 5;
    
    
    public static List<Room> Rooms { get; set; } = new List<Room>
    {
        new Room(1, "Sala Wykładowa A", "A", 1, 50, true, true),
        new Room(2, "Lab 204", "B", 2, 24, true, true),
        new Room(3, "Sala Konferencyjna", "A", 3, 100, true, true),
        new Room(4, "Pokój Spotkań 1", "C", 0, 6, false, true),
        new Room(5, "Stare Laboratorium", "B", -1, 15, false, false)
    };
    
    public static List<Reservation> Reservations { get; set; } = new List<Reservation>
    {
        new Reservation(1, 1, "Jan Nowak", "Wstęp do C#", new DateOnly(2026, 5, 5), new TimeOnly(9, 0), new TimeOnly(15, 0), Status.Confirmed),
            
        new Reservation(2, 2, "Anna Kowalska", "Warsztaty z HTTP i REST", new DateOnly(2026, 5, 10), new TimeOnly(10, 0), new TimeOnly(12, 30), Status.Confirmed),
        new Reservation(3, 2, "Piotr Wiśniewski", "Konsultacje projektowe", new DateOnly(2026, 5, 10), new TimeOnly(13, 0), new TimeOnly(14, 0), Status.Planned),
            
        new Reservation(4, 3, "Firma XYZ", "Konferencja IT", new DateOnly(2026, 5, 20), new TimeOnly(8, 0), new TimeOnly(16, 0), Status.Planned),
        new Reservation(5, 4, "Ewa Kaczmarek", "Rozmowy rekrutacyjne", new DateOnly(2026, 5, 25), new TimeOnly(10, 0), new TimeOnly(12, 0), Status.Cancelled)
    };
}