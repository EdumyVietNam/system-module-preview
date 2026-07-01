namespace Presentation.Model
{
    public class ResultModel
    {
        private string _error;
        public bool Success { get; set; } = false;
        public string Error
        {
            get => string.IsNullOrEmpty(_error) ? string.Empty : _error;
            set => _error = value;
        }
        public object Data { get; set; }
    }

    public class DataResponseModel<T>
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public T Data { get; set; }
    }

    public class DataResponseListModel<T>
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public List<T> Data { get; set; }
    }

    public class ResultErrorModel
    {
        public string Message { get; set; }
        public string Data { get; set; }
    }
}
