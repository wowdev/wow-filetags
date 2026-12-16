using CsvHelper;

namespace WoWTagLib.Types
{
    [CsvRecord]
    [CsvOptions(Separator = ',', HasHeader = true)]
    public partial record TagPreset
    {
        public required string Option { get; init; }
        public required string Description { get; init; }
        public required string Aliases { get; init; }
    }
}
