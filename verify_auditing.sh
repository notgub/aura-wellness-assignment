#!/bin/bash

# Configuration
API_URL="http://localhost:5152/api"
TENANT_A="tenant-a"
USERNAME_A="admin@tenant-a.com"
PASSWORD="password"

echo "1. Login as Admin Tenant A..."
RESPONSE_LOGIN=$(curl -s -X POST $API_URL/auth/login \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: $TENANT_A" \
  -d "{\"username\": \"$USERNAME_A\", \"password\": \"$PASSWORD\"}")
  
TOKEN_A=$(echo $RESPONSE_LOGIN | jq -r .token)

if [ "$TOKEN_A" == "null" ]; then
    echo "Login failed."
    echo $RESPONSE_LOGIN
    exit 1
fi

echo "2. Create Patient (Verify Audit Fields)..."
RANDOM_PHONE="555-AUDIT-$(date +%s)"
RESPONSE_CREATE=$(curl -s -X POST $API_URL/patients \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN_A" \
  -d "{\"firstName\": \"Audit\", \"lastName\": \"Test\", \"phoneNumber\": \"$RANDOM_PHONE\"}")

echo "Response:"
echo $RESPONSE_CREATE | jq .

CREATED_AT=$(echo $RESPONSE_CREATE | jq -r .createdAt)
CREATED_BY=$(echo $RESPONSE_CREATE | jq -r .createdBy)

echo "---------------------------------------------------"
echo "CreatedAt: $CREATED_AT"
echo "CreatedBy: $CREATED_BY"

if [ "$CREATED_AT" != "null" ] && [ "$CREATED_BY" != "null" ] && [ "$CREATED_BY" != "" ]; then
    echo "PASS: Audit fields are populated."
else
    echo "FAIL: Audit fields are missing or empty."
    exit 1
fi
