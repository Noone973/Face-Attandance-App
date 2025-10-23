using System;
using System.Drawing;
using System.IO;
using System.Linq;
using Emgu.CV;
using Emgu.CV.Structure;

namespace FaceAttendanceApp
{
    public static class FaceRecognition
    {
        private static Dictionary<int, string> _userMap = new Dictionary<int, string>();
        private static double _confidenceThreshold = 70.0; 

        public static void StartAttendance()
        {
            LoadUserMapping();
            
            if (!File.Exists("faceRecognizer.yml"))
            {
                Console.WriteLine("No trained face recognizer found! Please register faces first.");
                return;
            }

            Console.WriteLine("\n=== Attendance Mode ===");
            Console.WriteLine("Automatically recognizing registered faces...");
            Console.WriteLine("Press 'q' to quit attendance mode.");
            Console.WriteLine("Press 'm' for manual attendance.\n");

            using (var capture = new VideoCapture(0))
            {
                CvInvoke.NamedWindow("Attendance Capture");

                while (true)
                {
                    var frame = capture.QueryFrame()?.ToImage<Bgr, byte>();
                    if (frame == null) continue;

                    var grayFrame = frame.Convert<Gray, byte>();
                    var faces = Program._faceCascade.DetectMultiScale(grayFrame, 1.1, 5, new Size(100, 100));

                    foreach (var face in faces)
                    {
                        
                        var faceROI = grayFrame.Copy(face).Resize(100, 100, Inter.Cubic);
                        Program._faceRecognizer.Predict(faceROI, out int label, out double confidence);

                        string userName = "Unknown";
                        Color boxColor = Color.Red;

                        if (confidence < _confidenceThreshold && _userMap.ContainsKey(label))
                        {
                            userName = _userMap[label];
                            boxColor = Color.Lime;
                            
                           
                            RecordAttendance(userName, confidence);
                        }

                        
                        frame.Draw(face, new Bgr(boxColor), 2);
                        CvInvoke.PutText(frame, $"{userName} ({confidence:F1})", 
                            new Point(face.X, face.Y - 10), 
                            FontFace.HersheySimplex, 0.6, new MCvScalar(boxColor.B, boxColor.G, boxColor.R), 2);
                    }

                    
                    CvInvoke.Imshow("Attendance Capture", frame);

                    int key = CvInvoke.WaitKey(1);
                    if (key == 'q') break;
                    else if (key == 'm') ManualAttendance();
                }

                CvInvoke.DestroyWindow("Attendance Capture");
            }
        }

        private static void LoadUserMapping()
        {
            _userMap.Clear();
            if (File.Exists("userMapping.txt"))
            {
                var lines = File.ReadAllLines("userMapping.txt");
                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length == 2 && int.TryParse(parts[0], out int label))
                    {
                        _userMap[label] = parts[1];
                    }
                }
            }
        }

        private static void RecordAttendance(string userIdentifier, double confidence)
        {
            
            string todayRecords = File.ReadAllText("attendance.csv");
            string userToday = $"{DateTime.Now:yyyy-MM-dd},{userIdentifier}";
            
            if (!todayRecords.Contains(userToday))
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var parts = userIdentifier.Split('_');
                string studentId = parts.Length > 0 ? parts[0] : "Unknown";
                string studentName = parts.Length > 1 ? parts[1] : "Unknown";
                
                string record = $"{timestamp},{studentId},{studentName},{confidence:F2}\n";
                File.AppendAllText("attendance.csv", record);
                
                Console.WriteLine($"Attendance recorded: {studentName} ({studentId}) - Confidence: {confidence:F2}");
            }
        }

        private static void ManualAttendance()
        {
            Console.Write("\nEnter Student ID for manual attendance: ");
            string studentId = Console.ReadLine();
            
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            File.AppendAllText("attendance.csv", $"{timestamp},{studentId},Manual Entry,100.00\n");
            
            Console.WriteLine("Manual attendance recorded!");
        }
    }
}