using System;
using UnityEngine;

namespace Nautilus.Utility.ThunderkitUtilities;

[AddComponentMenu("")]
[Obsolete("ThunderkitUtilities will be removed in a future Nautilus update", true)]
internal class ApplySNShaders : MonoBehaviour
{
    [Tooltip("Which GameObject to apply the shaders to (All children will also be affected)")]
    public GameObject applyTo;

    private void OnValidate()
    {
        if (applyTo == null) applyTo = gameObject;
    }

    private void Start()
    {
        MaterialUtils.ApplySNShaders(applyTo);
    }
}
