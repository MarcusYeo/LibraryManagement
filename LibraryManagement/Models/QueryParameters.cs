namespace LibraryManagement.Models
{
    public class QueryParameters
    {
        private int _pageSize = 10;
        private int _pageNumber = 1;

        public int PageNumber
        {
            get { return _pageNumber; }
            set { _pageNumber = value > 0 ? value : 1; }
        }

        public int PageSize
        {
            get { return _pageSize; }
            set { _pageSize = value > 0 && value <= 100 ? value : 10; }
        }
    }
}
