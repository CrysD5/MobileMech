Write-Host "Publishing project..." -ForegroundColor Cyan
Push-Location .\PRU
dotnet publish -c Release -o ./publish
Pop-Location

Write-Host "Copying files to server..." -ForegroundColor Cyan
scp -i C:\Users\matri\.ssh\LightsailDefaultKey-us-east-2.pem -r ./PRU/publish/* ubuntu@3.148.96.160:/home/ubuntu/publish/

Write-Host "Restarting app on server..." -ForegroundColor Cyan
ssh -i C:\Users\matri\.ssh\LightsailDefaultKey-us-east-2.pem ubuntu@3.148.96.160 "sudo systemctl restart pru.service"

Write-Host "Deployment complete!" -ForegroundColor Green