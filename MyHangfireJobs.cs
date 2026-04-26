using Microsoft.Extensions.Logging;

namespace BackgroundJobDemo;

public class MyHangfireJobs(ILogger<MyHangfireJobs> logger)
{
    public void RunImmediateJob()
    {
        logger.LogInformation("1. [Fire-and-Forget] I am running immediately!");
    }

    public void RunDelayedJob()
    {
        logger.LogInformation("2. [Delayed] I waited 5 seconds to run!");
    }

    public void RunRecurringJob()
    {
        logger.LogInformation("3. [Recurring] I run every minute!");
    }

    public void RunContinuationJob()
    {
        logger.LogInformation("4. [Continuation] I ran because Job 1 finished!");
    }
}