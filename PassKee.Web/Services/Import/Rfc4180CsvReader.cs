using System.Text;

namespace PassKee.Web.Services.Import;

public sealed record CsvRecord(int LineNumber, IReadOnlyList<string> Fields);

public static class Rfc4180CsvReader
{
    private enum ParseState
    {
        FieldStart,
        UnquotedField,
        QuotedField,
        ClosingQuote
    }

    public static IReadOnlyList<CsvRecord> Parse(TextReader reader, CancellationToken cancellationToken = default)
    {
        var records = new List<CsvRecord>();
        var fields = new List<string>();
        var field = new StringBuilder();
        var state = ParseState.FieldStart;
        var lineNumber = 1;
        var recordStartLine = 1;
        var inRecord = false;
        var skipNextLf = false;
        var inQuoteSawCr = false;
        var sawFirstChar = false;
        var charCount = 0;

        void EmitRecord()
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (records.Count == 0 && fields.Count > 0 && fields[0].StartsWith('\uFEFF'))
                fields[0] = fields[0][1..];
            records.Add(new CsvRecord(recordStartLine, fields.ToArray()));
            fields.Clear();
            field.Clear();
            state = ParseState.FieldStart;
            inRecord = false;
        }

        int raw;
        while ((raw = reader.Read()) != -1)
        {
            if ((++charCount & 0xFFF) == 0)
                cancellationToken.ThrowIfCancellationRequested();

            var ch = (char)raw;
            if (ch == '\0')
                throw new VaultImportFormatException("The file contains invalid binary data and is not a valid CSV file.");

            if (!sawFirstChar)
            {
                sawFirstChar = true;
                if (ch == '\uFEFF')
                    continue;
            }

            if (skipNextLf)
            {
                skipNextLf = false;
                if (ch == '\n')
                    continue;
            }

            switch (state)
            {
                case ParseState.FieldStart:
                    if (ch == '"')
                    {
                        inRecord = true;
                        state = ParseState.QuotedField;
                    }
                    else if (ch == ',')
                    {
                        fields.Add(string.Empty);
                        inRecord = true;
                    }
                    else if (ch is '\r' or '\n')
                    {
                        fields.Add(string.Empty);
                        EmitRecord();
                        lineNumber++;
                        recordStartLine = lineNumber;
                        skipNextLf = ch == '\r';
                    }
                    else
                    {
                        field.Append(ch);
                        inRecord = true;
                        state = ParseState.UnquotedField;
                    }
                    break;

                case ParseState.UnquotedField:
                    if (ch == '"')
                        throw new VaultImportFormatException($"Unexpected quote in unquoted field at line {lineNumber}.");
                    if (ch == ',')
                    {
                        fields.Add(field.ToString());
                        field.Clear();
                        state = ParseState.FieldStart;
                    }
                    else if (ch is '\r' or '\n')
                    {
                        fields.Add(field.ToString());
                        EmitRecord();
                        lineNumber++;
                        recordStartLine = lineNumber;
                        skipNextLf = ch == '\r';
                    }
                    else
                    {
                        field.Append(ch);
                    }
                    break;

                case ParseState.QuotedField:
                    if (ch == '"')
                    {
                        inQuoteSawCr = false;
                        state = ParseState.ClosingQuote;
                    }
                    else if (ch == '\r')
                    {
                        field.Append(ch);
                        lineNumber++;
                        inQuoteSawCr = true;
                    }
                    else if (ch == '\n')
                    {
                        field.Append(ch);
                        if (inQuoteSawCr)
                            inQuoteSawCr = false;
                        else
                            lineNumber++;
                    }
                    else
                    {
                        inQuoteSawCr = false;
                        field.Append(ch);
                    }
                    break;

                case ParseState.ClosingQuote:
                    if (ch == '"')
                    {
                        field.Append('"');
                        state = ParseState.QuotedField;
                    }
                    else if (ch == ',')
                    {
                        fields.Add(field.ToString());
                        field.Clear();
                        state = ParseState.FieldStart;
                    }
                    else if (ch is '\r' or '\n')
                    {
                        fields.Add(field.ToString());
                        EmitRecord();
                        lineNumber++;
                        recordStartLine = lineNumber;
                        skipNextLf = ch == '\r';
                    }
                    else
                    {
                        throw new VaultImportFormatException($"Unexpected character after closing quote at line {lineNumber}.");
                    }
                    break;
            }
        }

        if (state == ParseState.QuotedField)
            throw new VaultImportFormatException($"The CSV file contains an unclosed quoted field starting at line {recordStartLine}.");

        if (inRecord)
        {
            fields.Add(field.ToString());
            EmitRecord();
        }

        return records;
    }
}
