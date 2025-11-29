using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;

public static class ColonyUtils
{
    /// <summary>
    /// Checks if the target position is within the given range from the origin.
    /// </summary>
    public static bool IsInRange(Vector3 origin, Vector3 target, float range)
    {
        return Vector3.Distance(origin, target) <= range;
    }

    /// <summary>
    /// Finds the closest object of type T within a given range around the origin.
    /// Returns null if none found.
    /// </summary>
    public static T FindClosestComponent<T>(Transform origin, float range) where T : MonoBehaviour
    {
        var colliders = Physics.OverlapSphere(origin.position, range);
        var components = new List<T>();

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].TryGetComponent<T>(out var component))
            {
                components.Add(component);
            }
        }

        if (components.Count == 0)
            return null;

        components.Sort((a, b) =>
        {
            float distA = (origin.position - a.transform.position).sqrMagnitude;
            float distB = (origin.position - b.transform.position).sqrMagnitude;
            return distA.CompareTo(distB);
        });

        return components[0];
    }

    /// <summary>
    /// Finds the closest transform with a given tag within range, excluding the origin itself.
    /// Returns null if none found.
    /// </summary>
    public static Transform FindClosestWithTag(Transform origin, float range, string tag)
    {
        var colliders = Physics.OverlapSphere(origin.position, range);
        var candidates = new List<Transform>();

        for (int i = 0; i < colliders.Length; i++)
        {
            var t = colliders[i].transform;

            if (t == origin)
                continue;

            if (t.CompareTag(tag))
            {
                candidates.Add(t);
            }
        }

        if (candidates.Count == 0)
            return null;

        candidates.Sort((a, b) =>
        {
            float distA = (origin.position - a.position).sqrMagnitude;
            float distB = (origin.position - b.position).sqrMagnitude;
            return distA.CompareTo(distB);
        });

        return candidates[0];
    }

    /// <summary>
    /// Shows a fading message on a UI Text element named "ErrorMessageText".
    /// Requires DOTween in the project.
    /// </summary>
    public static void ShowScreenMessage(string message)
    {
        var messageObject = GameObject.Find("ErrorMessageText");
        if (messageObject == null)
        {
            Debug.LogWarning($"ShowScreenMessage: Could not find a GameObject named 'ErrorMessageText'.");
            return;
        }

        var text = messageObject.GetComponent<Text>();
        if (text == null)
        {
            Debug.LogWarning("ShowScreenMessage: 'ErrorMessageText' has no Text component.");
            return;
        }

        DOTween.Kill("ScreenMessageTween");

        var color = text.color;
        color.a = 0f;
        text.color = color;
        text.text = message;

        var sequence = DOTween.Sequence();
        sequence.SetId("ScreenMessageTween");
        sequence.Append(text.DOFade(1f, 0.5f));
        sequence.AppendInterval(1f);
        sequence.Append(text.DOFade(0f, 0.5f));
    }
}