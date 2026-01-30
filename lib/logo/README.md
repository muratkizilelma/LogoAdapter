# Logo COM DLL Files

## Required Files

Place the following files in this directory:

- `LOBJECTS.dll` - Logo Objects COM library (from Logo ERP installation)
- `Interop.LObjects.dll` - .NET interop wrapper (generated with tlbimp)

## How to Obtain LOBJECTS.dll

1. Copy from Logo ERP installation directory:
   ```
   C:\Program Files (x86)\Logo\<Version>\LOBJECTS.dll
   ```

2. Or contact your Logo reseller/support for the correct version

## Generate Interop Assembly

After placing LOBJECTS.dll, run:

```cmd
"%ProgramFiles(x86)%\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\tlbimp.exe" ^
  LOBJECTS.dll ^
  /out:Interop.LObjects.dll ^
  /machine:x86
```

Or use Visual Studio Developer Command Prompt:

```cmd
tlbimp LOBJECTS.dll /out:Interop.LObjects.dll /machine:x86
```

## Important Notes

- **These files are NOT included in git** due to size and licensing
- Each environment must have its own compatible version
- Version must match your Logo ERP installation
- Files are automatically copied to bin/ during build (see .csproj)

## Troubleshooting

**File not found during build:**
- Ensure LOBJECTS.dll exists in `lib/logo/`
- Check .csproj Content Include is correct

**COM registration required:**
- Run `register-logo.cmd` as Administrator
- Or: `regsvr32 /s LOBJECTS.dll` (use SysWOW64 version for x86)
