using System;
using System.Collections.Generic;
using Simplify.Scheduler.Jobs;
using Simplify.Scheduler.Jobs.Crontab;

namespace Simplify.Scheduler;

internal static class SchedulerConsoleLogger
{
	public static void LogStartingJobs(int jobCount, bool logJobsSettings)
	{
		Console.WriteLine(logJobsSettings && jobCount > 1
			? $"Starting Scheduler jobs ({jobCount} total)..."
			: "Starting Scheduler jobs...");
	}

	public static void LogJobsSettings(IList<ISchedulerJob> jobs)
	{
		var jobCount = jobs.Count;

		for (var i = 0; i < jobCount; i++)
		{
			var job = jobs[i];

			if (job is ICrontabSchedulerJob crontabJob)
				LogJobSettings(crontabJob, i + 1, jobCount);
			else if (jobCount > 1)
				Console.WriteLine($"{i + 1}. {job.JobClassType.Name}: basic job (no schedule settings).");
		}
	}

	public static void LogJobsStarted() => Console.WriteLine("Scheduler jobs started.");

	public static void LogStoppingJobs() => Console.WriteLine("Scheduler stopping, waiting for jobs to finish...");

	public static void LogJobsFinished() => Console.WriteLine("All jobs finished.");

	public static void LogSchedulerStarted() => Console.WriteLine("Scheduler started. Press Ctrl + C to shut down.");

	public static void LogUnhandledTimerCallback(Exception exception) =>
		Console.Error.WriteLine($"Unhandled exception in scheduler timer callback: {exception}");

	public static void LogUnhandledSchedulerJobException(string jobName, Exception exception) =>
		Console.Error.WriteLine($"Unhandled exception in scheduler job '{jobName}': {exception}");

	public static void LogUnhandledBasicJobException(string jobName, Exception exception) =>
		Console.Error.WriteLine($"Unhandled exception in basic scheduler job '{jobName}': {exception}");

	public static void LogUndefinedCommandLineParameters(string[] args) =>
		Console.WriteLine($"Undefined scheduler parameters: '{string.Concat(args)}'");

	private static void LogJobSettings(ICrontabSchedulerJob job, int jobNumber, int jobCount)
	{
		var settings = job.Settings;
		var usesCrontabExpression = !string.IsNullOrEmpty(settings.CrontabExpression);
		var jobPrefix = jobCount > 1 ? $"{jobNumber}. " : string.Empty;
		var settingDescriptions = new List<string>
		{
			usesCrontabExpression
				? $"CrontabExpression = '{settings.CrontabExpression}'"
				: $"ProcessingInterval = {settings.ProcessingInterval} seconds"
		};

		if (!settings.CleanupOnTaskFinish)
			settingDescriptions.Add("CleanupOnTaskFinish = False");

		if (settings.MaximumParallelTasksCount > 1)
			settingDescriptions.Add($"MaximumParallelTasksCount = {settings.MaximumParallelTasksCount}");

		Console.WriteLine($"{jobPrefix}{job.JobClassType.Name}: {string.Join("; ", settingDescriptions)}.");
	}
}
