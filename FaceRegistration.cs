using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace FaceAttendanceApp
{
    public static class FaceRegistration
    {
        private static string _dataFolder = "FaceData";
        private static int _samplesPerUser = 20; 
        private static int _sampleCount = 0;

        public static void RegisterFace()
        {
            Console.WriteLine("\n=== Face Registration ===");
            Console.Write("Enter Student ID: ");
            string studentId = Console.ReadLine();
            
            Console.Write("Enter Full Name: ");
            string fullName = Console.ReadLine();

            string userIdentifier = $"{studentId}_{fullName}";
            
            if (IsUserRegistered(userIdentifier))
            {
                Console.WriteLine("User already registered! Do you want to retrain? (y/n)");
                if (Console.ReadLine().ToLower() != "y") return;
            }

            Console.WriteLine($"\nPreparing to capture {_samplesPerUser} face samples...");
            Console.WriteLine("Please position your face clearly in the camera view.");
            Console.WriteLine("Press 'c' to capture samples automatically.");
            Console.WriteLine("Press 'q' to cancel registration.");
            
            if (CaptureFaceSamples(userIdentifier))
            {
                Console.WriteLine($"\nSuccessfully registered {fullName} ({studentId})");
                RetrainRecognizer();
            }
            else
            {
                Console.WriteLine("\nFace registration failed!");
            }
        }

        private static bool IsUserRegistered(string userIdentifier)
        {
            var users = File.Exists("registeredUsers.txt") ? 
                File.ReadAllLines("registeredUsers.txt").ToList() : new List<string>();
            return users.Contains(userIdentifier);
        }

        private static bool CaptureFaceSamples(string userIdentifier)
        {
            using (var capture = new VideoCapture(0))
            {
                if (!capture.IsOpened)
                {
                    Console.WriteLine("Error: Cannot access webcam!");
                    return false;
                }

                CvInvoke.NamedWindow("Face Registration");
                var faceSamples = new List<Image<Gray, byte>>();
                _sampleCount = 0;

                string userFolder = Path.Combine(_dataFolder, userIdentifier);
                if (!Directory.Exists(userFolder))
                    Directory.CreateDirectory(userFolder);

                Console.WriteLine($"\nCapturing samples: 0/{_samplesPerUser}");

                while (_sampleCount < _samplesPerUser)
                {
                    var frame = capture.QueryFrame()?.ToImage<Bgr, byte>();
                    if (frame == null) continue;

                    var grayFrame = frame.Convert<Gray, byte>();
                    var faces = Program._faceCascade.DetectMultiScale(grayFrame, 1.1, 5, new Size(100, 100));

                    
                    foreach (var face in faces)
                    {
                        frame.Draw(face, new Bgr(Color.Lime), 2);
                        
                        
                        var faceImage = grayFrame.Copy(face).Resize(100, 100, Inter.Cubic);
                        faceSamples.Add(faceImage);
                        
                        
                        string samplePath = Path.Combine(userFolder, $"sample_{_sampleCount + 1}.jpg");
                        faceImage.Save(samplePath);
                        
                        _sampleCount++;
                        Console.WriteLine($"Capturing samples: {_sampleCount}/{_samplesPerUser}");
                    }


                    CvInvoke.PutText(frame, $"Samples: {_sampleCount}/{_samplesPerUser}", 
                        new Point(10, 30), FontFace.HersheySimplex, 0.7, new MCvScalar(0, 255, 0), 2);
                    CvInvoke.PutText(frame, "Press 'q' to cancel", 
                        new Point(10, 60), FontFace.HersheySimplex, 0.5, new MCvScalar(0, 255, 0), 1);

                    CvInvoke.Imshow("Face Registration", frame);

                    int key = CvInvoke.WaitKey(1);
                    if (key == 'q') 
                    {
                        Console.WriteLine("Registration cancelled!");
                        return false;
                    }

                    
                    System.Threading.Thread.Sleep(200);
                }

                CvInvoke.DestroyWindow("Face Registration");
                return true;
            }
        }

        private static void RetrainRecognizer()
        {
            Console.WriteLine("Training face recognizer...");

            var faceImages = new List<Image<Gray, byte>>();
            var faceLabels = new List<int>();
            var userMap = new Dictionary<int, string>();
            int labelCounter = 0;

            
            foreach (string userFolder in Directory.GetDirectories(_dataFolder))
            {
                string userName = Path.GetFileName(userFolder);
                var imageFiles = Directory.GetFiles(userFolder, "*.jpg");

                foreach (string imageFile in imageFiles)
                {
                    var faceImage = new Image<Gray, byte>(imageFile);
                    faceImages.Add(faceImage);
                    faceLabels.Add(labelCounter);
                }

                userMap[labelCounter] = userName;
                labelCounter++;
            }

            if (faceImages.Count > 0)
            {
                
                var imagesArray = faceImages.ToArray();
                var labelsArray = faceLabels.Select(l => l).ToArray();

                
                Program._faceRecognizer = new LBPHFaceRecognizer();
                Program._faceRecognizer.Train(imagesArray, labelsArray);
                
                
                Program._faceRecognizer.Write("faceRecognizer.yml");
                
                
                File.WriteAllLines("userMapping.txt", 
                    userMap.Select(kvp => $"{kvp.Key},{kvp.Value}"));
                
                
                Program._registeredUsers = userMap.Values.ToList();
                Program.SaveRegisteredUsers();

                Console.WriteLine($"Training complete! Registered users: {userMap.Count}");
            }
            else
            {
                Console.WriteLine("No face data available for training!");
            }
        }
    }
}