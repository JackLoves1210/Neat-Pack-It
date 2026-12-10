using System;
using System.Collections.Generic;
using System.Linq;

public static class ListExtension
{
    public static void Shuffle<T>(this IList<T> ts)
    {
        for (var i = 0; i < ts.Count - 1; ++i)
        {
            var r = UnityEngine.Random.Range(i, ts.Count);
            var tmp = ts[i];
            ts[i] = ts[r];
            ts[r] = tmp;
        }
    }

    public static List<TSource> SortByFrequency<TSource, TKey>(this List<TSource> source, Func<TSource, TKey> selector)
    {
        if (source == null) return new List<TSource>();

        return source
            .GroupBy(selector)
            .OrderBy(g => g.Count())
            .ThenBy(g => g.Key)
            .SelectMany(g => g)
            .ToList();
    }

    public static T GetRandomElement<T>(this IList<T> source)
    {
        if (source == null || source.Count == 0)
        {
            UnityEngine.Debug.LogWarning("GetRandomElement: Danh sách trống hoặc null!");
            return default;
        }

        int randomIndex = UnityEngine.Random.Range(0, source.Count);
        return source[randomIndex];
    }
}