
using BackgroundJobDemo;
using Hangfire;
using Hangfire.MemoryStorage;
// using Quartz;

// builder.Services.AddQuartz(q =>
// {
//  
//     var jobKey = new JobKey("AttendanceJob");
//     q.AddJob<AttendanceJob>(opts => opts.WithIdentity(jobKey));
//
//     q.AddTrigger(opts => opts
//         .ForJob(jobKey)
//         .WithIdentity("AttendanceJob-trigger")
//         .WithCronSchedule("0/5 * * * * ?")
//         );
// });
//
// builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
//
// var host = builder.Build();
// host.Run();



var builder = Host.CreateApplicationBuilder(args);

var sharedStorage = new MemoryStorage();
GlobalConfiguration.Configuration.UseStorage(sharedStorage);

builder.Services.AddHangfire(config => config.UseStorage(sharedStorage));
builder.Services.AddHangfireServer();

builder.Services.AddTransient<MyHangfireJobs>();

var host = builder.Build();

var jobId = BackgroundJob.Enqueue<MyHangfireJobs>(job => job.RunImmediateJob());
BackgroundJob.Schedule<MyHangfireJobs>(job => job.RunDelayedJob(), TimeSpan.FromSeconds(5));
RecurringJob.AddOrUpdate<MyHangfireJobs>("test-recurring", job => job.RunRecurringJob(), Cron.Minutely);
BackgroundJob.ContinueJobWith<MyHangfireJobs>(jobId, job => job.RunContinuationJob());

host.Run();
