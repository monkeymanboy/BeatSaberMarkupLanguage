using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TMPro;

namespace BeatSaberMarkupLanguage.Harmony_Patches
{
    /// <summary>
    /// Fixes the ellipsis inserted by <see cref="TextOverflowModes.Ellipsis"/> being laid out using the face info of the font asset
    /// of the character it replaces rather than its own. When the replaced character comes from a fallback font asset whose point size
    /// differs from the ellipsis's font asset, the ellipsis ends up scaled incorrectly, which also inflates the text's cap height
    /// and pushes the text down when using <see cref="VerticalAlignmentOptions.Capline"/>. This sets <see cref="TMP_Text.m_currentFontAsset"/>
    /// to the ellipsis's font asset as soon as the ellipsis is substituted in, before the face info is read.
    /// </summary>
    [HarmonyPatch]
    internal static class TMP_EllipsisFontAssetFix
    {
        private static readonly FieldInfo EllipsisField = AccessTools.Field(typeof(TMP_Text), nameof(TMP_Text.m_Ellipsis));
        private static readonly FieldInfo SpecialCharacterFontAssetField = AccessTools.Field(typeof(TMP_Text.SpecialCharacter), nameof(TMP_Text.SpecialCharacter.fontAsset));
        private static readonly FieldInfo CharacterInfoFontAssetField = AccessTools.Field(typeof(TMP_CharacterInfo), nameof(TMP_CharacterInfo.fontAsset));
        private static readonly FieldInfo CurrentFontAssetField = AccessTools.Field(typeof(TMP_Text), nameof(TMP_Text.m_currentFontAsset));

        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(TextMeshProUGUI), "GenerateTextMesh");
            yield return AccessTools.Method(typeof(TextMeshPro), "GenerateTextMesh");
            yield return AccessTools.Method(typeof(TMP_Text), "CalculatePreferredValues");
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            // m_textInfo.characterInfo[m_characterCount].fontAsset = m_Ellipsis.fontAsset;
            // + m_currentFontAsset = m_Ellipsis.fontAsset;
            return new CodeMatcher(instructions)
                .MatchEndForward(
                    new CodeMatch(OpCodes.Ldarg_0),
                    new CodeMatch(OpCodes.Ldflda, EllipsisField),
                    new CodeMatch(OpCodes.Ldfld, SpecialCharacterFontAssetField),
                    new CodeMatch(OpCodes.Stfld, CharacterInfoFontAssetField))
                .ThrowIfInvalid("Could not find ellipsis font asset assignment")
                .Advance(1)
                .Insert(
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldflda, EllipsisField),
                    new CodeInstruction(OpCodes.Ldfld, SpecialCharacterFontAssetField),
                    new CodeInstruction(OpCodes.Stfld, CurrentFontAssetField))
                .InstructionEnumeration();
        }
    }
}
