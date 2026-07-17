using Microsoft.AspNetCore.Http;

namespace Ems.Web.Models;

/// <summary>Parsed subset of the jQuery DataTables server-side request.</summary>
public class DataTablesRequest
{
    public int Draw { get; set; }
    public int Start { get; set; }
    public int Length { get; set; } = 10;
    public string Search { get; set; } = string.Empty;
    public int OrderColumn { get; set; }
    public string OrderDir { get; set; } = "asc";
    public IReadOnlyList<string> ColumnNames { get; set; } = Array.Empty<string>();

    public string? OrderColumnName =>
        OrderColumn >= 0 && OrderColumn < ColumnNames.Count ? ColumnNames[OrderColumn] : null;

    public static DataTablesRequest From(IFormCollection form)
    {
        var req = new DataTablesRequest
        {
            Draw = ParseInt(form["draw"], 1),
            Start = ParseInt(form["start"], 0),
            Length = ParseInt(form["length"], 10),
            Search = form["search[value]"].ToString(),
            OrderColumn = ParseInt(form["order[0][column]"], 0),
            OrderDir = string.IsNullOrEmpty(form["order[0][dir]"]) ? "asc" : form["order[0][dir]"].ToString()
        };

        var names = new List<string>();
        for (var i = 0; ; i++)
        {
            var key = $"columns[{i}][data]";
            if (!form.ContainsKey(key)) break;
            names.Add(form[key].ToString());
        }
        req.ColumnNames = names;
        return req;
    }

    private static int ParseInt(Microsoft.Extensions.Primitives.StringValues v, int fallback)
        => int.TryParse(v.ToString(), out var i) ? i : fallback;
}

public class DataTablesResponse<T>
{
    public int draw { get; set; }
    public int recordsTotal { get; set; }
    public int recordsFiltered { get; set; }
    public IReadOnlyList<T> data { get; set; } = Array.Empty<T>();
}
