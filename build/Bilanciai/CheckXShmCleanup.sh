#!/bin/sh
# Run a self-terminating XShm client in a private IPC namespace shared with its X server.
set -eu
test "$#" -gt 0 && test -r /proc/sysvipc/shm || exit 2

"$@" &
client=$!
attached=0
while kill -0 "$client" 2>/dev/null; do
    if awk -v pid="$client" '$5 == pid && $7 >= 2 { found=1 } END { exit !found }' /proc/sysvipc/shm; then
        attached=1
        break
    fi
    sleep 0.1
done
wait "$client"
if [ "$attached" -ne 1 ]; then
    echo "No shared segment observed for client $client" >&2
    exit 2
fi

# Give X11 time to process the client disconnect before checking the last detach.
sleep 1
awk -v pid="$client" '
    $5 == pid { count++; bytes += $4 }
    END {
        printf "client=%d residual_segments=%d residual_bytes=%d\n", pid, count, bytes
        exit (count > 0)
    }
' /proc/sysvipc/shm
