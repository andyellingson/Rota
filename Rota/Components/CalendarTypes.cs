using System.Globalization;
using Rota.Models;

namespace Rota.Components
{
    /// <summary>
    /// View modes supported by the calendar.
    /// </summary>
    public enum ViewMode { Day, WorkWeek, Week, Month }

    /// <summary>
    /// Day-selection modes supported by the calendar.
    /// </summary>
    public enum SelectionMode { Off, Day, Week }

    /// <summary>
    /// Item types that can be removed through the bulk-delete confirmation modal.
    /// </summary>
    public enum BulkDeleteType { WorkItems, Absences, Reminders }

    /// <summary>
    /// A single entry (work item, absence or reminder) displayed in a calendar day cell.
    /// Exactly one of <see cref="WorkItem"/>, <see cref="Absence"/> or <see cref="Reminder"/> is set.
    /// </summary>
    public sealed record CalendarDayItem(DateTime SortKey, WorkItem? WorkItem = null, Absence? Absence = null, Reminder? Reminder = null);

    /// <summary>
    /// Culture-aware date helpers shared by the calendar components.
    /// </summary>
    public static class CalendarDates
    {
        /// <summary>
        /// Returns the first day of the week (per the current culture) containing the given date.
        /// </summary>
        public static DateOnly StartOfWeek(DateOnly date)
        {
            var fdow = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
            var diff = ((int)date.DayOfWeek - (int)fdow + 7) % 7;
            return date.AddDays(-diff);
        }

        /// <summary>
        /// Returns the days displayed by the day-card layout for the given view mode:
        /// a single day, the weekdays (Mon-Fri) of the week, or the full week.
        /// </summary>
        public static IEnumerable<DateOnly> GetVisibleDays(ViewMode view, DateOnly current)
        {
            if (view == ViewMode.Day)
            {
                return new[] { current };
            }

            var week = Enumerable.Range(0, 7).Select(i => StartOfWeek(current).AddDays(i));
            if (view == ViewMode.WorkWeek)
            {
                return week.Where(d => d.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday);
            }

            return week;
        }
    }
}
