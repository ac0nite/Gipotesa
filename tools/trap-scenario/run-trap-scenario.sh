#!/bin/bash
# usage: run-trap-scenario.sh <profile.conf> <logdir> [app-path]
set -u
source "$1"
LOGDIR="$2"
mkdir -p "$LOGDIR"; LOGDIR="$(cd "$LOGDIR" && pwd)"
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
APP="${3:-$ROOT/Builds/trap-scenario/template.app}"
BIN="$APP/Contents/MacOS/$(ls "$APP/Contents/MacOS")"
NET="-trapLatency $LATENCY -trapJitter $JITTER -trapLoss $LOSS"

"$BIN" -batchmode -nographics -logFile "$LOGDIR/host.log" \
    -trapRole host -trapSpawnAt "$SPAWN_AT" -trapSignalAt "$SIGNAL_AT" \
    -trapDuration "$HOST_DURATION" $NET &
HOST=$!
sleep "$CLIENT_DELAY"
"$BIN" -batchmode -nographics -logFile "$LOGDIR/client.log" \
    -trapRole client -trapAddress "$ADDRESS" -trapTimeout "$CLIENT_TIMEOUT" $NET &
CLIENT=$!
sleep "$LATE_DELAY"
"$BIN" -batchmode -nographics -logFile "$LOGDIR/late.log" \
    -trapRole late -trapAddress "$ADDRESS" -trapTimeout "$LATE_TIMEOUT" $NET &
LATE=$!

wait $CLIENT; C=$?
wait $LATE; L=$?
wait $HOST; H=$?
echo "exit host=$H client=$C late=$L"
grep -h "TRAPSCEN|" "$LOGDIR"/host.log "$LOGDIR"/client.log "$LOGDIR"/late.log > "$LOGDIR/trapscen-lines.txt"
cat "$LOGDIR/trapscen-lines.txt"
CHECKS=$(grep -c "|CHECK " "$LOGDIR/trapscen-lines.txt")
echo "checks=$CHECKS"
RATE_REJECTS=$(grep -c "rejected command: .*rate limit\|rejected place: .*rate limit" "$LOGDIR/host.log")
echo "rate rejects on host=$RATE_REJECTS"
PASSES=$(grep -c "RESULT PASS" "$LOGDIR/trapscen-lines.txt")
if [ $H -eq 0 ] && [ $C -eq 0 ] && [ $L -eq 0 ] && [ "$PASSES" -eq 3 ] && [ "$RATE_REJECTS" -ge 5 ]; then
    echo "TRAP SCENARIO RUN PASS"; exit 0
fi
echo "TRAP SCENARIO RUN FAIL"; exit 1
