namespace Wasfa.Helpers
{
    public class FromData<T> where T : class
    {
        public T data { get; set; }
       public IFormFile file { get; set; }
    }
}
