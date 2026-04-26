using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;

namespace BackgroundJobDemo;

public class AttendanceJob(ILogger<AttendanceJob> logger) : IJob
{
    public Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Quartz Job Running! Checking for absent employees...");
        return Task.CompletedTask;
    }
}