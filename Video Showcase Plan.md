# Video Showcase Plan: Clipboard Saver

## 🎯 Goal
Create a 30-second, high-energy demo that proves the app solves the "Save As..." friction.

## 🎞️ Script & Storyboard

| Time | Scene | Visual Action | Text Overlay / Hook |
| :--- | :--- | :--- | :--- |
| **00:00** | **The Problem** | Person takes a screenshot (Win+Shift+S) -> Opens Paint -> Pastes -> Clicks Save As -> Navigates folders. | **"Saving screenshots is slow."** |
| **00:05** | **The Solution** | Clipboard Saver logo flashes (or the Raycast-style UI). | **"Meet Clipboard Saver."** |
| **00:08** | **Feature 1: Smart Path** | Open a folder `D:/Projects/Assets`. Take a screenshot. Press `Ctrl+Alt+V`. File instantly appears in the folder. | **"Saves directly to your active folder."** |
| **00:15** | **Feature 2: Multi-Tab** | Open 3 tabs in File Explorer. Select the 3rd tab. Paste. File appears ONLY in that tab. | **"Multi-tab aware."** |
| **00:20** | **Feature 3: Text Support** | Copy a snippet of code or text. Press `Ctrl+Alt+V`. A `.txt` file appears. | **"Saves text clips too."** |
| **00:25** | **Feature 4: Right-Click** | Right-click in a folder -> "Paste here" menu item visible. | **"Context menu integration."** |
| **00:28** | **Call to Action** | Show the settings UI (sleek dark mode). | **"Free. Open Source. Fast."** |

---

## 📹 Recording Instructions (How to Record)

### 1. Preparation
* **Resolution**: Record at 1920x1080 or better.
* **Cursor**: Enable a cursor highlighter (yellow circle) so viewers can follow the clicks.
* **Desktop**: Clean up your desktop! Use a neutral wallpaper.

### 2. Shot List (Perform these steps)
* **Shot A (The Slow Way)**: Screen record yourself doing the "Paint + Save As" dance. Be intentionally slow.
* **Shot B (The Magic)**: 
    1. Open Explorer to a folder named `Testing`.
    2. Go to a website, screenshot a cool logo.
    3. Back to Explorer, hit your hotkey. 
    4. **WAIT 1 SECOND** for the file to appear. Zoom in on the file appearing.
* **Shot C (The Tab Switch)**:
    1. Open File Explorer with two tabs: `Folder 1` and `Folder 2`.
    2. Have `Folder 2` active.
    3. Screenshot something else. 
    4. Paste. Show that `Folder 1` is still empty and `Folder 2` has the file.
* **Shot D (Context Menu)**:
    1. Right-click in empty space.
    2. Hover over "Paste here".
    3. Click it.

### 3. Technical Tips
* **Format**: Export as `.mp4` or `.webm`.
* **Bitrate**: High bitrate (at least 5Mbps) to keep the text crisp.
* **Audio**: (Optional) Use a fast, upbeat lo-fi track or cinematic "woosh" sound effects when files appear.

---

## 🚀 Posting Strategy

### For the Landing Page
* Place this video in the **Hero Section** (right side or below the title).
* Set it to **Autoplay + Muted + Loop**.
* **CRITICAL**: Use a video tag: `<video src="showcase.mp4" autoplay muted loop playsinline></video>`

### For Reddit (r/windows, r/productivity)
* Upload the video directly to Reddit (don't link YouTube). Native videos get 10x more views.
* Use a title like: *"I hated the Windows screenshot workflow, so I built a tool to fix it."*
* Comment your download link immediately after posting.

🚨 **Next Step**: Start recording! I can help you implement the `<video>` tag on your landing page once the file is ready.
