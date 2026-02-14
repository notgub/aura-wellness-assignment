#!/bin/bash
set -e

echo "Waiting for API..."
sleep 10

echo "1. Login as Admin Tenant A"
TOKEN_A=$(curl -s -X POST http://localhost:5152/api/auth/login \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: tenant-a" \
  -d '{"username": "admin@tenant-a.com", "password": "password"}' | jq -r .token)

echo "Token A: ${TOKEN_A:0:20}..."

echo "2. Login as Admin Tenant B"
TOKEN_B=$(curl -s -X POST http://localhost:5152/api/auth/login \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: tenant-b" \
  -d '{"username": "admin@tenant-b.com", "password": "password"}' | jq -r .token)

echo "Token B: ${TOKEN_B:0:20}..."

echo "3. Create Patient in Tenant A (Alice)"
curl -s -i -X POST http://localhost:5152/api/patients \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN_A" \
  -d '{"firstName": "Alice", "lastName": "Test", "phoneNumber": "111-1111"}'

echo "4. Verify Tenant Isolation: Get Patients as Tenant B (Should be empty or not contain Alice)"
RESPONSE_B=$(curl -s -X GET http://localhost:5152/api/patients -H "Authorization: Bearer $TOKEN_B")
echo "Tenant B Patients: $RESPONSE_B"

if [[ "$RESPONSE_B" == *"Alice"* ]]; then
  echo "FAIL: Tenant Isolation Broken - Alice found in Tenant B"
  exit 1
else
  echo "PASS: Tenant Isolation Verified"
fi

echo "5. Duplicate Phone Test (Tenant A)"
# Try to create same number in Tenant A
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X POST http://localhost:5152/api/patients \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN_A" \
  -d '{"firstName": "Bob", "lastName": "Builder", "phoneNumber": "111-1111"}')

if [ "$HTTP_CODE" -eq 409 ]; then
  echo "PASS: Duplicate Phone Prevented (409 Conflict)"
else
  echo "FAIL: Duplicate Phone Allowed (Code: $HTTP_CODE)"
  exit 1
fi

echo "6. Duplicate Phone Test (Tenant B) - Should Succeed"
HTTP_CODE_B=$(curl -s -o /dev/null -w "%{http_code}" -X POST http://localhost:5152/api/patients \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN_B" \
  -d '{"firstName": "Charlie", "lastName": "Chaplin", "phoneNumber": "111-1111"}')

if [ "$HTTP_CODE_B" -eq 200 ] || [ "$HTTP_CODE_B" -eq 201 ]; then
  echo "PASS: Duplicate Phone Allowed in Different Tenant"
else
  echo "FAIL: Duplicate Phone Blocked in Different Tenant (Code: $HTTP_CODE_B)"
  exit 1
fi

echo "ALL CHECKS PASSED"
