# Prova dell'installer sul PC di GitHub: installa, avvia, aggiorna, disinstalla e controlla che i dati restino.
# NON lanciarlo sul PC del negozio: scrive un database di prova in C:\Discotec.
param([Parameter(Mandatory)][string]$Setup)
$ErrorActionPreference = 'Stop'
if (-not $env:CI) { throw 'Questa prova va eseguita solo su GitHub Actions.' }

$app = "$env:LOCALAPPDATA\Programs\Discotec2"
$exe = "$app\Discotec2.exe"
$db = 'C:\Discotec\Discotec.db'
function Verifica($ok, $cosa) { if (-not $ok) { throw "FALLITO: $cosa" }; Write-Host "ok: $cosa" }
function Installa($argomenti) {
  $p = Start-Process $Setup -ArgumentList (@('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART') + $argomenti) -PassThru
  if (-not $p.WaitForExit(180000)) { $p.Kill(); throw 'Installer bloccato' }
  return $p.ExitCode
}
function Aperto { Get-Process Discotec2 -ErrorAction SilentlyContinue }
function AspettaAvvio { for ($i = 0; $i -lt 60; $i++) { $p = Aperto; if ($p -and $p.MainWindowHandle -ne 0) { return $p }; Start-Sleep -Milliseconds 500 }; throw 'Il programma non si apre' }

Verifica ((Installa @()) -eq 0) 'prima installazione'
Verifica (Test-Path $exe) 'programma installato'
Verifica (Test-Path "$([Environment]::GetFolderPath('Desktop'))\Discotec.lnk") 'icona sul desktop'

Start-Process $exe
$p = AspettaAvvio
Write-Host "Finestra: $($p.MainWindowTitle)"
Verifica ($p.MainWindowTitle -like 'Discotec*') 'si apre la finestra principale'
Verifica (Test-Path $db) 'database creato al primo avvio'
Verifica ((Installa @()) -ne 0) 'a programma aperto l''installer si ferma'

# Aggiornamento come lo lancia il programma: parte a programma aperto, aspetta la chiusura, riapre
$chiudi = Start-Job { Start-Sleep 4; Get-Process Discotec2 | Stop-Process -Force }
Verifica ((Installa @('/RIAVVIA=1')) -eq 0) 'aggiornamento'
$chiudi | Wait-Job | Remove-Job
$p = AspettaAvvio
Verifica $true 'dopo l''aggiornamento il programma si riapre da solo'
Start-Sleep 2
Verifica (@(Get-ChildItem C:\Discotec\Backup -Filter 'Discotec_automatico_*.db').Count -eq 1) 'copia di sicurezza automatica'
$p | Stop-Process -Force; Start-Sleep 1

$impronta = (Get-FileHash $db).Hash
$d = Start-Process "$app\unins000.exe" -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES' -PassThru
$d.WaitForExit(120000) | Out-Null
for ($i = 0; $i -lt 40 -and (Test-Path $exe); $i++) { Start-Sleep -Milliseconds 500 }
Verifica (-not (Test-Path $exe)) 'disinstallazione'
Verifica ((Get-FileHash $db).Hash -eq $impronta) 'il database è rimasto identico'
