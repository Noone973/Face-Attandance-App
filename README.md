# Face-Attandance-App

A sophisticated facial recognition-based attendance system built with C# and EMGU CV. This system automatically registers faces and records attendance when recognized individuals are detected.

# Table of Contents
## 1. Features
## 2. System Requirements
## 3. Installation
## 4. Setup Instructions
## 5. Usage Guide
## 6. File Structure
## 7. Troubleshooting
## 8. Technical Details
## 9. Privacy & Security

# Features
Face Registration
Multi-sample Capture: Automatically captures 20 face samples for better accuracy

Real-time Preview: Live webcam feed with face detection overlay

User Management: Register students with ID and name

Retraining Capability: Update existing user profiles

# Attendance Tracking
Automatic Recognition: Identifies registered faces in real-time

Confidence Scoring: Measures recognition accuracy (lower = better)

Duplicate Prevention: Avoids multiple entries for the same day

Manual Fallback: Option for manual attendance entry

CSV Export: All attendance records saved in structured format

# Advanced Capabilities
LBPH Algorithm: Local Binary Patterns Histograms for robust recognition

Real-time Processing: Live video processing at 30 FPS

Visual Feedback: Color-coded face recognition (Green=Recognized, Red=Unknown)

Data Persistence: All data saved locally for offline use

# System Requirements

# Minimum Requirements
OS: Windows 10/11 (64-bit)

CPU: Intel i3 or equivalent (2.0 GHz+)

RAM: 4GB minimum, 8GB recommended

Storage: 500MB free space

Webcam: 720p HD camera or better

.NET: .NET Framework 4.8 or .NET 6.0+

# Recommended Specifications
CPU: Intel i5 or AMD Ryzen 5 (3.0 GHz+)

RAM: 16GB for optimal performance

Webcam: 1080p with good low-light performance

Lighting: Well-lit environment for better face detection

# Installation
Step 1: Prerequisites Installation
Install .NET Runtime:
https://dotnet.microsoft.com/download/dotnet/6.0

Install Visual Studio (Optional for Development):
https://visualstudio.microsoft.com/downloads/

Step 2: Project Setup
git clone https://github.com/Noone973/Face-Attandance-App.git
cd Face-Attendance-App

# Package Manager Console in Visual Studio:
Install Required NuGet Packages
Install-Package Emgu.CV
Install-Package Emgu.CV.Bitmap
Install-Package Emgu.CV.runtime.windows

# Or using .NET CLI:
dotnet add package Emgu.CV
dotnet add package Emgu.CV.Bitmap
dotnet add package Emgu.CV.runtime.windows

Download Haar Cascade File
Download haarcascade_frontalface_default.xml from OpenCV repository
Place it in output directory (bin/Debug)

# Direct download link:
https://github.com/opencv/opencv/blob/master/data/haarcascades/haarcascade_frontalface_default.xml

# Step 3: Build and Run
# Build the project
dotnet build

# Run the application
dotnet run

# Setup Instructions

#First-Time Setup

Webcam Configuration
Ensure your webcam is properly connected
Grant camera permissions when prompted
Test camera in Windows Camera app first

Environment Setup
Choose a well-lit room with consistent lighting
Position camera at eye level
Ensure plain background for better detection
File Permissions
Run the application as Administrator if facing file access issues
Ensure write permissions in the application directory

# Usage Guide

1. Face Registration

Step-by-Step Process:
Launch Application
Select Option 1 - Register New Face
=== Face Attendance System ===
1. Register New Face
2. Start Attendance Capture
3. View Registered Users
4. Exit
Select option: 1

Enter User Details
=== Face Registration ===
Enter Student ID: 2024001
Enter Full Name: Kutlwano Mokheseng

## Capture Face Samples
Position face clearly in camera view
System automatically captures 20 samples
Move slightly between captures for variety
Press 'q' to cancel anytime

Training Completion
text
Training face recognizer...
Training complete! Registered users: 1
Successfully registered Kutlwano Mokheseng (2024001)

## 2. Attendance Capture

Automatic Mode:
Select Option 2 - Start Attendance Capture
System automatically recognizes registered faces
Attendance recorded with timestamp and confidence score
Recognized faces show in green with name
Unknown faces show in red

Manual Mode:
Press 'm' during attendance capture
Enter Student ID manually
Useful for system failures or new registrations

## 3. View Records
View Registered Users:
Select Option 3 to see all registered individuals
Attendance Records:
Check attendance.csv for detailed records
Columns: Timestamp, StudentID, Name, Confidence

Don't mess up the file structure, well i don't care!

## Troubleshooting
# 1. Webcam Not Detected
Error: Cannot access webcam!
Solutions:

Check if another application is using the camera
Update webcam drivers
Try different USB port
Run as Administrator

# 2. Face Detection Poor
No faces detected or low accuracy
Solutions:

Improve lighting conditions
Ensure face is clearly visible
Remove glasses/hats if causing issues
Position camera at eye level

# 3. Recognition Accuracy Low
High confidence scores (>70)

Solutions:
Re-register with better lighting
Capture more varied angles during registration
Clean camera lens
Retrain with Option 1 (retrain existing user)

# 4. File Access Errors
Permission denied for file operations
Solutions:

Run as Administrator
Check antivirus software isn't blocking
Ensure sufficient disk space

## Performance Optimization
For Better Accuracy:
Use consistent lighting during registration and recognition
Register faces from multiple angles
Ensure high-quality webcam
Keep background simple and consistent

For Better Performance:
Close other camera applications
Ensure good CPU performance
Use wired connection for stable power

## Technical Details
# Algorithms Used
Face Detection: Haar Cascade Classifier
Face Recognition: LBPH (Local Binary Patterns Histograms)
Image Processing: Grayscale conversion, histogram equalization
Recognition Process
Frame Capture → Face Detection → Preprocessing → Feature Extraction → Matching → Decision
Confidence Scores
< 50: Excellent match
50-70: Good match
70-100: Poor match
> 100: Unknown person

Data Storage
Images: 100x100 grayscale JPEG
Model: YAML format (OpenCV compatible)
Records: CSV with timestamps
Metadata: Text files for user management


## Privacy & Security
Data Protection
All data stored locally on your machine
No internet connectivity required
Face images stored in encrypted directories
Attendance records contain only metadata

Privacy Features
Users can delete their registration data
No biometric data transmitted
Optional manual attendance mode
Local processing only
Compliance
GDPR compliant (local data processing)
FERPA compliant for educational use
No cloud services involved

Support
Getting Help
Check this README and troubleshooting section first

Review generated log files in application directory

Ensure all prerequisites are properly installed

Reporting Issues
When reporting issues, please include:

Windows version and .NET version

Webcam model and specifications

Error messages and screenshots

Steps to reproduce the issue

License
This project is licensed under the MIT License - see the LICENSE file for details.


Do whatever you want forget about the license. Ciao 🤣💪🏾




