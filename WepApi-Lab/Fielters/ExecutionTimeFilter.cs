using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WepApi_Lab.Fielters
{
    public class ExecutionTimeFilter:IActionFilter
    {
        private Stopwatch _stopwatch;

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();

            Console.WriteLine("===== ACTION TIME =====");
            Console.WriteLine($"{context.ActionDescriptor.DisplayName} took {_stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
