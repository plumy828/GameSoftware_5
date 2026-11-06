using System;
using System.IO;
using UnityEngine;

public static class LocalSaveSystem
{
    private const string FileName = "circus_save.json";
    // 저장 파일 위치
    public static string SavePath =>
        Path.Combine(Application.persistentDataPath, FileName);
    // 저장 파일 존재 여부
    public static bool HasSaveFile =>
        File.Exists(SavePath);

    // 데이터 저장
    public static bool Save(SaveData data, out string error)
    {
        error = null;
        
        if (data == null)
        {
            error = "저장할 데이터가 없습니다.";
            return false;
        }
        
        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            data.UpdateSavedTime();
            
            string json = JsonUtility.ToJson(data, true);
            string tempPath = SavePath + ".tmp";

            File.WriteAllText(tempPath, json);
            
            if (File.Exists(SavePath))
            {
                File.Copy(tempPath, SavePath, true);
                File.Delete(tempPath);
            }
            else
            {
                File.Move(tempPath, SavePath);
            }
            Debug.Log("저장 완료: " + SavePath);
            return true;
        }
        catch (Exception e)
        {
            error = e.Message;
            Debug.LogError("저장 실패: " + e.Message);
            return false;
        }
    }
    // 데이터 불러오기
    public static bool TryLoad(
        out SaveData data,
        out string error)
    {
        data = null;
        error = null;
        try
        {
            if (!File.Exists(SavePath))
            {
                error = "저장 파일이 존재하지 않습니다.";
                return false;
            }
            string json = File.ReadAllText(SavePath);
            
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "저장 파일이 비어 있습니다.";
                return false;
            }
            SaveData loadedData =
                JsonUtility.FromJson<SaveData>(json);
            
            if (loadedData == null ||
                string.IsNullOrWhiteSpace(loadedData.LocalProfileId))
            {
                error = "저장 데이터가 올바르지 않습니다.";
                return false;
            }
            data = loadedData;
            Debug.Log("불러오기 성공");
            return true;
        }
        catch (Exception e)
        {
            error = e.Message;
            Debug.LogError("불러오기 실패: " + e.Message);
            return false;
        }
    }
}