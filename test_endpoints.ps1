$baseUrl = "http://localhost:5250/api/customers"

Write-Host "--- 1. Get All Customers ---"
$getAll = Invoke-RestMethod -Uri $baseUrl -Method Get
$getAll | ConvertTo-Json -Depth 2
Write-Host "`n"

Write-Host "--- 2. Create Customer ---"
$newCustomer = @{
    name = "Test User"
    email = "test@example.com"
    phoneNumber = "1112223333"
    status = "Active"
} | ConvertTo-Json

$created = Invoke-RestMethod -Uri $baseUrl -Method Post -Body $newCustomer -ContentType "application/json"
$created | ConvertTo-Json
$createdId = $created.id
Write-Host "`n"

Write-Host "--- 3. Get Created Customer By Id ---"
$getById = Invoke-RestMethod -Uri "$baseUrl/$createdId" -Method Get
$getById | ConvertTo-Json
Write-Host "`n"

Write-Host "--- 4. Update Customer ---"
$updatedCustomer = @{
    name = "Test User Updated"
    email = "test.updated@example.com"
    phoneNumber = "9998887777"
    status = "Inactive"
} | ConvertTo-Json

Invoke-RestMethod -Uri "$baseUrl/$createdId" -Method Put -Body $updatedCustomer -ContentType "application/json"
Write-Host "Update request sent.`n"

Write-Host "--- 5. Patch Customer ---"
$patchedCustomer = @{
    status = "Suspended"
} | ConvertTo-Json

Invoke-RestMethod -Uri "$baseUrl/$createdId" -Method Patch -Body $patchedCustomer -ContentType "application/json"
Write-Host "Patch request sent.`n"

Write-Host "--- 6. Get Patched Customer By Id ---"
$getPatched = Invoke-RestMethod -Uri "$baseUrl/$createdId" -Method Get
$getPatched | ConvertTo-Json
Write-Host "`n"

Write-Host "--- 7. Delete Customer ---"
Invoke-RestMethod -Uri "$baseUrl/$createdId" -Method Delete
Write-Host "Delete request sent.`n"

Write-Host "--- 8. Verify Deletion ---"
try {
    Invoke-RestMethod -Uri "$baseUrl/$createdId" -Method Get
} catch {
    Write-Host "Confirmed deleted. Error: $_"
}
