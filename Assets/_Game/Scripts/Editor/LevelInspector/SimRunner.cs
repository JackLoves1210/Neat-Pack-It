using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public class SimJob
{
    public volatile bool Done;
    public bool Handled;            // cửa sổ đã xử lý kết quả chưa
    public string Kind;             // "check" | "bake"
    public string File;             // level_###
    public string Output = "";
    public string Error;
    public int ExitCode = -1;

    /// <summary>Dòng đầu của Sim ghi "THẮNG sau N bước" khi bot tìm ra lời giải.</summary>
    public bool Win { get { return Regex.IsMatch(Output ?? "", @"THẮNG sau"); } }
}

/// <summary>Chạy Sim/ (dotnet) ở nền: kiểm level thắng được, hoặc --bake ghi lời giải vào JSON.</summary>
public static class SimRunner
{
    public static SimJob Start(string kind, string file, string simArgs)
    {
        var job = new SimJob { Kind = kind, File = file };
        string root = ArtOps.ProjectRoot;
        string proj = root + "/Sim/Sim.csproj";
        if (!System.IO.File.Exists(proj))
        {
            job.Error = "Không thấy " + proj;
            job.Done = true;
            return job;
        }
        Task.Run(() =>
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo("dotnet", "run --project \"" + proj + "\" -- " + simArgs)
                {
                    WorkingDirectory = root,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8,
                };
                using (var p = System.Diagnostics.Process.Start(psi))
                {
                    var errTask = p.StandardError.ReadToEndAsync();
                    job.Output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit();
                    job.ExitCode = p.ExitCode;
                    string err = errTask.Result;
                    if (!string.IsNullOrWhiteSpace(err) && (job.Output.Trim().Length == 0 || p.ExitCode != 0 && !job.Win)) job.Error = err;
                }
            }
            catch (Exception ex)
            {
                job.Error = ex.Message + "\n(Cần cài .NET SDK và có lệnh `dotnet` trong PATH. Hoặc chạy tay: dotnet run --project Sim -- <file json>)";
            }
            job.Done = true;
        });
        return job;
    }

    public static string Quote(string path) { return "\"" + path + "\""; }
}
