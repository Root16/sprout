using Spectre.Console;
using Spectre.Console.Rendering;

namespace Root16.Sprout.SpectreConsole.ProgressColumns;

public sealed class RecordCountColumn : ProgressColumn
{
    protected override bool NoWrap => true;

    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime)
    {
        if (task.Description == "Running Step(s)..." || task.Description == "Finished Step(s)")
        {
            return Text.Empty;
        }
        var processed = (long)task.Value;
        var total = (long)task.MaxValue;

        if (!task.IsIndeterminate && total > 0)
        {
            return new Markup($"[grey]{processed:N0} / {total:N0}[/]").RightJustified();
        }

        if (processed > 0)
        {
            return new Markup($"[grey]{processed:N0}[/]").RightJustified();
        }

        return Text.Empty;
    }
}