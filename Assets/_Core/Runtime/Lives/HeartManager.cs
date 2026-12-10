using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>
/// Hệ thống mạng (lives): hồi 1 mạng sau mỗi newHeartMinute, mạng vô hạn theo thời gian.
/// Dữ liệu đọc/ghi qua HeartManager.Store, game gán lúc khởi động (xem GameCoreBindings).
/// </summary>
public class HeartManager : Singleton<HeartManager>
{
    /// <summary>Nơi lưu dữ liệu mạng của người chơi. Chưa gán thì HeartManager đứng yên.</summary>
    public static IHeartStore Store;

    public const int DEFAULT_MAX_HEART = 5;
    public int maxHeart;
    public int newHeartMinute = 30;
    public int refillGoldCost = 900;
    public string display;
    public bool isInited;

    IEnumerator Start()
    {
        yield return new WaitUntil(() => Store != null && Store.IsReady);
        maxHeart = Store.MaxHeart;
        isInited = true;
    }

    public void Update()
    {
        if (Store == null || !Store.IsReady) return;
        if (!isInited) return;

#if UNITY_EDITOR
        display = Store.CurrentHeart.ToString() + " " + GetHeartDisplay(); 
#endif

        if (Store.CurrentHeart > maxHeart)
        {
            Store.CurrentHeart = maxHeart;
        }
        if (Store.HeartExpires.Count + Store.CurrentHeart > maxHeart)
        {
            Store.HeartExpires.RemoveAt(Store.HeartExpires.Count - 1);
            return;
        }
        if (Store.HeartExpires.Count + Store.CurrentHeart < maxHeart)
        {
            InitNewExpire();
            return;
        }

        if (Store.HeartExpires.Count == 0) return;
        if (!DateTime.TryParse(Store.HeartExpires[0], out DateTime earliestExpire)) { 
            Store.HeartExpires.RemoveAt(0);         
            return;
        }
        if (DateTime.Now >= earliestExpire)
        {
            Store.CurrentHeart = Mathf.Min(Store.CurrentHeart + 1, maxHeart);
            Store.HeartExpires.RemoveAt(0);
            Store.Save();

            if (Store.CurrentHeart >= maxHeart)
            {
                Store.HeartExpires.Clear();
                Store.Save();
            }
        }
    }

    [Button]
    public void UseHeart()
    {
        return;
    }

    public void RestoreHeart()
    {
        Store.CurrentHeart += 1;
        if (Store.HeartExpires.Count > 0)
        {
            Store.HeartExpires.Remove(Store.HeartExpires.Last());
        }
    }

    public void InitNewExpire()
    {
        if (Store.HeartExpires.Count + Store.CurrentHeart == HeartManager.Ins.maxHeart)
            return;

        DateTime lastExpireDateTime = DateTime.Now;

        if (Store.HeartExpires.Count > 0)
        {
            DateTime.TryParse(Store.HeartExpires.Last(), out lastExpireDateTime);
        }

        DateTime newExpireDateTime = lastExpireDateTime.AddMinutes(newHeartMinute);
        Store.HeartExpires.Add(newExpireDateTime.ToString());
        Store.Save();
    }

    public string GetHeartDisplay()
    {
        if (IsUnlimitedLives())
        {
            return GetUnlimitedLivesCountDownString();
        }

        if (Store.CurrentHeart == maxHeart)
            return "Full";

        if (Store.HeartExpires.Count == 0)
            return "";

        if (!DateTime.TryParse(Store.HeartExpires[0], out DateTime earliestExpire))
        {
            return "";
        }

        if (DateTime.Now > earliestExpire)
        {
            return "";
        }

        TimeSpan timeRemaining = earliestExpire - DateTime.Now;

        if (timeRemaining.Days > 0)
        {
            return $"{timeRemaining.Days}d {timeRemaining.Hours:D2}h";
        }
        else if (timeRemaining.Hours > 0)
        {
            return $"{timeRemaining.Hours}h {timeRemaining.Minutes:D2}m";
        }
        else
        {
            return $"{timeRemaining.Minutes}:{timeRemaining.Seconds:D2}";
        }
    }

    public void RefillHeartsWithGold()
    {
        int playerGold = Store.Gold;
        if (playerGold >= refillGoldCost)
        {
            Refill();
            Store.Save();
        }
    }

    [Button]
    public void Refill()
    {
        Store.CurrentHeart = maxHeart;
        Store.HeartExpires.Clear();
    }

    public void AddHeart(int amount)
    {
        Store.CurrentHeart += amount;
        Store.Save();
    }

    public string GetTimeToNextLifeText()
    {
        if (Store.HeartExpires.Count == 0)
        {
            return "---";
        }

        if (!DateTime.TryParse(Store.HeartExpires.First(), out DateTime firstHeartExpire))
        {
            return "---";
        }

        TimeSpan timeRemaining = firstHeartExpire - DateTime.Now;

        if (timeRemaining.Days > 0)
        {
            return $"{timeRemaining.Days}d {timeRemaining.Hours:D2}h";
        }
        else if (timeRemaining.Hours > 0)
        {
            return $"{timeRemaining.Hours:D2}h {timeRemaining.Minutes:D2}m";
        }
        else
        {
            return $"{timeRemaining.Minutes:D2}:{timeRemaining.Seconds:D2}";
        }
    }

    public bool IsUnlimitedLives()
    {
        if (string.IsNullOrEmpty(Store.UnlimitedLivesExpire)) return false;

        if (DateTime.TryParse(Store.UnlimitedLivesExpire, out DateTime unlimitedLivesExpire))
        {
            TimeSpan timeRemaining = unlimitedLivesExpire - DateTime.Now;
            return timeRemaining.TotalSeconds > 0;
        }

        return false;
    }

    public void AddUnlimitedLivesTimeMinutes(int minute)
    {
        if (IsUnlimitedLives())
        {
            if (DateTime.TryParse(Store.UnlimitedLivesExpire, out DateTime unlimitedLivesExpire))
            {
                Store.UnlimitedLivesExpire = unlimitedLivesExpire.AddMinutes(minute).ToString();
            }
            else
            {
                Store.UnlimitedLivesExpire = DateTime.Now.AddMinutes(minute).ToString();
            }
        }
        else
        {
            Store.UnlimitedLivesExpire = DateTime.Now.AddMinutes(minute).ToString();
        }

        Store.Save();
    }

    public string GetUnlimitedLivesCountDownString()
    {
        if (IsUnlimitedLives())
        {
            if (!DateTime.TryParse(Store.UnlimitedLivesExpire, out DateTime unlimitedLivesExpire))
            {
                return "---";
            }

            TimeSpan timeRemaining = unlimitedLivesExpire - DateTime.Now;

            if (timeRemaining.Days > 0)
            {
                return $"{timeRemaining.Days}d {timeRemaining.Hours:D2}h";
            }
            else if (timeRemaining.Hours > 0)
            {
                return $"{timeRemaining.Hours}h {timeRemaining.Minutes:D2}m";
            }
            else
            {
                return $"{timeRemaining.Minutes}:{timeRemaining.Seconds:D2}";
            }
        }
        else
        {
            return "---";
        }
    }
}