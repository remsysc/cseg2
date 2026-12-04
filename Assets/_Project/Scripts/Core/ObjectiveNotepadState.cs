using System;
using System.Collections.Generic;

namespace Clearance.Core
{
    public sealed class ObjectiveNotepadState
    {
        public const int MaxEntriesPerPage = 4;

        private readonly List<ObjectiveEntry> entries = new List<ObjectiveEntry>();

        public IReadOnlyList<ObjectiveEntry> Entries => entries;
        public int CurrentPageIndex { get; private set; }
        public int PageCount => Math.Max(1, (entries.Count + MaxEntriesPerPage - 1) / MaxEntriesPerPage);
        public bool HasObjectives => entries.Count > 0;
        public bool HasPreviousPage => CurrentPageIndex > 0;
        public bool HasNextPage => CurrentPageIndex < PageCount - 1;

        public event Action<ObjectiveEntry, int> ObjectiveAdded;
        public event Action<ObjectiveEntry, int> ObjectiveCompleted;
        public event Action<int, int> PageChanged;

        public bool TryAcknowledge(string id, string text, bool alreadyCompleted = false)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string normalizedId = id.Trim();
            if (FindIndex(normalizedId) >= 0)
            {
                return false;
            }

            var entry = new ObjectiveEntry(normalizedId, text.Trim(), alreadyCompleted);
            entries.Add(entry);
            int targetPage = (entries.Count - 1) / MaxEntriesPerPage;
            int previousPage = CurrentPageIndex;
            CurrentPageIndex = targetPage;

            if (targetPage != previousPage)
            {
                PageChanged?.Invoke(CurrentPageIndex, targetPage > previousPage ? 1 : -1);
            }

            ObjectiveAdded?.Invoke(entry, targetPage);
            return true;
        }

        public bool TryComplete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            int index = FindIndex(id.Trim());
            if (index < 0 || entries[index].IsCompleted)
            {
                return false;
            }

            ObjectiveEntry updated = entries[index].WithCompleted();
            entries[index] = updated;
            int pageIndex = index / MaxEntriesPerPage;
            ObjectiveCompleted?.Invoke(updated, pageIndex);
            return true;
        }

        public bool NextPage()
        {
            if (!HasNextPage)
            {
                return false;
            }

            CurrentPageIndex += 1;
            PageChanged?.Invoke(CurrentPageIndex, 1);
            return true;
        }

        public bool PreviousPage()
        {
            if (!HasPreviousPage)
            {
                return false;
            }

            CurrentPageIndex -= 1;
            PageChanged?.Invoke(CurrentPageIndex, -1);
            return true;
        }

        public bool GoToLastPage()
        {
            int lastPage = PageCount - 1;
            if (CurrentPageIndex == lastPage)
            {
                return false;
            }

            int direction = lastPage > CurrentPageIndex ? 1 : -1;
            CurrentPageIndex = lastPage;
            PageChanged?.Invoke(CurrentPageIndex, direction);
            return true;
        }

        public bool GoToPage(int pageIndex)
        {
            int clamped = Math.Clamp(pageIndex, 0, PageCount - 1);
            if (clamped == CurrentPageIndex)
            {
                return false;
            }

            int direction = clamped > CurrentPageIndex ? 1 : -1;
            CurrentPageIndex = clamped;
            PageChanged?.Invoke(CurrentPageIndex, direction);
            return true;
        }

        public bool Contains(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && FindIndex(id.Trim()) >= 0;
        }

        public bool IsCompleted(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            int index = FindIndex(id.Trim());
            return index >= 0 && entries[index].IsCompleted;
        }

        public void GetPageEntries(int pageIndex, List<ObjectiveEntry> destination)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            destination.Clear();
            if (entries.Count == 0)
            {
                return;
            }

            int clampedPage = Math.Clamp(pageIndex, 0, PageCount - 1);
            int start = clampedPage * MaxEntriesPerPage;
            int end = Math.Min(entries.Count, start + MaxEntriesPerPage);
            for (int i = start; i < end; i++)
            {
                destination.Add(entries[i]);
            }
        }

        public void CopyFrom(IEnumerable<ObjectiveEntry> source)
        {
            entries.Clear();
            if (source != null)
            {
                foreach (ObjectiveEntry entry in source)
                {
                    if (!string.IsNullOrWhiteSpace(entry.Id) && !string.IsNullOrWhiteSpace(entry.Text))
                    {
                        entries.Add(entry);
                    }
                }
            }

            CurrentPageIndex = Math.Clamp(CurrentPageIndex, 0, PageCount - 1);
        }

        private int FindIndex(string id)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (string.Equals(entries[i].Id, id, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
