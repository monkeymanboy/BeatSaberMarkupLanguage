using System.Linq;
using HMUI;

namespace BeatSaberMarkupLanguage.Util
{
    internal static class SegmentedControlExtensions
    {
        public static void SelectCellAt(this SegmentedControl segmentedControl, int index)
        {
            SegmentedControlCell cell = segmentedControl.cells.ElementAtOrDefault(index);

            if (cell != null)
            {
                cell.SetSelected(true, SelectableCell.TransitionType.Instant, cell, false);
            }
        }
    }
}
