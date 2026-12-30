#!/bin/bash
# bash tools/store/pack.sh ios.zip public.pem outdir : encrypts the Xcode project for the public repository
set -e; mkdir -p "$3"; P=$(mktemp); openssl rand -hex 32 > "$P"
openssl enc -aes-256-cbc -pbkdf2 -pass "file:$P" -in "$1" | split -b 45m -d -a 3 - "$3/ios.enc."
openssl pkeyutl -encrypt -pubin -inkey "$2" -pkeyopt rsa_padding_mode:oaep -in "$P" -out "$3/pass.bin"; rm -f "$P"; ls -l "$3"
