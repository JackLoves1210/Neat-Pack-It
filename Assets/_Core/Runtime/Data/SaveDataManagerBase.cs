using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Lưu/đọc một object dữ liệu người chơi (JSON) và tự lưu khi app pause/quit.
/// Game kế thừa:
/// <code>public class DataManager : SaveDataManagerBase&lt;DataManager, PlayerData&gt; { ... }</code>
/// Thứ tự khi load:
///   đọc JSON -> (null hoặc IsFreshData) ? CreateNewData() : giữ dữ liệu cũ
///   -> OnDataLoading(json)   : migrate dữ liệu cũ, isLoaded vẫn = false
///   -> isLoaded = true
///   -> OnDataLoaded(json)    : việc cần dữ liệu đã sẵn sàng (tracking, session...)
/// </summary>
public abstract class SaveDataManagerBase<TSelf, TData> : Singleton<TSelf>
    where TSelf : MonoBehaviour
    where TData : class
{
    public bool isLoaded;
    public TData playerData;
    private TData dataBackup;

    /// <summary>Key lưu trong storage.</summary>
    protected virtual string SaveKey => "PLAYER_DATA";

    /// <summary>Số frame chờ trước khi load (cho các singleton khác kịp Awake/Start).</summary>
    protected virtual int FramesBeforeLoad => 3;

    /// <summary>Tạo dữ liệu mặc định cho người chơi mới.</summary>
    protected abstract TData CreateNewData();

    /// <summary>true nếu dữ liệu đọc được vẫn coi như mới (ví dụ cờ isNew).</summary>
    protected virtual bool IsFreshData(TData data) => false;

    /// <summary>Đánh dấu dữ liệu vừa tạo không còn là mới.</summary>
    protected virtual void MarkDataInitialized(TData data) { }

    /// <summary>Gọi trước khi isLoaded = true. savedJson = null nếu là người chơi mới.</summary>
    protected virtual void OnDataLoading(string savedJson, bool isFreshData) { }

    /// <summary>Gọi ngay sau khi isLoaded = true.</summary>
    protected virtual void OnDataLoaded(string savedJson, bool isFreshData) { }

    #region Storage (mặc định PlayerPrefs, override để đổi sang file/cloud)

    protected virtual bool HasSaved() => PlayerPrefs.HasKey(SaveKey);
    protected virtual string ReadSaved() => PlayerPrefs.GetString(SaveKey);

    protected virtual void WriteSaved(string json)
    {
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    protected virtual TData Deserialize(string json) => JsonUtility.FromJson<TData>(json);
    protected virtual string Serialize(TData data) => JsonUtility.ToJson(data);

    #endregion

    protected virtual void OnApplicationPause(bool pause)
    {
        if (pause) SaveData();
    }

    protected virtual void OnApplicationQuit()
    {
        SaveData();
    }

    protected virtual void Start()
    {
        LoadData();
    }

    public void LoadData()
    {
        StartCoroutine(IELoadData());
    }

    IEnumerator IELoadData()
    {
        for (int i = 0; i < FramesBeforeLoad; i++)
        {
            yield return new WaitForEndOfFrame();
        }

        string savedJson = null;
        if (HasSaved())
        {
            savedJson = ReadSaved();
            playerData = Deserialize(savedJson);
        }
        else
        {
            playerData = null;
        }

        bool isFreshData = playerData == null || IsFreshData(playerData);
        if (isFreshData)
        {
            playerData = CreateNewData();
            MarkDataInitialized(playerData);
        }

        OnDataLoading(savedJson, isFreshData);
        isLoaded = true;
        OnDataLoaded(savedJson, isFreshData);
    }

    public void SaveData()
    {
        try
        {
            if (!isLoaded) return;
            if (playerData == null)
            {
                if (dataBackup != null)
                {
                    playerData = dataBackup;
                }
                else
                {
                    playerData = CreateNewData();
                    Debug.LogError("dataSaved null, backup fail. Reset data");
                }
            }
            dataBackup = playerData;
            WriteSaved(Serialize(playerData));
        }
        catch (Exception e)
        {
            Debug.LogError("Save Data Error : " + e);
        }
    }
}
