public interface IPayable
{
    decimal Amount { get; }
    void Pay();
}