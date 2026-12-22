; Installer di Discotec2 (Inno Setup 6). Si compila con installer/crea-installer.ps1.
; Installa nel profilo dell'utente: niente password di amministratore, nemmeno per gli aggiornamenti.
; Il database (C:\Discotec) non è mai nominato qui: installare, aggiornare o disinstallare non lo tocca.
#ifndef Versione
  #error Manca /DVersione=x.y.z
#endif

[Setup]
; Non cambiare mai AppId: è quello che fa installare le versioni nuove sopra le vecchie
AppId={{6E0B6B0C-4C0D-4B7E-9C55-2D15C07EC2A2}
AppName=Discotec
AppVersion={#Versione}
AppVerName=Discotec {#Versione}
DefaultDirName={localappdata}\Programs\Discotec2
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableReadyPage=yes
PrivilegesRequired=lowest
MinVersion=10.0
OutputDir=..\pubblicazione
OutputBaseFilename=Discotec2-Setup-v{#Versione}
UninstallDisplayIcon={app}\Discotec2.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=no

[Languages]
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"

[Files]
Source: "..\pubblicazione\Discotec2\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{userprograms}\Discotec"; Filename: "{app}\Discotec2.exe"
Name: "{userdesktop}\Discotec"; Filename: "{app}\Discotec2.exe"

[Run]
; Prima installazione: casella "Avvia Discotec" nell'ultima pagina
Filename: "{app}\Discotec2.exe"; Description: "Avvia Discotec"; Flags: nowait postinstall skipifsilent
; Aggiornamento dal programma: si riapre da solo
Filename: "{app}\Discotec2.exe"; Flags: nowait; Check: DaRiavviare

[Code]
const
  NomeMutex = 'Discotec2_InEsecuzione';

function DaRiavviare: Boolean;
begin
  Result := ExpandConstant('{param:RIAVVIA|0}') = '1';
end;

{ Aspetta fino a 30 secondi che il programma si chiuda }
function ProgrammaChiuso: Boolean;
var
  Tentativi: Integer;
begin
  Tentativi := 0;
  while CheckForMutexes(NomeMutex) and (Tentativi < 120) do
  begin
    Sleep(250);
    Tentativi := Tentativi + 1;
  end;
  Result := not CheckForMutexes(NomeMutex);
end;

function InitializeSetup: Boolean;
begin
  if DaRiavviare then
    Result := ProgrammaChiuso
  else
    Result := not CheckForMutexes(NomeMutex);
  if not Result then
    SuppressibleMsgBox('Discotec è ancora aperto. Chiudilo e riprova.', mbError, MB_OK, IDOK);
end;

function InitializeUninstall: Boolean;
begin
  Result := not CheckForMutexes(NomeMutex);
  if not Result then
    SuppressibleMsgBox('Discotec è ancora aperto. Chiudilo e riprova.', mbError, MB_OK, IDOK);
end;
