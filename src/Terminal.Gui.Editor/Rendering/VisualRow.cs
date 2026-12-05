namespace Terminal.Gui.Editor.Rendering;

internal readonly record struct VisualRow (int LineNumber, int SegmentIndex, VirtualLine? VirtualLine)
{
    public bool IsVirtual => VirtualLine is not null;
}
