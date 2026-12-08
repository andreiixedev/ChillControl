using System.Diagnostics;
using System.Security;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32;

namespace AntecChillControl.Services;

/// <summary>
/// Starts ChillControl at logon.
///
/// The application requires administrator rights to reach the CPU sensor
/// driver, so a plain HKCU\Run entry would show a UAC prompt at every logon.
/// Instead we register a Task Scheduler logon task with the highest available
/// run level: Windows starts the app elevated without prompting.
/// </summary>
public static class StartupService
{
    private const string TaskName = "ChillControl";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "ChillControl";

    /// <summary>Creates or removes the logon task. Returns false on failure.</summary>
    public static bool Apply(bool enabled)
    {
        var ok = enabled ? CreateTask() : DeleteTask();
        RemoveLegacyRunEntry();
        return ok;
    }

    /// <summary>Brings the scheduled task in line with the saved setting.</summary>
    public static void Sync(bool enabled)
    {
        var taskExists = IsEnabled();

        if (enabled)
        {
            if (!taskExists)
                Apply(true);
            else
                RemoveLegacyRunEntry();
        }
        else if (taskExists || LegacyRunEntryExists())
        {
            Apply(false);
        }
    }

    public static bool IsEnabled() => Run("schtasks.exe", ["/Query", "/TN", TaskName], out _) == 0;

    public static bool LegacyRunEntryExists()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(ValueName) is string value && value.Length > 0;
        }
        catch
        {
            return false;
        }
    }

    private static bool CreateTask()
    {
        var exe = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(exe))
            return false;

        string user;
        try
        {
            user = WindowsIdentity.GetCurrent().Name;
        }
        catch
        {
            return false;
        }

        var escapedExe = SecurityElement.Escape(exe) ?? exe;
        var escapedUser = SecurityElement.Escape(user) ?? user;

        var xml = $"""
<?xml version="1.0" encoding="UTF-16"?>
<Task version="1.4" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
  <RegistrationInfo>
    <Description>Starts ChillControl in the notification area with the rights needed for the CPU sensor.</Description>
    <Author>ChillControl</Author>
  </RegistrationInfo>
  <Triggers>
    <LogonTrigger>
      <Enabled>true</Enabled>
      <UserId>{escapedUser}</UserId>
    </LogonTrigger>
  </Triggers>
  <Principals>
    <Principal id="Author">
      <UserId>{escapedUser}</UserId>
      <LogonType>InteractiveToken</LogonType>
      <RunLevel>HighestAvailable</RunLevel>
    </Principal>
  </Principals>
  <Settings>
    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>
    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>
    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>
    <AllowHardTerminate>false</AllowHardTerminate>
    <StartWhenAvailable>true</StartWhenAvailable>
    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>
    <IdleSettings>
      <StopOnIdleEnd>false</StopOnIdleEnd>
      <RestartOnIdle>false</RestartOnIdle>
    </IdleSettings>
    <AllowStartOnDemand>true</AllowStartOnDemand>
    <Enabled>true</Enabled>
    <Hidden>false</Hidden>
    <RunOnlyIfIdle>false</RunOnlyIfIdle>
    <WakeToRun>false</WakeToRun>
    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>
    <Priority>7</Priority>
  </Settings>
  <Actions Context="Author">
    <Exec>
      <Command>{escapedExe}</Command>
      <Arguments>--minimized</Arguments>
    </Exec>
  </Actions>
</Task>
""";

        string path;
        try
        {
            path = Path.Combine(Path.GetTempPath(), "ChillControl-logon-task.xml");
            File.WriteAllText(path, xml, Encoding.Unicode);
        }
        catch
        {
            return false;
        }

        try
        {
            return Run("schtasks.exe", ["/Create", "/TN", TaskName, "/XML", path, "/F"], out _) == 0;
        }
        finally
        {
            try
            {
                File.Delete(path);
            }
            catch
            {
                // The temp file is harmless.
            }
        }
    }

    private static bool DeleteTask()
    {
        // Exit code 1 simply means the task did not exist.
        Run("schtasks.exe", ["/Delete", "/TN", TaskName, "/F"], out _);
        return !IsEnabled();
    }

    private static void RemoveLegacyRunEntry()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            key?.DeleteValue(ValueName, throwOnMissingValue: false);
        }
        catch
        {
            // Registry may be restricted by policy; the task is what matters.
        }
    }

    private static int Run(string file, IEnumerable<string> arguments, out string output)
    {
        output = string.Empty;

        var startInfo = new ProcessStartInfo(file)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        foreach (var argument in arguments)
            startInfo.ArgumentList.Add(argument);

        try
        {
            using var process = Process.Start(startInfo);
            if (process is null)
                return -1;

            var stdout = process.StandardOutput.ReadToEnd();
            var stderr = process.StandardError.ReadToEnd();

            if (!process.WaitForExit(15_000))
            {
                try
                {
                    process.Kill(entireProcessTree: true);
                }
                catch
                {
                    // Ignore.
                }

                output = "The task scheduler did not respond.";
                return -1;
            }

            output = string.Join('\n', new[] { stdout, stderr }
                .Where(text => !string.IsNullOrWhiteSpace(text)))
                .Trim();
            return process.ExitCode;
        }
        catch (Exception ex)
        {
            output = ex.Message;
            return -1;
        }
    }
}
