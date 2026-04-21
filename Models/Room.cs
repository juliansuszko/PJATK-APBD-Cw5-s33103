using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw5_s33103.Models;

public class Room
{
    public Room(int id, string name, string buildingCode, int floor, int capacity, bool hasProjector, bool isActive)
    {
        Id = id;
        Name = name;
        BuildingCode = buildingCode;
        Floor = floor;
        Capacity = capacity;
        HasProjector = hasProjector;
        IsActive = isActive;
    }

    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string BuildingCode { get; set; }
    public int Floor { get; set; }
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    public bool HasProjector  { get; set; }
    public bool IsActive  { get; set; }
}