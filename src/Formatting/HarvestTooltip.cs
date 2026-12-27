using System.Text;

namespace GanExtendDisplay.Formatting;

internal static class HarvestTooltip
{
    public static string BuildTaskText(BaseTaskHarvest task, string vanillaText)
    {
        var sb = new StringBuilder(vanillaText);
        sb.Append('\n');

        if (task.tool is not null)
            sb.Append(task.tool.Name).Append('.');

        sb.Append(task.IsTooHard
            ? $"Lv:{task.toolLv}<{task.reqLv}"
            : $"Lv:{task.toolLv} >= {task.reqLv}");

        if (task.pos.cell.growth is { } growth)
        {
            int now = growth.stage.idx;
            int max = growth.HarvestStage;
            var label = max > 0 && now > max ? "Withering:" : "Growth:";
            sb.Append('\n').Append(label).Append(now);
            if (max > 0)
                sb.Append('/').Append(max);
        }

        return sb.ToString();
    }
}
