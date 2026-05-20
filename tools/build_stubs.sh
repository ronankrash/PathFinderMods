#!/bin/bash
set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
STUBS_DIR="$SCRIPT_DIR/stubs"
OUTPUT_BASE="${1:-$SCRIPT_DIR/../GameStubs}"
MANAGED="$OUTPUT_BASE/Wrath_Data/Managed"
UMM_DIR="$MANAGED/UnityModManager"

mkdir -p "$MANAGED" "$UMM_DIR"

echo "Building stub assemblies..."

# Build all stub projects
dotnet build "$STUBS_DIR/UnityEngine.CoreModule/UnityEngine.CoreModule.csproj" -c Release -o "$MANAGED" --nologo -v q
dotnet build "$STUBS_DIR/UnityEngine.UI/UnityEngine.UI.csproj" -c Release -o "$MANAGED" --nologo -v q
dotnet build "$STUBS_DIR/Harmony/Harmony.csproj" -c Release -o "$UMM_DIR" --nologo -v q
dotnet build "$STUBS_DIR/UnityModManager/UnityModManager.csproj" -c Release -o "$UMM_DIR" --nologo -v q
dotnet build "$STUBS_DIR/AssemblyCSharp/AssemblyCSharp.csproj" -c Release -o "$MANAGED" --nologo -v q
dotnet build "$STUBS_DIR/DOTween/DOTween.csproj" -c Release -o "$MANAGED" --nologo -v q

# Build and copy EmptyStubs, then duplicate as each needed DLL name
dotnet build "$STUBS_DIR/EmptyStubs/EmptyStubs.csproj" -c Release -o /tmp/emptystub --nologo -v q

# Copy EmptyStubs.dll as each required empty reference DLL
EMPTY_DLLS=(
    "Assembly-CSharp-firstpass"
    "UniRx"
    "Owlcat.Runtime.Core"
    "Core.Overlays"
    "Owlcat.Runtime.UI"
    "UnityEngine"
    "UnityEngine.InputLegacyModule"
    "UnityEngine.AccessibilityModule"
    "UnityEngine.AIModule"
    "UnityEngine.AnimationModule"
    "UnityEngine.AudioModule"
    "UnityEngine.ClothModule"
    "UnityEngine.ParticleSystemModule"
    "UnityEngine.PhysicsModule"
    "UnityEngine.Physics2DModule"
    "UnityEngine.ScreenCaptureModule"
    "UnityEngine.UIModule"
    "UnityEngine.UIElementsModule"
    "UnityEngine.InputModule"
    "UnityEngine.JSONSerializeModule"
    "UnityEngine.IMGUIModule"
    "UnityEngine.ImageConversionModule"
    "UnityEngine.TerrainModule"
    "UnityEngine.TextCoreModule"
    "UnityEngine.TextRenderingModule"
    "Unity.TextMeshPro"
    "UnityEngine.UnityWebRequestAudioModule"
    "UnityEngine.UnityWebRequestModule"
    "UnityEngine.UnityWebRequestWWWModule"
    "UnityEngine.UnityWebRequestTextureModule"
    "UnityEngine.AssetBundleModule"
)

for dll in "${EMPTY_DLLS[@]}"; do
    cp /tmp/emptystub/EmptyStubs.dll "$MANAGED/$dll.dll"
done

rm -rf /tmp/emptystub

echo ""
echo "Stub DLLs generated in: $OUTPUT_BASE"
ls -la "$MANAGED"/*.dll | wc -l
echo " DLLs in Managed/"
ls -la "$UMM_DIR"/*.dll | wc -l
echo " DLLs in UnityModManager/"
echo "Done!"
