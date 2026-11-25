namespace TechStore.Models
{

    public class Category
    {
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }

        public Category(string categoryId, string categoryName)
        {
            CategoryId = categoryId;
            CategoryName = categoryName;
        }

        public override string ToString() => CategoryName;
    }
}
