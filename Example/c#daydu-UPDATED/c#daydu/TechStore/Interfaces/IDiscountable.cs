namespace TechStore.Interfaces
{
    /// <summary>
    /// Khả năng được giảm giá. Chỉ khách VIP hiện thực interface này.
    /// (Java: interface Discountable)
    /// </summary>
    public interface IDiscountable
    {
        /// <summary>Tỉ lệ giảm giá, ví dụ 0.1 = 10%.</summary>
        decimal DiscountRate { get; }
    }
}
