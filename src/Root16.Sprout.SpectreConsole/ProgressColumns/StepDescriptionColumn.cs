using Root16.Sprout.Extensions;
using Spectre.Console;
using Spectre.Console.Rendering;

public class StepDescriptionColumn : ProgressColumn
{
    protected override bool NoWrap => true;

    public Justify Alignment { get; set; } = Justify.Right;

    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime)
    {
        var text = task.Description?.RemoveNewLines()?.Trim();
        var escaped = Markup.Escape(text ?? string.Empty);
        return new Markup($"[bold]{escaped}[/]").Overflow(Overflow.Ellipsis).Justify(Alignment);
    }
}