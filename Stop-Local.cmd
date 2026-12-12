@echo off
powershell.exe -NoProfile -Command "try { $s = [Threading.EventWaitHandle]::OpenExisting('Local\EpinelPS-LocalContent-Stop'); [void]$s.Set(); $s.Dispose() } catch { Write-Host 'Local server is not running.'; exit 1 }"
