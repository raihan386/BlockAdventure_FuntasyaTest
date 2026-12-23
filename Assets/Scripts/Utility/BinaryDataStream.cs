using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public static class BinaryDataStream
{
    private static string GetDirectoryPath()
    {
        return Path.Combine(Application.persistentDataPath, "saves");
    }

    private static string GetFullPath(string fileName)
    {
        return Path.Combine(GetDirectoryPath(), fileName + ".dat");
    }

    public static void Save<T>(T serializedObject, string fileName)
    {
        string directoryPath = GetDirectoryPath();
        Directory.CreateDirectory(directoryPath);

        BinaryFormatter formatter = new BinaryFormatter();

        using (FileStream fileStream = new FileStream(GetFullPath(fileName), FileMode.Create))
        {
            try
            {
                formatter.Serialize(fileStream, serializedObject);
            }
            catch (SerializationException e)
            {
                Debug.LogError("Save file error: " + e.Message);
            }
        }
    }

    public static bool Exist(string fileName)
    {
        return File.Exists(GetFullPath(fileName));
    }

    public static T Read<T>(string fileName)
    {
        T returnValue = default;
        BinaryFormatter formatter = new BinaryFormatter();

        using (FileStream fileStream = new FileStream(GetFullPath(fileName), FileMode.Open))
        {
            try
            {
                returnValue = (T)formatter.Deserialize(fileStream);
            }
            catch (SerializationException e)
            {
                Debug.LogError("Read file error: " + e.Message);
            }
        }

        return returnValue;
    }
}