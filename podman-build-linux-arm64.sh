#!/bin/sh
# Run it with ". podman-build-linux-arm64.sh"
podman build --platform linux/arm64 -t feedfromhtml:5.26.12.8 -t feedfromhtml:latest -f Dockerfile .