#!/bin/bash
# Call of Duty 3 Remake - Asset Downloader
# Downloads Sketchfab models (requires manual login) and SoundBible sound effects
# Unity Asset Store assets MUST be downloaded through Unity Editor

set -e  # Exit on any error

echo "=== Call of Duty 3 Remake Asset Downloader ==="
echo "This script will download:"
echo "  - Sound effects from SoundBible (direct download)"
echo "  - Provides instructions for Sketchfab models (requires manual download)"
echo "  - Provides instructions for Unity Asset Store assets (requires Unity Editor)"
echo ""

# Create directories
mkdir -p /home/latitude/CallOfDuty3Remake/Assets/Audio/SFX
mkdir -p /home/latitude/CallOfDuty3Remake/Assets/Models/Characters/Allied
mkdir -p /home/latitude/CallOfDuty3Remake/Assets/Models/Characters/Enemy
mkdir -p /home/latitude/CallOfDuty3Remake/Assets/Models/Weapons
mkdir -p /home/latitude/CallOfDuty3Remake/Assets/Models/Vehicles
mkdir -p /home/latitude/CallOfDuty3Remake/Assets/Models/Environment

# SoundBible Sound Effects
echo "Downloading Sound Effects from SoundBible..."
cd /home/latitude/CallOfDuty3Remake/Assets/Audio/SFX

# Rifle shot
echo "  Downloading rifle sound..."
wget -O rifle_shot.wav "https://soundbible.com/grab.php?id=1881&type=wav" || echo "Failed to download rifle sound"

# Machine gun
echo "  Downloading machine gun sound..."
wget -O machine_gun.wav "https://soundbible.com/grab.php?id=2041&type=wav" || echo "Failed to download machine gun sound"

# Explosion
echo "  Downloading explosion sound..."
wget -O explosion.wav "https://soundbible.com/grab.php?id=1722&type=wav" || echo "Failed to download explosion sound"

echo "Sound effects download complete!"
echo ""

# Provide instructions for other assets
echo "=== MANUAL DOWNLOAD REQUIRED ==="
echo ""
echo "1. UNITY ASSET STORE ASSETS (Require Unity Editor):"
echo "   Launch Unity Editor, open Asset Store (Window -> Asset Store), then:"
echo "   a) WW2 Armed Forces Demo:"
echo "      https://assetstore.unity.com/packages/3d/vehicles/land/ww2-armed-forces-demo-184465"
echo "   b) Low Poly 3D Stylized Guns - WW2 (US):"
echo "      https://assetstore.unity.com/packages/3d/props/weapons/lowpoly-3d-stylized-guns-ww2-u-s-207761"
echo "   c) Polygon War Pack - Art by Synty:"
echo "      https://assetstore.unity.com/packages/3d/environments/historic/polygon-war-pack-art-by-synty-106992"
echo ""
echo "2. SKETCHFAB MODELS (Require free Sketchfab account):"
echo "   Visit each URL, login, and download FBX/OBJ format:"
echo "   a) WW2 German Wehrmacht Soldier:"
echo "      https://sketchfab.com/3d-models/ww2-german-wehrmacht-soundier-8f519608b01247fbb9d7bc119ce961ff"
echo "   b) Low Poly WW2 Soldier:"
echo "      https://sketchfab.com/3d-models/low-poly-ww2-soldier-045513909a684d259d59f2a1217f45d9"
echo ""
echo "3. PLACE DOWNLOADED FILES IN:"
echo "   - Enemy Models: Assets/Models/Characters/Enemy/"
echo "   - Allied Models: Assets/Models/Characters/Allied/"
echo "   - Weapons: Assets/Models/Weapons/ or Assets/Prefabs/Weapons/"
echo "   - Vehicles: Assets/Models/Vehicles/ or Assets/Prefabs/Vehicles/"
echo "   - Environment: Assets/Models/Environment/ or Assets/Prefabs/Environment/"
echo ""
echo "=== NEXT STEPS ==="
echo "1. Install Unity (see UNITY_INSTALLATION_GUIDE.md)"
echo "2. Run this script again after Unity installation to verify setup"
echo "3. Import Asset Store packages through Unity Editor"
echo "4. Place manually downloaded files in appropriate folders"
echo "5. Begin implementing core systems"
echo ""
echo "Download script completed. Remember to make it executable: chmod +x download_assets.sh"
