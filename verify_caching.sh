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

echo "2. Initial GetPatients (Cache Miss & Populate)..."
# Measure time
START=$(date +%s%N)
curl -s -X GET $API_URL/patients -H "Authorization: Bearer $TOKEN_A" > /dev/null
END=$(date +%s%N)
DURATION_MISS=$((($END - $START)/1000000))
echo "Duration (Miss): ${DURATION_MISS}ms"

echo "3. Second GetPatients (Cache Hit - Should be faster)..."
START=$(date +%s%N)
curl -s -X GET $API_URL/patients -H "Authorization: Bearer $TOKEN_A" > /dev/null
END=$(date +%s%N)
DURATION_HIT=$((($END - $START)/1000000))
echo "Duration (Hit): ${DURATION_HIT}ms"

# Check Redis Key (Optional, requires redis-cli access)
echo "4. Checking Redis Keys (Tenant Scoped)..."
docker exec clinic-pos-redis redis-cli KEYS "tenant:tenant-a:patients:list:*"

echo "5. Create Patient (Invalidate Cache)..."
RANDOM_PHONE="555-$(date +%s)"
curl -s -o /dev/null -X POST $API_URL/patients \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN_A" \
  -d "{\"firstName\": \"Cache\", \"lastName\": \"Tester\", \"phoneNumber\": \"$RANDOM_PHONE\"}"

echo "5b. Checking Redis Keys (Should be empty)..."
KEYS=$(docker exec clinic-pos-redis redis-cli KEYS "tenant:tenant-a:patients:list:*")
if [ -z "$KEYS" ]; then
    echo "PASS: Cache invalidated (No keys found)."
else
    echo "FAIL: Cache NOT invalidated. Keys found: $KEYS"
fi

echo "6. GetPatients after Create (Cache Miss & Populate)..."
START=$(date +%s%N)
curl -s -X GET $API_URL/patients -H "Authorization: Bearer $TOKEN_A" > /dev/null
END=$(date +%s%N)
DURATION_REPOPULATE=$((($END - $START)/1000000))
echo "Duration (Re-pop): ${DURATION_REPOPULATE}ms"

echo "Done."
