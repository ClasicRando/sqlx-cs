using CsvHelper;
using Sqlx.Postgres.Generator;
using Sqlx.Postgres.Generator.Copy;
using Sqlx.Postgres.Generator.Result;

namespace benchmarks;

[FromRow(RenameAll = Rename.SnakeCase), ToPgBinaryCopyRow, CsvRecord]
public readonly partial struct RowData
{
    [CsvColumn("id")]
    public required int Id { get; init; }

    [CsvColumn("text_field")]
    [PgName("text_field")]
    public required string Text { get; init; }

    [CsvColumn("creation_date")]
    public required DateTime CreationDate { get; init; }

    [CsvColumn("last_change_date")]
    public required DateTime LastChangeDate { get; init; }

    [CsvColumn("counter")]
    public required int? Counter { get; init; }

    public override string ToString()
    {
        return
            $"{nameof(Id)}: {Id}, {nameof(Text)}: {Text}, {nameof(CreationDate)}: {CreationDate}, {nameof(LastChangeDate)}: {LastChangeDate}, {nameof(Counter)}: {Counter}";
    }
}