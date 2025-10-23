using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using Emgu.CV.Face;

namespace FaceAttendanceApp
{
    class Program
    {
        private static VideoCapture _capture;
        private static CascadeClassifier _faceCascade;
        private static LBPHFaceRecognizer _faceRecognizer;
        private static List<string> _registeredUsers;
        private static string _dataFolder = "FaceData";
        private static string _recognizerFile = "faceRecognizer.yml";
        private static string _usersFile = "registeredUsers.txt";
        private static string _csvPath = "attendance.csv";

        static void Main(string[] args)
        {
            InitializeSystem();
            
            Console.WriteLine("=== Face Attendance System ===");
            Console.WriteLine("1. Register New Face");
            Console.WriteLine("2. Start Attendance Capture");
            Console.WriteLine("3. View Registered Users");
            Console.WriteLine("4. Exit");
            Console.Write("Select option: ");

            var option = Console.ReadLine();
            
            switch (option)
            {
                case "1":
                    FaceRegistration.RegisterFace();
                    break;
                case "2":
                    FaceRecognition.StartAttendance();
                    break;
    	 	case "3":
             	    UserManagement.ViewRegisteredUsers();
        	    break;
    		case "4":
        	    return;
    		default:
        	    Console.WriteLine("Invalid option!");
        	    break;
            }

        static void InitializeSystem()
        {
            
            if (!Directory.Exists(_dataFolder))
                Directory.CreateDirectory(_dataFolder);

           
            _faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");
            
            
            _faceRecognizer = new LBPHFaceRecognizer();
            
            
            LoadRegisteredUsers();
            
            
            if (File.Exists(_recognizerFile))
            {
                _faceRecognizer.Read(_recognizerFile);
                Console.WriteLine("Face recognizer loaded successfully!");
            }

            
            if (!File.Exists(_csvPath))
            {
                File.AppendAllText(_csvPath, "Timestamp,StudentID,Name,Confidence\n");
            }

            _capture = new VideoCapture(0);
        }

        static void LoadRegisteredUsers()
        {
            _registeredUsers = new List<string>();
            if (File.Exists(_usersFile))
            {
                _registeredUsers = File.ReadAllLines(_usersFile).ToList();
            }
        }

        static void SaveRegisteredUsers()
        {
            File.WriteAllLines(_usersFile, _registeredUsers);
        }
        
        static void Cleanup()
        {
            _capture?.Dispose();
            _faceCascade?.Dispose();
            _faceRecognizer?.Dispose();
            CvInvoke.DestroyAllWindows();
        }
    }
}