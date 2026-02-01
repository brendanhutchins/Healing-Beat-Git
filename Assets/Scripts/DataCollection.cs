using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class DataCollection : MonoBehaviour
{
    public static string[] arenaNames = new string[] {"A1_", "A2_"};

    public static string[] hitInfo = new string[]
    {
        "Perfect_Hits", "Great_Hits", "Good_Hits", "Ok_Hits", "Bad_Hits",
        "Accuracy", "Total_Score", "Ending_Time"
    };
    
    private string _filename;
    private string _timeStamp;

    string filepath
    {
        get
        {
            return folderpath + _filename;
        }
    }

    string folderpath
    {
        get
        {
#if UNITY_EDITOR
                // Local PC save path.
                return "./";
#elif UNITY_STANDALONE
                // Local PC save path.
                return "./";
#else
            // Oculus Device save path.
            return "/sdcard/Download/Metrics/";
#endif
        }
    }

    public void CreatePlaySession()
    {
        _filename = "Healing_Beat_Metrics.csv";

        string userRow = DateTime.Now.ToString() + ",";

        for (int i = 0; i < arenaNames.Length * hitInfo.Length; i++)
        {
            userRow += "0";
            if (i < (arenaNames.Length * hitInfo.Length) - 1)
                userRow += ",";
        }
        
        // Create directory if it doesn't exist
        Directory.CreateDirectory(folderpath);

        // Create file
        if (File.Exists(filepath) == false){
            Debug.Log("File DOES NOT exist");

            // File doesn't exist. Make a new one
            StreamWriter sr = File.CreateText(filepath);

            // Set up CSV headers
            string dataCSV = "Starting Time,";

            // Hit Information
            for (int i = 0; i < arenaNames.Length; i++)
            {
                for (int j = 0; j < hitInfo.Length; j++)
                {
                    dataCSV += string.Format("{0} {1}", arenaNames[i], hitInfo[j]);
                    dataCSV += ",";
                }
            }

            dataCSV = dataCSV.Remove(dataCSV.Length - 1, 1);  // Remove last comma
            dataCSV += Environment.NewLine;

            dataCSV += userRow;
            
            // Write to file and close.
            sr.WriteLine(dataCSV);
            sr.Close();
        }
        else
        {
            Debug.Log("File exists");
            
            // File exists. Load and add new user row.
            string[] lines = File.ReadAllLines(filepath);
            
            // This is the new CSV file
            StringBuilder newLines = new StringBuilder();
            foreach (var line in lines)
            {
                newLines.AppendLine(line);
            }
            
            // Add new user row.
            newLines.AppendLine(userRow);
            
            //Write to file again
            File.WriteAllText(filepath, newLines.ToString());
        }
    }

    public void SaveResults(int arenaNum, List<int> results, float acc, int total)
    {
        // Open local csv file and rerwite ratings
        // Read all lines, but only if file exists
        string[] lines = new string[0];
        if (File.Exists(filepath))
            lines = File.ReadAllLines(filepath);
        else
            return;
        
        // This is the new CSV file
        StringBuilder newLines = new StringBuilder();
        int count = 0;
        foreach (var line in lines)
        {
            Debug.Log(line);
            
            // If last row.
            if (count == lines.Length - 1)
            {
                string[] splitValues = line.Split(',');

                // Replace index value with results
                for (int i = 0; i < results.Count; i++)
                {
                    if (arenaNum == 1)
                    {
                        splitValues[((arenaNum-1) * results.Count) + (i + 1)] = results[i].ToString();
                        Debug.Log(splitValues[((arenaNum-1) * results.Count) + (i + 1)]);
                    }
                    else
                    {
                        splitValues[((arenaNum-1) * results.Count) + (i + 4)] = results[i].ToString();
                        Debug.Log(splitValues[((arenaNum-1) * results.Count) + (i + 4)]);
                    }
                }
                // Accuracy and total score here
                if (arenaNum == 1)
                {
                    splitValues[arenaNum * results.Count + 1] = acc.ToString();
                    splitValues[arenaNum * results.Count + 2] = total.ToString();
                    splitValues[arenaNum * results.Count + 3] = DateTime.Now.ToString();
                }
                else
                {
                    splitValues[arenaNum * results.Count + 4] = acc.ToString();
                    splitValues[arenaNum * results.Count + 5] = total.ToString();
                    splitValues[arenaNum * results.Count + 6] = DateTime.Now.ToString();
                }

                
                // Join everything into a single line and append to StringBuilder
                newLines.AppendLine(string.Join(",", splitValues));
            }
            else
            {
                // No match. Just append to StringBuilder
                newLines.AppendLine(line);
            }

            count++;
        }
        
        // Write to file again
        File.WriteAllText(filepath, newLines.ToString());
    }
}
