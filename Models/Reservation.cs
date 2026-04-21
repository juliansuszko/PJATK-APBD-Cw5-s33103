using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw5_s33103.Models;

public class Reservation
{
    public Reservation(int id, int roomId, string organizerName, string topic, DateOnly date, TimeOnly startTime, TimeOnly endTime, Status status)
    {
        Id = id;
        RoomId = roomId;
        OrganizerName = organizerName;
        Topic = topic;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        this.status = status;
    }
    public int Id { get; set; }
    public int RoomId { get; set; }
    [Required]
    public string OrganizerName { get; set; }
    [Required]
    public string Topic { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public Status status { get; set; }
}