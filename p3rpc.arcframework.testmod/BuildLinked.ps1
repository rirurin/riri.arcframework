# Set Working Directory
Split-Path $MyInvocation.MyCommand.Path | Push-Location
[Environment]::CurrentDirectory = $PWD

Remove-Item "$env:RELOADEDIIMODS/p3rpc.arcframework.testmod/*" -Force -Recurse
dotnet publish "./p3rpc.arcframework.testmod.csproj" -c Release -o "$env:RELOADEDIIMODS/p3rpc.arcframework.testmod" /p:OutputPath="./bin/Release" /p:ReloadedILLink="true"

# Restore Working Directory
Pop-Location