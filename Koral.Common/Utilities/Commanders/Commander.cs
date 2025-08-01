using System.Diagnostics;

namespace Koral.Common.Utilities.Commanders
{
    /// <summary>
    /// Executes commands using child processes
    /// </summary>
    public static class Commander
    {
        /// <summary>
        /// Main method for executing local processes with provided arguments
        /// </summary>
        /// <param name="command"></param>
        /// <param name="streamOutput"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static (string stdout, string stderr) ExecuteProcess(string command, bool streamOutput, params string[] args)
        {
            try
            {
                using (Process process = new())
                {
                    process.StartInfo.RedirectStandardInput = true;
                    process.StartInfo.FileName = command;
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true;

                    process.StartInfo.Arguments = string.Join(" ", args);

                    process.Start();

                    var listOfStrings = new List<string>();

                    while (!process.StandardOutput.EndOfStream)
                    {
                        var consoleOutputLine = process.StandardOutput.ReadLine();

                        if (streamOutput)
                        {
                            ConsoleUtils.Write(consoleOutputLine!);
                        }

                        listOfStrings.Add(consoleOutputLine!);

                        if (consoleOutputLine!.ToLower().Contains("error"))
                        {
                            process.Kill();
                            return (string.Join("\n", listOfStrings), consoleOutputLine);
                        }
                    }

                    //If a process is stuck because it is waiting for user input, we will exit it
                    while (!process.WaitForExit(10000))
                    {
                        foreach (ProcessThread thread in process.Threads)
                        {
                            if (thread.ThreadState == System.Diagnostics.ThreadState.Wait
                            && thread.WaitReason == ThreadWaitReason.UserRequest)
                            {
                                process.StandardInput.WriteLine();
                                break;
                            }
                        }
                    }

                    var stdout = string.Join("\n", listOfStrings);

                    StreamReader reader = process.StandardError;
                    var stderr = reader.ReadToEnd();

                    process.WaitForExit();

                    return (stdout, stderr);
                }
            }
            catch (Exception ex)
            {
                return (string.Empty, ex.Message);
            }
        }


        /// <summary>
        /// Method for executing local processes in background with provided arguments
        /// </summary>
        /// <param name="command"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static Process? ExecuteBackgroundProcess(string command, params string[] args)
        {
            try
            {
                Process process = new();

                process.StartInfo.RedirectStandardInput = true;
                process.StartInfo.FileName = command;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;

                process.StartInfo.Arguments = string.Join(" ", args);

                process.Start();
                return process;

            }
            catch (Exception ex)
            {
                ConsoleUtils.Write(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Method for killing a process by its process id
        /// </summary>
        /// <param name="process"></param>
        /// <returns></returns>
        public static void KillProcess(Process? process)
        {
            try
            {
                if (process != null && !process.HasExited)
                {
                    process.Kill();
                }
            }
            catch (Exception ex)
            {
                //throws an exception if the process is already dead
                //Happens in case of core deployment where the pod goes down and new pod is created on refresh
                ConsoleUtils.Write(ex.Message);
            }
        }
    }
}
