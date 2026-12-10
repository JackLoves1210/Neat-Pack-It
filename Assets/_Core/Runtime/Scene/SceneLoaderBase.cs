using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Chuyển scene có fade (SceneTransition2). Game kế thừa với enum scene của mình:
/// <code>public class SceneManagerrr : SceneLoaderBase&lt;SceneManagerrr, SceneType&gt; { ... }</code>
/// Override GetSceneName để map enum -> tên scene, BeforeLoadNewScene để dọn dẹp trước khi load.
/// </summary>
public abstract class SceneLoaderBase<TSelf, TScene> : Singleton<TSelf>
    where TSelf : MonoBehaviour
{
    public bool isLoadingNewScene;
    public TScene currentSceneType;
    public SceneTransition2 sceneTransition;
    public float delayBetween;

    /// <summary>Gọi sau khi fade out xong, ngay trước khi load scene mới (sau BeforeLoadNewScene).</summary>
    public Action OnBeforeLoadNewScene;
    /// <summary>Gọi sau khi scene mới load xong và hết delay, trước khi fade in.</summary>
    public Action OnDoneDelay;

    protected abstract string GetSceneName(TScene scene);

    /// <summary>Gọi ngay khi bắt đầu ChangeScene (ví dụ tắt nhạc nền).</summary>
    protected virtual void OnChangeSceneStarted() { }

    /// <summary>Dọn dẹp trước khi load scene mới (despawn pool, kill tween...).</summary>
    protected virtual void BeforeLoadNewScene() { }

    public void ChangeScene(TScene sceneType, Action OnComplete, Action OnComplete2 = null, bool isFadeOut = true, bool isFadeIn = true)
    {
        OnChangeSceneStarted();
        StartCoroutine(IEChangeScene(sceneType, OnComplete, OnComplete2, isFadeOut, isFadeIn));
    }

    IEnumerator IEChangeScene(TScene sceneType, Action OnComplete, Action OnComplete2, bool isFadeOut, bool isFadeIn)
    {
        isLoadingNewScene = true;
        if (isFadeOut)
        {
            bool isDoneFadeOut = false;
            sceneTransition.gameObject.SetActive(true);
            sceneTransition.FadeOut(() =>
            {
                isDoneFadeOut = true;
            });
            yield return new WaitUntil(() => isDoneFadeOut);
        }
        else
        {
            sceneTransition.gameObject.SetActive(false);
        }

        yield return new WaitForSeconds(delayBetween);
        BeforeLoadNewScene();
        OnBeforeLoadNewScene?.Invoke();

        string sceneName = GetSceneName(sceneType);
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        Scene scene = SceneManager.GetSceneByName(sceneName);
        yield return new WaitUntil(() => scene.IsValid() && scene.isLoaded);
        currentSceneType = sceneType;

        OnComplete?.Invoke();

        if (isFadeOut)
        {
            yield return new WaitForSeconds(delayBetween);
        }

        OnDoneDelay?.Invoke();

        if (isFadeIn)
        {
            bool isDoneFadeIn = false;
            sceneTransition.gameObject.SetActive(true);
            sceneTransition.FadeIn(() =>
            {
                isDoneFadeIn = true;
            });
            yield return new WaitUntil(() => isDoneFadeIn);
        }
        else
        {
            sceneTransition.gameObject.SetActive(false);
        }

        sceneTransition.gameObject.SetActive(false);
        isLoadingNewScene = false;
        OnComplete2?.Invoke();
        yield return null;
    }

    public void UnloadScene(TScene sceneType)
    {
        SceneManager.UnloadSceneAsync(GetSceneName(sceneType));
    }
}
