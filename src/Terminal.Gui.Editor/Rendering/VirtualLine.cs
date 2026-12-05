using Attribute = Terminal.Gui.Drawing.Attribute;

namespace Terminal.Gui.Editor.Rendering;

/// <summary>
///     A document-external visual row rendered before the specified source line.
/// </summary>
public sealed record VirtualLine
{
    /// <summary>The 1-based source line before which this row is rendered.</summary>
    public required int LineNumber { get; init; }

    /// <summary>The text displayed in the virtual row.</summary>
    public required string Text { get; init; }

    /// <summary>Optional consumer-owned data used when the row is activated.</summary>
    public object? Tag { get; init; }

    /// <summary>Optional attribute override. The editor's normal attribute is used when omitted.</summary>
    public Attribute? Attribute { get; init; }
}

/// <summary>Provides data for a virtual-line activation.</summary>
public sealed class VirtualLineActivatedEventArgs (VirtualLine line) : EventArgs
{
    /// <summary>The activated virtual line.</summary>
    public VirtualLine Line { get; } = line;
}
