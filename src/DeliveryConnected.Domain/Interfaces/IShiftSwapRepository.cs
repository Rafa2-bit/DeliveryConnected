public interface IShiftSwapRepository : IRepository<ShiftSwap>
{
    Task<IEnumerable<ShiftSwap>> GetPendingByCourierAsync(Guid courierId);
}
