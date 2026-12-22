namespace DS.Application.Common.Models
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int Size { get; set; }

        public PagedResult()
        {
        }

        public PagedResult(List<T> items, int total, int page, int size)
        {
            Items = items;
            Total = total;
            Page = page;
            Size = size;
        }
    }

    /// <summary>Sahifalash: page 1 dan, size 1..100</summary>
    public abstract class PageQuery
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 20;

        public int SafePage => Page < 1 ? 1 : Page;
        public int SafeSize => Size < 1 ? 20 : Math.Min(Size, 100);
        public int Skip => (SafePage - 1) * SafeSize;
    }
}
