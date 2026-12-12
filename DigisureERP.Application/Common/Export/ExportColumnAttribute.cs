using System;

namespace DigisureERP.Application.Common.Export;

[AttributeUsage(AttributeTargets.Property)]
public sealed class ExportColumnAttribute : Attribute
{
    public int Order { get; }

    public ExportColumnAttribute(int order)
    {
        Order = order;
    }
}