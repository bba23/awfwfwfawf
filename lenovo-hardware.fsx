open System
open System.Diagnostics
open System.IO
open System.Text

let readFile path =
    try File.ReadAllText(path).Trim() with _ -> "Unavailable"

let run program (args: string list) =
    try
        use p = new Process()
        p.StartInfo <- ProcessStartInfo(program)
        p.StartInfo.UseShellExecute <- false
        p.StartInfo.RedirectStandardOutput <- true
        p.StartInfo.RedirectStandardError <- true
        for arg in args do p.StartInfo.ArgumentList.Add(arg)
        p.Start() |> ignore
        let stdout = p.StandardOutput.ReadToEndAsync()
        let stderr = p.StandardError.ReadToEndAsync()
        p.WaitForExit()
        if p.ExitCode = 0 then stdout.Result.Trim()
        else sprintf "%s (exit %d)\n%s" program p.ExitCode (stderr.Result.Trim())
    with ex -> sprintf "%s unavailable: %s" program ex.Message

let dmi name = readFile ("/sys/class/dmi/id/" + name)
let report = StringBuilder()
let section name value =
    report.AppendLine("=== " + name + " ===").AppendLine(value).AppendLine() |> ignore

section "Computer" (String.concat "\n" [
    "Manufacturer: " + dmi "sys_vendor"
    "Model: " + dmi "product_name"
    "Version: " + dmi "product_version"
    "SKU: " + dmi "product_sku"
    "Motherboard: " + dmi "board_name"
    "BIOS: " + dmi "bios_version" ])
section "Operating system" (readFile "/etc/os-release")
section "Kernel" (run "uname" ["-srmo"])
section "CPU" (run "lscpu" [])
section "Memory" (run "free" ["-h"])
section "PCI hardware and drivers" (run "lspci" ["-nnk"])
section "USB hardware" (run "lsusb" [])
section "Disks (no serial numbers)" (run "lsblk" ["-d"; "-o"; "NAME,SIZE,TYPE,MODEL,ROTA,TRAN"])
let output = report.ToString()
let path = Path.GetFullPath("lenovo-hardware-report.txt")
File.WriteAllText(path, output)
printfn "%s\nSaved to: %s" output path
// Terminal bell; sound depends on terminal and system settings.
printf "\a"
