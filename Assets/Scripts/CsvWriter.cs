using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Static helper to append one row of ExperimentSession data into a CSV file.
/// </summary>
public static class CsvWriter
{
    /// <summary>
    /// Upload the CSV file to Microsoft Teams via OneDrive (Graph API).
    /// Requires an access token. For setup, see comments.
    /// </summary>
    public static void UploadToTeams(string fileName = "experiment_data.csv", string accessToken = "YOUR_ACCESS_TOKEN", string driveId = "YOUR_DRIVE_ID", string itemId = "YOUR_FOLDER_ITEM_ID")
    {
        string path = GetCsvFilePath(fileName);
        if (!File.Exists(path))
        {
            Debug.LogError("CSV file does not exist to upload.");
            return;
        }

        byte[] fileData = File.ReadAllBytes(path);
        string uploadUrl = $"https://graph.microsoft.com/v1.0/drives/{driveId}/items/{itemId}:/{fileName}:/content";

        UnityWebRequest www = UnityWebRequest.Put(uploadUrl, fileData);
        www.SetRequestHeader("Authorization", $"Bearer {accessToken}");
        www.SetRequestHeader("Content-Type", "text/csv");

        www.SendWebRequest().completed += (op) =>
        {
            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("CSV uploaded to Teams/OneDrive successfully.");
            }
            else
            {
                Debug.LogError($"Upload failed: {www.error} - {www.downloadHandler.text}");
            }
        };
    }

    /// <summary>
    /// Get the full path to the CSV file for the given fileName.
    /// </summary>
    public static string GetCsvFilePath(string fileName = "experiment_data.csv")
    {
        return Path.Combine(Application.persistentDataPath, fileName);
    }
    /// <summary>
    /// Append a new row for the given ExperimentSession to a CSV file.
    /// fileName is only the file name, not a full path.
    /// The file is created under Application.persistentDataPath.
    /// </summary>
    public static void AppendSessionRow(ExperimentSession s, string fileName = "experiment_data.csv")
    {
        if (s == null)
        {
            Debug.LogError("CsvWriter.AppendSessionRow called with null ExperimentSession.");
            return;
        }

        string path = Path.Combine(Application.persistentDataPath, fileName);

        bool fileExists = File.Exists(path);
        var sb = new StringBuilder();

        // Write header if file does not exist
        if (!fileExists)
        {
            sb.AppendLine("participant_id,condition,order_choice,q1,q2,q3,q4,q5,timestamp");
        }

        string timestamp = System.DateTime.UtcNow.ToString("o");

        string pid = Escape(s.participantId);
        string cond = Escape(s.condition);
        string order = Escape(s.orderChoice);

        sb.AppendLine(
            $"{pid},{cond},{order}," +
            $"{Escape(s.q1Choice)}," +
            $"{Escape(s.q2Choice)}," +
            $"{Escape(s.q3Choice)}," +
            $"{Escape(s.q4Choice)}," +
            $"{Escape(s.q5Choice)}," +
            $"{timestamp}"
        );

        File.AppendAllText(path, sb.ToString());
        Debug.Log($"CSV appended: {path}");
    }

    private static string Escape(string v)
    {
        if (string.IsNullOrEmpty(v)) return "";
        if (v.Contains(",") || v.Contains("\""))
        {
            v = v.Replace("\"", "\"\"");
            return $"\"{v}\"";
        }
        return v;
    }
}
