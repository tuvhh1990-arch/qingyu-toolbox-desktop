using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace UotanToolbox.Common.Devices
{
    public class EdlTransport : IDeviceTransport
    {
        public TransportType Type => TransportType.Edl;

        public async Task<IEnumerable<DeviceInfo>> ProbeAsync(CancellationToken cancel = default)
        {
            string devcon = Global.System == "Windows"
                ? await QueryWindowsPorts()
                : await CallExternalProgram.LsUSB();
            var ids = StringHelper.COMDevices(devcon);
            return ids.Select(id => new DeviceInfo(id, TransportType.Edl));
        }

        /// <summary>
        /// 用系统自带的 PnP 查询列出高通/展锐串口设备，替代 devcon.exe。
        /// 这样即便安装包里没带 devcon，EDL（9008）也能被识别出来。
        /// </summary>
        private static async Task<string> QueryWindowsPorts()
        {
            const string script =
                "$ErrorActionPreference='SilentlyContinue';" +
                "Get-CimInstance Win32_PnPEntity | " +
                "Where-Object { $_.Name -match 'QDLoader|900E|901D|9091|SPRD U2S' } | " +
                "ForEach-Object { $_.Name }";
            var psi = new System.Diagnostics.ProcessStartInfo("powershell.exe",
                $"-NoProfile -NonInteractive -Command \"{script}\"")
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var proc = System.Diagnostics.Process.Start(psi);
            if (proc is null)
            {
                return string.Empty;
            }

            string output = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync();
            return output;
        }

        public Task<string> RunAsync(DeviceInfo device, string command, CancellationToken cancel = default, Action<string>? outputCallback = null)
        {
            // EDL devices don't support command execution through this interface
            return Task.FromResult(string.Empty);
        }

        public Task<bool> ClaimAsync(DeviceInfo device) => Task.FromResult(true);
        public Task ReleaseAsync(DeviceInfo device) => Task.CompletedTask;
    }
}
