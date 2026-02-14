#!/bin/bash

# Configuration
API_URL="http://localhost:5152/api"
TENANT_A="tenant-a"
USERNAME_A="admin@tenant-a.com"
PASSWORD="password"

echo "1. Login as Admin Tenant A..."
RESPONSE=$(curl -s -X POST $API_URL/auth/login \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: $TENANT_A" \
  -d "{\"username\": \"$USERNAME_A\", \"password\": \"$PASSWORD\"}")

echo "Login Response Head:"
echo "$RESPONSE" | head -n 20

TOKEN_A=$(echo $RESPONSE | jq -r .token)

if [ "$TOKEN_A" == "null" ]; then
    echo "Login failed. Response:"
    echo "$RESPONSE"
    exit 1
fi
echo "Token A: ${TOKEN_A:0:20}..."

# Get a Patient ID to use (Create one first just in case)
echo "2. Creating a Patient to book appointment for..."
PATIENT_RES=$(curl -s -X POST $API_URL/patients \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN_A" \
  -H "X-Tenant-Id: $TENANT_A" \
  -d '{"firstName": "Booker", "lastName": "T", "phoneNumber": "555-9999"}')

# Extract Patient ID (Assuming API returns the object with Id)
PATIENT_ID=$(echo $PATIENT_RES | jq -r .id)
if [ "$PATIENT_ID" == "null" ]; then
    # Try to get list if create failed (maybe duplicate phone)
    PATIENT_ID=$(curl -s -X GET $API_URL/patients -H "Authorization: Bearer $TOKEN_A" | jq -r '.[0].id')
fi
echo "Using Patient ID: $PATIENT_ID"

# 3. Create Appointment (Success)
START_TIME="2026-10-10T10:00:00Z"
BRANCH_ID=1

echo "3. Creating Appointment (Should Succeed)..."
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X POST $API_URL/appointments \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN_A" \
  -d "{\"branchId\": $BRANCH_ID, \"patientId\": $PATIENT_ID, \"startAt\": \"$START_TIME\", \"notes\": \"First Booking\"}")

if [ "$HTTP_CODE" == "201" ]; then
    echo "PASS: Appointment created successfully (201)."
else
    echo "FAIL: Expected 201, got $HTTP_CODE"
fi

# 4. Create Duplicate Appointment (Conflict)
echo "4. Creating Duplicate Appointment (Should Fail)..."
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X POST $API_URL/appointments \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN_A" \
  -d "{\"branchId\": $BRANCH_ID, \"patientId\": $PATIENT_ID, \"startAt\": \"$START_TIME\", \"notes\": \"Duplicate Booking\"}")

if [ "$HTTP_CODE" == "409" ]; then
    echo "PASS: Duplicate appointment prevented (409)."
else
    echo "FAIL: Expected 409, got $HTTP_CODE"
fi

echo "Done."
