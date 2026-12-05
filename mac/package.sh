#!/bin/bash
# Turns `dotnet publish` output into WRead.app and a disk image. Runs on macOS (see .github/workflows/build.yml).
# Usage: mac/package.sh osx-arm64|osx-x64 <publish folder>
set -euo pipefail
rid="$1"; published="$2"; arch="${rid#osx-}"
app="dist/WRead.app"
rm -rf dist; mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources"
cp -R "$published/." "$app/Contents/MacOS/"
cp mac/Info.plist "$app/Contents/Info.plist"

# App icon in every size macOS asks for, from one 1024 px picture.
iconset="$(mktemp -d)/WRead.iconset"; mkdir -p "$iconset"
for s in 16 32 128 256 512; do
  sips -z "$s" "$s" mac/AppIcon.png --out "$iconset/icon_${s}x${s}.png" >/dev/null
  d=$((s * 2)); sips -z "$d" "$d" mac/AppIcon.png --out "$iconset/icon_${s}x${s}@2x.png" >/dev/null
done
iconutil -c icns "$iconset" -o "$app/Contents/Resources/WRead.icns"
chmod +x "$app/Contents/MacOS/WRead"

# Ad-hoc signature: Apple silicon refuses to run unsigned code. The app is not notarised,
# so the first launch needs right-click > Open (see README).
codesign --force --deep --sign - "$app"
codesign --verify --deep --strict "$app"

# Disk image with a shortcut to Applications, so installing is a drag.
mkdir -p dist/dmg; cp -R "$app" dist/dmg/; ln -s /Applications dist/dmg/Applications
# hdiutil on build machines sometimes fails with "Resource busy" while the system scans new files; try again.
for attempt in 1 2 3 4 5; do
  if hdiutil create -volname "WRead" -srcfolder dist/dmg -ov -format UDZO "dist/WRead-macOS-$arch.dmg"; then break; fi
  if [ "$attempt" = 5 ]; then exit 1; fi
  echo "hdiutil failed, trying again ($attempt)"; sleep $((attempt * 5))
done
rm -rf dist/dmg
echo "Built dist/WRead-macOS-$arch.dmg"
