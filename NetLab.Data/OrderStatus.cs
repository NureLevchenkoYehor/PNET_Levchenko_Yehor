using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class OrderStatus
{
    public static readonly OrderStatus Issued = new(1, "Issued");
    public static readonly OrderStatus InProcess = new(2, "InProcess");
    public static readonly OrderStatus AwaitingResponse = new(3, "AwaitingResponse");
    public static readonly OrderStatus ReadyForPickup = new(4, "ReadyForPickup");
    public static readonly OrderStatus Finished = new(5, "Finished");
    public static readonly OrderStatus Abandoned = new(6, "Abandoned");

    public int Id { get; private set; }

    [Required]
    public string Name { get; private set; } = null!;

    // NOTE: EF Core required
    private OrderStatus() { }

    private OrderStatus(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public static readonly OrderStatus[] All = [Issued, InProcess, AwaitingResponse, ReadyForPickup, Finished, Abandoned];
}