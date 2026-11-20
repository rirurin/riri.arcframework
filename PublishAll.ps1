# Set Working Directory
Split-Path $MyInvocation.MyCommand.Path | Push-Location
[Environment]::CurrentDirectory = $PWD

./Publish.ps1 -ProjectPath "p3rpc.arcframework/p3rpc.arcframework.csproj" -PackageName "p3rpc.arcframework" -PublishOutputDir "Publish/P3R/ToUpload"
./Publish.ps1 -ProjectPath "p3rpc.arcframework.testmod/p3rpc.arcframework.testmod.csproj" -PackageName "p3rpc.arcframework.testmod" -PublishOutputDir "Publish/P3RTest/ToUpload"