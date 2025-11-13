using UnityEngine;

public class LogUtils
{
    public static void Log(MonoBehaviour source, string message){Debug.Log($"[INFO]({source.gameObject}, {source}): {message}");}
    public static void Log(string message){Debug.Log($"[INFO]: {message}");}
    public static void LogWarning(MonoBehaviour source, string message){Debug.LogWarning($"[WARN]({source.gameObject}, {source}): {message}");}
    public static void LogWarning(string message){Debug.LogWarning($"[WARN]: {message}");}
    public static void LogError(MonoBehaviour source, string message){Debug.LogError($"[ERR]({source.gameObject}, {source}): {message}");}
    public static void LogError(string message){Debug.LogError($"[ERR]: {message}");}
}
