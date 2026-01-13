using System;
using System.Collections.Generic;
using System.Text;

namespace ModelLayer
{
    public class DataPagingModel
    {
        #region Constructor
        public DataPagingModel()
        {
            PageNumber = 0;
            PageSize = 50;
            TotalRecords = 0;
            TotalPages = 0;
            PageUrl = "";
            SearchText = "";
            SortingColumn = "";
            SortingOrder = SortingOrder.Ascending;           
            IsAllRecdata = 0;
        }
        #endregion

        #region Properties
        public int PageNumber { get; set; }
        public int OffsetValue { get; set; }
        public int TotalPages { get; set; }
        public int StartPageNumber { get; set; }
        public int EndPageNumber { get; set; }

        public int TotalRecords { get; set; }
        public int StartRecord { get; set; }
        public int EndRecord { get; set; }

        public int PageSize { get; set; }
        public string PageUrl { get; set; }
        public string AjaxUrl { get; set; }
        public int Incidentstatus { get; set; }
        public int IsAllRecdata { get; set; }
        public string SortingColumn { get; set; }
        public SortingOrder SortingOrder { get; set; }

        public string SearchText { get; set; }

        public string SearchParameterSTR { get; set; }
        public string Date { get; set; }
        public string ControlId { get; set; }
        public string sortColumn { get; set; }
        public string sortDirection { get; set; }
        private Dictionary<string, string> _SearchParameter = new Dictionary<string, string>();
        public Dictionary<string, string> SearchParameter { get { return _SearchParameter; } set { _SearchParameter = value; } }
        #endregion
    }

    public enum SortingOrder
    {
        #region Parameters
        Ascending = 1,
        Descending = 2
        #endregion
    }

    public class DirParameter
    {
        #region Properties
        public string Key { get; set; }
        public string Value { get; set; }
        #endregion
    }
}
