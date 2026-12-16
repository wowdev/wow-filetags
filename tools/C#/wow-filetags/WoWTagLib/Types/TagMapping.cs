using CsvHelper;

namespace WoWTagLib.Types
{
    [CsvRecord]
    [CsvOptions(Separator = ',', HasHeader = true)]
    public partial record TagMapping
    {
        public required int FDID { get; init; }
        public required string Value { get; init; }
    }

    [CsvRecord]
    [CsvOptions(Separator = ',', HasHeader = true)]
    public partial record TagMappingSplit
    {
        public required int FDID { get; init; }
    }
}
