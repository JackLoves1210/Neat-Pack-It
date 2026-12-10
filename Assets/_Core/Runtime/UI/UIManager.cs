using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    private Dictionary<System.Type, UICanvas> uiCanvasPrefab = new Dictionary<System.Type, UICanvas>();

    public UICanvas[] uiResources;

    private Dictionary<System.Type, UICanvas> uiCanvas = new Dictionary<System.Type, UICanvas>();

    public Transform canvasMain;
    public Canvas canvasLoading;
    public Canvas canvasBlockUI;
    public Canvas canvasFly;

    public float screenWidth;
    public float screenHeight;

    public float ratio;
    public float ratioDefault;
    public float aspect;

    private void Start()
    {
        InitWidthHeight();
        if (canvasBlockUI != null && !canvasBlockUI.gameObject.activeSelf)
        {
            canvasBlockUI.gameObject.SetActive(true);
        }

        if (canvasLoading != null  && !canvasLoading.gameObject.activeInHierarchy)
        {
            canvasLoading.gameObject.SetActive(true);
        }
    }

    public void InitWidthHeight()
    {
        RectTransform canvasRectTF = canvasMain.GetComponent<RectTransform>();
        screenWidth = canvasRectTF.sizeDelta.x ;
        screenHeight = canvasRectTF.sizeDelta.y ;
        screenWidth = Screen.width / canvasRectTF.localScale.x;
        screenHeight = Screen.height / canvasRectTF.localScale.x;
        screenWidth = canvasRectTF.rect.width;
        screenHeight = canvasRectTF.rect.height;
        ratio = screenWidth / screenHeight;
        ratioDefault = 1080 / 1920f;
        aspect = ratio / ratioDefault;
    }
    #region Canvas

    public T OpenUI<T>() where T : UICanvas
    {
        UICanvas canvas = GetUI<T>();

        canvas.Setup();
        canvas.Open();

        canvas.transform.SetAsLastSibling();
        return canvas as T;
    }

    public void CloseUI<T>() where T : UICanvas
    {
        if (IsOpened<T>())
        {
            GetUI<T>().CloseDirectly();
        }
    }

    public void CloseUI<T>(float delayTime) where T : UICanvas
    {
        if (IsOpened<T>())
        {
            GetUI<T>().Close(delayTime);
        }
    }

    public bool IsOpened<T>() where T : UICanvas
    {
        return IsLoaded<T>() && uiCanvas[typeof(T)].gameObject.activeInHierarchy;
    }

    public bool HasOpenedOverlay()
    {
        global::BlockUI blocker = GetBlocker();
        if (blocker != null && blocker.IsBlocked)
        {
            return true;
        }

        foreach (KeyValuePair<Type, UICanvas> item in uiCanvas)
        {
            UICanvas canvas = item.Value;
            if (canvas == null || !canvas.gameObject.activeInHierarchy || !canvas.CountsAsOverlay)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    public bool IsLoaded<T>() where T : UICanvas
    {
        System.Type type = typeof(T);
        return uiCanvas.ContainsKey(type) && uiCanvas[type] != null;
    }

    public T GetUI<T>() where T : UICanvas
    {
        if (!IsLoaded<T>())
        {
            UICanvas canvas = Instantiate(GetUIPrefab<T>(), canvasMain);
            uiCanvas[typeof(T)] = canvas;
        }

        return uiCanvas[typeof(T)] as T;
    }

    public void CloseAll()
    {
        foreach (var item in uiCanvas)
        {
            if (item.Value != null && item.Value.gameObject.activeInHierarchy)
            {
                item.Value.CloseDirectly();
            }
        }
    }

    // Mặc định prefab được load từ Resources/UICanvases/<TênClass>.
    // Prefab đặt tên khác thì game đăng ký qua RegisterPrefabPath<T>() lúc khởi động.
    private static readonly Dictionary<Type, string> UIPrefabPathOverrides = new Dictionary<Type, string>();

    public static void RegisterPrefabPath<T>(string resourcesPath) where T : UICanvas
    {
        UIPrefabPathOverrides[typeof(T)] = resourcesPath;
    }

    private T GetUIPrefab<T>() where T : UICanvas
    {
        Type type = typeof(T);
        if (uiCanvasPrefab.TryGetValue(type, out UICanvas cached) && cached != null)
        {
            return cached as T;
        }

        UICanvas prefab = FindInList<T>(uiResources);

        if (prefab == null)
        {
            string path = UIPrefabPathOverrides.TryGetValue(type, out string overridePath)
                ? overridePath
                : "UICanvases/" + type.Name;
            prefab = Resources.Load<T>(path);
        }

        if (prefab == null)
        {
            Debug.LogWarning($"[UIManager] Không tìm thấy prefab cho {type.Name} theo tên, phải load cả Resources/UICanvases. " +
                             $"Hãy đặt tên prefab trùng tên class hoặc thêm vào UIPrefabPathOverrides.");
            prefab = FindInList<T>(Resources.LoadAll<UICanvas>("UICanvases"));
        }

        uiCanvasPrefab[type] = prefab;
        return prefab as T;
    }

    private static UICanvas FindInList<T>(UICanvas[] list) where T : UICanvas
    {
        if (list == null)
        {
            return null;
        }

        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] is T)
            {
                return list[i];
            }
        }

        return null;
    }

    #endregion

    #region Back Button

    private Dictionary<UICanvas, UnityAction> BackActionEvents = new Dictionary<UICanvas, UnityAction>();
    private List<UICanvas> backCanvas = new List<UICanvas>();
    UICanvas BackTopUI
    {
        get
        {
            UICanvas canvas = null;
            if (backCanvas.Count > 0)
            {
                canvas = backCanvas[backCanvas.Count - 1];
            }

            return canvas;
        }
    }

    public void PushBackAction(UICanvas canvas, UnityAction action)
    {
        if (!BackActionEvents.ContainsKey(canvas))
        {
            BackActionEvents.Add(canvas, action);
        }
    }

    public void AddBackUI(UICanvas canvas)
    {
        if (!backCanvas.Contains(canvas))
        {
            backCanvas.Add(canvas);
        }
    }

    public void RemoveBackUI(UICanvas canvas)
    {
        backCanvas.Remove(canvas);
    }

    public void ClearBackKey()
    {
        backCanvas.Clear();
    }

    public void BlockUI()
    {
        global::BlockUI blocker = GetBlocker();
        if (blocker != null)
        {
            blocker.Block();
        }
    }

    public void UnBlockUI()
    {
        global::BlockUI blocker = GetBlocker();
        if (blocker != null)
        {
            blocker.UnBlock();
        }
    }

    global::BlockUI GetBlocker()
    {
        return canvasBlockUI != null ? canvasBlockUI.GetComponent<global::BlockUI>() : null;
    }

    #endregion
}
