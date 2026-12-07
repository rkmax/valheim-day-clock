using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DayClock;

/// <summary>
///     One line right above the minimap, aligned to its right edge: a sun or moon, the day and clock, and the time left until night
///     or morning. It lives in the minimap's root, so it shows and hides with the minimap.
/// </summary>
internal static class ClockWidget
{
    private const float Gap = 10f;
    private const float RefreshSeconds = 0.25f;

    // Font size relative to the minimap's biome name.
    private const float SizeRatio = 0.9f;

    private static readonly Color DayColor = new(1f, 0.84f, 0.45f);
    private static readonly Color NightColor = new(0.72f, 0.82f, 1f);
    private const string DimHex = "FFFFFFD8";

    private static RectTransform _root;
    private static Image _icon;
    private static TMP_Text _text;
    private static float _nextRefresh;

    [HarmonyPatch(typeof(Minimap), "Start")]
    private static class MinimapStart
    {
        private static void Postfix(Minimap __instance)
        {
            var source = __instance.m_biomeNameSmall;
            if (__instance.m_smallRoot == null || __instance.m_mapImageSmall == null || source == null)
            {
                Plugin.Log.LogWarning("Minimap has no small map or biome name; the clock is not shown.");
                return;
            }

            var go = new GameObject("DayClock", typeof(RectTransform));
            _root = (RectTransform)go.transform;
            _root.SetParent(__instance.m_smallRoot.transform, false);
            _root.anchorMin = _root.anchorMax = new Vector2(0.5f, 0.5f);
            _root.pivot = new Vector2(1f, 0f);

            var size = source.fontSize * SizeRatio;
            _root.sizeDelta = new Vector2(10f, size * 1.4f);

            _icon = new GameObject("Icon", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            _icon.raycastTarget = false;
            var iconRt = _icon.rectTransform;
            iconRt.SetParent(_root, false);
            iconRt.anchorMin = iconRt.anchorMax = new Vector2(1f, 0.5f);
            iconRt.pivot = new Vector2(1f, 0.5f);
            iconRt.sizeDelta = new Vector2(size * 1.25f, size * 1.25f);

            // A copy of the biome name, so it keeps the HUD's font, outline and font swaps.
            var copy = Object.Instantiate(source.gameObject, _root, false);
            copy.name = "Text";
            // The biome name pulses on biome change through its Animator; the copy stays still.
            var animator = copy.GetComponent<Animator>();
            if (animator != null) Object.DestroyImmediate(animator);
            _text = copy.GetComponent<TMP_Text>();
            _text.fontSize = size;
            _text.alpha = 1f;
            _text.richText = true;
            _text.textWrappingMode = TextWrappingModes.NoWrap;
            _text.overflowMode = TextOverflowModes.Overflow;
            _text.raycastTarget = false;
            _text.alignment = TextAlignmentOptions.MidlineRight;
            var textRt = _text.rectTransform;
            textRt.anchorMin = textRt.anchorMax = new Vector2(1f, 0.5f);
            textRt.pivot = new Vector2(1f, 0.5f);
            textRt.sizeDelta = new Vector2(600f, size * 1.4f);
            textRt.anchoredPosition = Vector2.zero;

            _nextRefresh = 0f;
        }
    }

    [HarmonyPatch(typeof(Minimap), "Update")]
    private static class MinimapUpdate
    {
        private static void Postfix(Minimap __instance)
        {
            if (_root == null) return;
            var env = EnvMan.instance;
            var visible = Plugin.Show.Value && env != null && ZNet.instance != null && Player.m_localPlayer != null;
            if (_root.gameObject.activeSelf != visible) _root.gameObject.SetActive(visible);
            if (!visible) return;

            Place(__instance);
            if (Time.unscaledTime < _nextRefresh) return;
            _nextRefresh = Time.unscaledTime + RefreshSeconds;
            Refresh(DayTime.At(ZNet.instance.GetTimeSeconds(), env.m_dayLengthSec));
        }
    }

    private static void Refresh(DayTime time)
    {
        var accent = time.IsNight ? NightColor : DayColor;
        _icon.sprite = time.IsNight ? Icons.Moon : Icons.Sun;
        _icon.color = accent;

        var line = $"{Text.T("Day", "Día")} {time.Day}  <color=#{ColorUtility.ToHtmlStringRGB(accent)}>{time.Clock}</color>";
        if (Plugin.ShowCountdown.Value)
            line += $"  <color=#{DimHex}>· {(time.IsNight ? Text.T("morning in", "amanecer en") : Text.T("night in", "noche en"))} {DayTime.Duration(time.SecondsToChange)}</color>";
        _text.text = line;

        // The icon left of the text, which ends at the map's right edge.
        _icon.rectTransform.anchoredPosition = new Vector2(-(_text.preferredWidth + Gap), 0f);
    }

    /// <summary>Bottom right of the line right above the minimap's top right corner.</summary>
    private static void Place(Minimap map)
    {
        var parent = (RectTransform)_root.parent;
        var corners = new Vector3[4];
        map.m_mapImageSmall.rectTransform.GetWorldCorners(corners);
        // corners[2] is the top right.
        var top = parent.InverseTransformPoint(corners[2]);
        // The line's anchor is the parent's centre; InverseTransformPoint is relative to its pivot.
        var pivotShift = Vector2.Scale(parent.rect.size, parent.pivot - new Vector2(0.5f, 0.5f));
        _root.anchoredPosition = (Vector2)top + pivotShift + new Vector2(Plugin.OffsetX.Value, Gap + Plugin.OffsetY.Value);
    }
}
