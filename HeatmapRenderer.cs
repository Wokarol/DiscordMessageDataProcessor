using System.Text;
using Wacton.Unicolour;

namespace DiscordMessageDataProcessor;
public static class HeatmapRenderer
{
    public static void RenderHeatmap(string name, DateTime startDate, DateTime endDate, Func<DateTime, double> convertDateToValue, MonthRenderMode monthRenderMode = MonthRenderMode.None, string? hexColor = null, bool renderCalendar = true)
    {
        var baseColor = new Unicolour(renderCalendar ? "#151B23" : "#000000");
        var activeColor = new Unicolour(hexColor ?? "#5865F2");

        var normalizedStartDate = new DateTime(startDate.Year, startDate.Month, startDate.Day, 0, 0, 0, 0);
        var normalizedEndDate = new DateTime(endDate.Year, endDate.Month, endDate.Day, 0, 0, 0, 0);

        var startYear = startDate.Year;
        var endYear = endDate.Year;

        if (endYear - startYear is < 0 or > 99)
        {
            throw new Exception($"Tried to render years from {startYear} to {endYear}. Are you sure it's correct?");
        }


        StringBuilder heatmapContent = new StringBuilder();

        for (int year = startYear; year <= endYear; year++)
        {
            for (int row = 0; row < 7; row++)
            {
                if (row == 0 && renderCalendar)
                {
                    heatmapContent.Append($"{year,-5}");
                }
                else
                {
                    heatmapContent.Append($"{"",-5}");
                }

                for (int week = 0; week < 53; week++)
                {
                    var cellDate = DateFromCell(year, week, row);
                    var leftCellDate = DateFromCell(year, week - 1, row);

                    if (cellDate == null)
                    {
                        heatmapContent.Append("  ");
                        continue;
                    }


                    double alpha = convertDateToValue(cellDate.Value);
                    alpha = Math.Clamp(alpha, 0, 1);

                    var c = baseColor.Mix(activeColor, ColourSpace.Oklab, alpha);

                    var renderChar = cellDate.Value > DateTime.UtcNow ? '\u25A1' : '■';
                    var fillString = " ";
                    var background = "#000000";

                    var bordersDifferentMonthOnLeft = leftCellDate.HasValue && cellDate.HasValue && cellDate.Value.Month != leftCellDate.Value.Month;

                    if (monthRenderMode == MonthRenderMode.Separation && bordersDifferentMonthOnLeft)
                    {
                        fillString = $"[white on {background}]    [/]";
                    }

                    if (monthRenderMode == MonthRenderMode.Lines && bordersDifferentMonthOnLeft)
                    {
                        fillString = $"[grey27 on {background}]│[/]";
                    }

                    if (monthRenderMode == MonthRenderMode.Background && cellDate.Value.Day == 1)
                    {
                        background = "#21262E";
                    }

                    heatmapContent.Append($"[white on {background}]{fillString}[/][{c.Hex} on {background}]{renderChar}[/]");
                }

                heatmapContent.AppendLine();
            }

            heatmapContent.AppendLine();
        }

        var panel = new Panel(new Markup(heatmapContent.ToString()))
            .Header(name)
            .Padding(1, 1)
            ;


        AnsiConsole.Write(panel);
    }

    private static DateTime? DateFromCell(int year, int week, int row)
    {
        if (week < 0)
            return null;

        var firstDayOfTheYear = new DateTime(year, 1, 1, 0, 0, 0, 0, 0);
        var weekYearOffset = -((((int)firstDayOfTheYear.DayOfWeek - 1) + 7) % 7);
        if (weekYearOffset == -7) weekYearOffset = 0;

        var date = firstDayOfTheYear.AddDays(week * 7 + row + weekYearOffset);

        if (date.Year != year)
            return null;

        return date;
    }

    public enum MonthRenderMode
    {
        None,
        Separation,
        Background,
        Lines,
    }
}
