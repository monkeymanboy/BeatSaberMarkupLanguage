using System;
using System.Collections.Generic;
using HarmonyLib;
using TMPro;

namespace BeatSaberMarkupLanguage.Harmony_Patches
{
    /// <summary>
    /// Patches <see cref="TMP_FontAssetUtilities.GetTextElementFromTextAssets"/> (only ever used when <see cref="TMP_Text.emojiFallbackSupport"/>
    /// is true to find a match in <see cref="TMP_Settings.emojiFallbackTextAssets"/>) to
    /// a) force the font style and weight to be normal/regular since the emoji fallback fonts don't have any other styles or weights, and
    /// b) exclude emojis from <see cref="BeatSaberUI.MonochromeTextFont"/>.
    /// </summary>
    [HarmonyPatch(typeof(TMP_FontAssetUtilities), nameof(TMP_FontAssetUtilities.GetTextElementFromTextAssets))]
    internal static class EmojiFallbackStylePatch
    {
        [Obsolete]
        private const string MonochromeMarker = "BSML:NoColorEmoji";

        /// <summary>
        /// Prevents a font asset from using emoji fallbacks.
        /// </summary>
        /// <param name="font">The font asset to mark.</param>
        [Obsolete]
        public static void DisableColorEmoji(TMP_FontAsset font)
        {
            // This value survives serialization so instantiated copies of the font will also be marked.
            font.m_CreationSettings.referencedTextAssetGUID = MonochromeMarker;
        }

        private static bool Prefix(TMP_FontAsset sourceFontAsset, ref List<TMP_Asset> textAssets, ref FontStyles fontStyle, ref FontWeight fontWeight)
        {
            if (TMP_Settings.emojiFallbackTextAssets != textAssets)
            {
                return true;
            }

#pragma warning disable CS0612
            if (sourceFontAsset.creationSettings.referencedTextAssetGUID == MonochromeMarker)
            {
                textAssets = BeatSaberUI.MonochromeEmojiFallbackTextAssets;
            }
#pragma warning restore CS0612

            fontStyle = FontStyles.Normal;
            fontWeight = FontWeight.Regular;

            return true;
        }
    }
}
