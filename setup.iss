#define Ver GetFileVersion("PrintPDF.exe")
[Setup]
AppId=music-dj.PrintPDF
AppName=PrintPDF
AppVersion={#Ver}
AppPublisher=music-dj
AppPublisherURL=https://github.com/music-dj/PrintPDF
DefaultDirName={localappdata}\Programs\PrintPDF
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
OutputDir=.
OutputBaseFilename=PrintPDF-Setup
SetupIconFile=PrintPDF.ico
UninstallDisplayIcon={app}\PrintPDF.exe
DisableProgramGroupPage=yes
ChangesAssociations=yes
WizardStyle=modern
[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "arabic"; MessagesFile: "compiler:Languages\Arabic.isl"
[Files]
Source: "PrintPDF.exe"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{userprograms}\PrintPDF"; Filename: "{app}\PrintPDF.exe"
[Run]
Filename: "{app}\PrintPDF.exe"; Parameters: "/install"; Flags: runhidden waituntilterminated
[UninstallRun]
Filename: "{app}\PrintPDF.exe"; Parameters: "/remove"; Flags: runhidden waituntilterminated; RunOnceId: "RemoveMenu"
