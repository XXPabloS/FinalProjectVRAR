# VRainhax Garden (WIP) - Realitat Virtual i Augmentada (Fita 2)

<p align="center">
  <img src="Docs/Logo.png" width="30%" alt="Project Logo">
</p>

**Subject:** Realitat Virtual i Augmentada (Pràctica 3 - Repte d'Empresa: VRainhax)  
**Unity Version:** `6000.4.9f1` (URP + OpenXR + Meta XR All-in-One SDK)  
**GitHub Repository:** [Final Project VR AR](https://github.com/XXPabloS/FinalProjectVRAR)  
**Gameplay Video (Milestone 2):** [Watch Demo Video]([https://r.mtdv.me/watch?v=RijL5975J-](https://youtu.be/gd1eyUSk1KQ))

---

## 🌱 1. Description
**VRainhax Garden** is a **Mixed Reality (MR)** serious game focused on knee osteoarthritis rehabilitation for adults (ages 55–75). Using a calm, interactive virtual garden integrated into the user's real physical room via **Passthrough**, patients perform functional rehabilitation movements, such as controlled knee flexion (squats), weight shifts, and lateral stepping, through natural gardening tasks like planting seeds, watering crops, and harvesting fruit.

> **Milestone 2 (Setup Base) Scope:**  
> This build represents the foundational Unity architecture and **minimum viable gameplay loop** using greybox placeholders (no final 3D art, animations, or UI polish), focused on verifying Mixed Reality, Hand Tracking, floor-level calibration, and core interaction mechanics.

---

## 🧱 2. Meta XR & Unity Features Used

| Feature / Building Block | Use in the Project |
| :--- | :--- |
| **Passthrough (MR)** | Displays the real-world room through the Meta Quest 3/3S cameras so the virtual garden bed blends into the patient's physical environment. |
| **Camera Rig (`Floor Level`)** | Tracks head and hand positions relative to the real physical floor (`Y = 0`), enabling accurate height-drop / squat detection. |
| **Hand Tracking & Hand Grab** | Enables natural, controller-free interaction (pinch/grab) to pick up seeds, hold the watering can, and harvest fruit. |
| **HMD Rehab Tracker (`RehabTracker`)** | Reliably measures patient flexion/squat depth via head height delta relative to a calibrated baseline (chosen over Meta's MovementSDK for higher reliability in a rehabilitation context). |
| **World-Space UI** | Floating debug/feedback panel showing real-time patient height, flexion status, and step-by-step instructions in VR. |
| **Meta XR Simulator** | Allows full editor testing of Passthrough, hand tracking, and flexion mechanics without requiring a physical headset at all times. |

---

## 💻 3. Requirements & Editor Setup

### Hardware & Space
* **Meta Quest 3 / 3S** (recommended for color Passthrough and Hand Tracking).
* Clear, well-lit, non-slip physical area (~3 x 3 meters) with a stable chair nearby if seated adaptation is needed.

### Unity Editor Setup (For Developers)
* **Unity Version:** `6000.4.9f1` with **Android Build Support** (OpenJDK + Android SDK & NDK Tools).
* **OpenXR:** Enabled for both **Android** and **Standalone (PC)** (for Meta XR Simulator).
* **Input Handling:** If testing keyboard shortcuts (e.g., `C` to recalibrate) alongside XR in the Editor, set `Project Settings > Player > Other Settings > Active Input Handling` to **Both**.

---

## 📲 4. Installation (Meta Quest 3 / 3S)
1. Download and unzip the `.zip` build from the **[GitHub Releases](https://github.com/XXPabloS/FinalProjectVRAR/releases)** section.
2. Install the `.apk` file onto your Meta Quest 3/3S using **Meta Quest Developer Hub** or **SideQuest** (Developer Mode required).
3. Launch the app from your Quest library.

---

## 🖐️ 5. Controls & Interactions

| Action | Hand Tracking (Quest 3) | Meta XR Simulator (PC Debug) |
| :--- | :--- | :--- |
| **Grab Seed / Watering Can / Fruit** | Move hand to object + **Pinch / Grab** | Switch to `Hands` mode + **Left Click / Pinch** |
| **Move / Squat (Knee Flexion)** | Physically bend knees / step laterally | Move camera (`W A S D` / `Q E` / Crouch) |
| **Recalibrate Base Height** | Calibration button / session start | Press **`C`** key |

---

## 🌿 6. Core Gameplay Loop (How to Play)

<table>
  <tr>
    <td width="30%">
      <img src="Docs/Step1_Calibration.png" width="100%" alt="Calibration">
    </td>
    <td>
      <b>1. Initial Calibration</b><br>
      Stand (or sit) comfortably in front of the garden bed. The system detects the real floor (<code>Y = 0</code>) and sets your baseline height.
    </td>
  </tr>

  <tr>
    <td width="30%">
      <img src="Docs/Step2_Plant.png" width="100%" alt="Plant Seed">
    </td>
    <td>
      <b>2. Plant a Seed</b><br>
      Grab a <b>Seed</b> with your hands and place it into the target garden pot (positioned to encourage controlled flexion or lateral movement).
    </td>
  </tr>

  <tr>
    <td width="30%">
      <img src="Docs/Step3_Water.png" width="100%" alt="Water Plant">
    </td>
    <td>
      <b>3. Water the Crop</b><br>
      Grab the <b>Watering Can</b> and hold it over the planted pot until the sprout grows into a ripe fruit.
    </td>
  </tr>

  <tr>
    <td width="30%">
      <img src="Docs/Step4_Harvest.png" width="100%" alt="Harvest Fruit">
    </td>
    <td>
      <b>4. Harvest & Repeat</b><br>
      Pick up the grown <b>Fruit</b> and drop it into the collection basket to complete the cycle and receive visual/audio feedback.
    </td>
  </tr>
</table>

---

## 👥 7. Team Members & Roles

* **Ana Alcaraz** — *Game & Level Designer* « **GitHub:** [Audra0000](https://github.com/Audra0000)
* **Arthur Córdoba** — *3D Artist & Technical Artist* « **GitHub:** [000Arthur](https://github.com/000Arthur)
* **Haosheng Li** — *Programmer, Sound & QA Tester* « **GitHub:** [HaosLii](https://github.com/HaosLii)
* **Pablo Sanjose** — *XR Programmer* « **GitHub:** [XXPabloS](https://github.com/XXPabloS)
* **Joel Vicente** — *Gameplay Programmer* « **GitHub:** [Jowy02](https://github.com/Jowy02)
