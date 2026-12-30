using System;
using DebugTools.UI;
using TMPro;
using UnityEngine;

public class FreecamUI : MonoBehaviour
{
    [PrefabPath("Canvas/OverlayGroup")] public GameObject OverlayGroup;
    [PrefabPath("Canvas/OverlayGroup/Jump")] public TextMeshProUGUI JumpText;
    [PrefabPath("Canvas/OverlayGroup/SwapMode")] public TextMeshProUGUI SwapMode;
    [PrefabPath("Canvas/OverlayGroup/Detach")] public TextMeshProUGUI DetachText;
    [PrefabPath("Canvas/OverlayGroup/Teleport")] public TextMeshProUGUI TeleportText;
    [PrefabPath("Canvas/OverlayGroup/Vision")] public TextMeshProUGUI VisionText;
    [PrefabPath("Canvas/OverlayGroup/Culling")] public TextMeshProUGUI CullingText;
    [PrefabPath("Canvas/OverlayGroup/Input")] public TextMeshProUGUI InputText;
    [PrefabPath("Canvas/OverlayGroup/Turbo")] public TextMeshProUGUI TurboText;
    [PrefabPath("Canvas/OverlayGroup/PlayerList")] public TextMeshProUGUI PlayerList;
    [PrefabPath("Canvas/ListOfPlayers")] public Transform ListOfPlayers;

    public FreecamUI(IntPtr pointer) : base(pointer)
    {
    }

    private void Awake()
    {
        PrefabWiring.Wire(this);
    }
}
