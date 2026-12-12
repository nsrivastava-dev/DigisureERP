using System.Collections.Concurrent;
using System.Data;
using System.Reflection;

namespace DigisureERP.ReportRenderer;

public static class DataTableConverter
{
    // Cache PropertyInfo arrays per type so reflection runs once per type, not once per row.
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _propCache = new();

    public static DataTable ToDataTable<T>(IEnumerable<T> items)
    {
        var props = _propCache.GetOrAdd(
            typeof(T),
            t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                  .Where(p => p.CanRead)
                  .ToArray());

        var table = new DataTable(typeof(T).Name);

        foreach (var prop in props)
        {
            var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            table.Columns.Add(prop.Name, type);
        }

        foreach (var item in items)
        {
            var values = new object[props.Length];
            for (int i = 0; i < props.Length; i++)
                values[i] = props[i].GetValue(item) ?? DBNull.Value;

            table.Rows.Add(values);
        }

        return table;
    }
}
