namespace Matgry.APIs.DTOs
{
    public class ProductParam
    {
        public int? brandId  { get; set; }

        public int? typeId { get; set; }

        public string? sort { get; set; }

        public int? Id { get; set; }


        private int pageIndex = 1;

        public int PageIndex
        {
            get { return pageIndex; }
            set { pageIndex = Math.Max(1 , value); } 
        }

        private int pagesSize = 10;

        public int PageSize
        {
            get { return pagesSize; }
            set { pagesSize = Math.Clamp(value, 1, 10); }
        } 

    }
}
