using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HULLibrary
{
    public static Vector3 ToVector3(this Vector2 vector2, float y = 0.0f)
    {
        return new Vector3(vector2.x, y, vector2.y);
    }
    
    public static Vector2 ToVector2(this Vector3 vector3)
    {
        return new Vector2(vector3.x, vector3.z);
    }
    
    public static Vector2 RotateVector(this Vector2 v, float degrees)
    {
        float radians = degrees * Mathf.Deg2Rad;
        float sin = Mathf.Sin(radians);
        float cos = Mathf.Cos(radians);
        return new Vector2(
            v.x * cos - v.y * sin,
            v.x * sin + v.y * cos
        );
    }

    public static T GetRandomElement<T>(this IEnumerable<T> collection)
    {
        var list = collection as IList<T> ?? collection.ToList();
        
        Debug.Assert(list.Count > 0, "List is empty");
        int randomIndex = Random.Range(0, list.Count);
        return list[randomIndex];
    }
    
    public static IList<T> ShuffleList<T>(this IList<T> list)
    {
        Debug.Assert(list.Count > 0, "List is empty");
        
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        return list;
    }
}