namespace Clearance.Core
{
    public readonly struct ObjectiveEntry
    {
        public string Id { get; }
        public string Text { get; }
        public bool IsCompleted { get; }

        public ObjectiveEntry(string id, string text, bool isCompleted)
        {
            Id = id;
            Text = text;
            IsCompleted = isCompleted;
        }

        public ObjectiveEntry WithCompleted()
        {
            return new ObjectiveEntry(Id, Text, true);
        }
    }

    public static class ObjectiveIds
    {
        public const string FindClearanceForm = "prologue_find_clearance";
        public const string FindSchoolId = "prologue_find_school_id";
        public const string FillWaterBucket = "prologue_fill_water";
        public const string HeadToSchool = "prologue_head_to_school";
    }
}
