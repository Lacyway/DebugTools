using System;
using UnityEngine;

namespace DebugTools;

internal sealed class DT_Component : MonoBehaviour
{
    public DT_Component(IntPtr pointer) : base(pointer)
    {
    }

    private void Update()
    {
        DT_Plugin.Instance.Update();
    }
}
