# Unity Installation Guide for Call of Duty 3 Remake

## Recommended Approach: Unity Hub (Best for Managing Multiple Versions)

### Step 1: Download Unity Hub
1. Go to [https://unity.com/download](https://unity.com/download)
2. Click "Download Unity Hub"
3. Choose the Linux AppImage version

### Step 2: Install Unity Hub
```bash
# Make the AppImage executable
chmod +x UnityHub.AppImage

# Run it (first time may require FUSE installation)
./UnityHub.AppImage

# If you get FUSE errors, install it:
sudo apt install libfuse2
```

### Step 3: Install Unity Editor via Unity Hub
1. Open Unity Hub
2. Go to the "Installs" tab
3. Click "Add" button
4. Select:
   - **Unity Version:** 2022.3.x LTS (Recommended) or 2023.2.x LTS
   - **Modules to Include:**
     - Documentation
     - Windows Build Support (if needed)
     - macOS Build Support (if needed)
     - **Linux Build Support** (Selected by default)
     - iOS Build Support (for mobile targeting)
     - Android Build Support (for mobile targeting)
     - WebGL Build Support
     - Unity Cottage (for asset store access)

## Alternative: Direct Debian Package Installation (Ubuntu/Debian)

### Step 1: Add Unity Repository
```bash
# Download and add the repository key
wget -qO - https://hub.unity3d.com/linux/keys/public | sudo apt-key add -

# Add the repository
sudo apt-add-repository 'deb https://hub.unity3d.com/linux/repos/deb stable main'

# Update package list
sudo apt update
```

### Step 2: Install Unity Editor
```bash
# Install Unity Editor (this will install the latest LTS version)
sudo apt install unity-editor

# Or install a specific version:
# sudo apt install unity-editor-2022.3.x
```

## Verification
After installation, verify Unity is installed:
```bash
/opt/Unity/Hub/Editor/2022.3.x/Editor/Unity -version
# or if installed via apt
/opt/unity/Editor/Unity -version
```

## Post-Installation Setup

### 1. Activate Unity License
- First launch will require signing in with a Unity ID
- Free personal license is sufficient for this project
- Follow the activation prompts

### 2. Install Recommended Modules
If using direct install, you may need to add modules separately:
- Unity Hub is still recommended for managing modules
- Or use the Unity Download Assistant

### 3. Configure External Tools (Optional but Recommended)
- **Script Editor:** Visual Studio Code (already likely installed)
- **External Script Editor:** Set in Unity Preferences → External Tools

## Troubleshooting Common Issues

### "libfuse2 missing" Error (AppImage)
```bash
sudo apt install libfuse2
```

### Permission Denied with AppImage
```bash
chmod +x UnityHub.AppImage
./UnityHub.AppImage
```

### Unity Hub Won't Launch
- Try running from terminal to see error messages
- Ensure you have graphic drivers installed
- Try `./UnityHub.AppImage --no-sandbox`

### Installation Fails Due to Missing Dependencies
```bash
sudo apt install -y libgconf-2-4 libnss3 libgdk-pixbuf2.0-0 libgtk-3-0 libxss1
```

## Recommended Unity Version for This Project
- **Primary:** Unity 2022.3.x LTS (Long Term Support)
  - Most stable, best URP support
  - Matches project requirements
- **Alternative:** Unity 2023.2.x LTS
  - Newer features, slightly less mature
  - Also good for URP projects

## After Installation
Once Unity is installed:
1. Open Unity Hub
2. Add your project: `/home/latitude/CallOfDuty3Remake/` or `/home/latitude/UnityProject/`
3. The editor will prompt to upgrade if needed
4. Proceed with asset import and URP setup

## Useful Links
- Unity Download: https://unity.com/download
- Unity System Requirements: https://unity.com/products/unity-personal
- URP Documentation: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0
- Asset Store: https://assetstore.unity.com/