using Microsoft.AspNetCore.Mvc.Filters;

namespace WepApi_Lab.Fielters
{
    public class ResultFilter:IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            Console.WriteLine("===== BEFORE RESPONSE SENT =====");
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            Console.WriteLine("===== AFTER RESPONSE SENT =====");
        }
    }
}
