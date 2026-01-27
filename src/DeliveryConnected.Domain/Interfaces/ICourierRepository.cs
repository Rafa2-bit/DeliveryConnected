public interface ICourierRepository : IRepository<Courier>
{
    Task<IEnumerable<Courier>> GetOnlineCouriersAsync();
}
