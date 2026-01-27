public class ShiftSwap
{
    public Guid Id { get; private set; }
    public Guid RequestedBy { get; private set; }
    public Guid RequestedTo { get; private set; }
    public DateTime ShiftDate { get; private set; }
    public SwapStatus Status { get; private set; }

    public ShiftSwap(Guid from, Guid to, DateTime date)
    {
        if (date.Date <= DateTime.UtcNow.Date)
            throw new DomainException("Troca deve ser solicitada com antecedência");

        Id = Guid.NewGuid();
        RequestedBy = from;
        RequestedTo = to;
        ShiftDate = date;
        Status = SwapStatus.Pending;
    }

    public void Approve()
    {
        Status = SwapStatus.Approved;
    }

    public void Reject()
    {
        Status = SwapStatus.Rejected;
    }
}
