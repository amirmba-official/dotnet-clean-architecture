using System;
using System.ComponentModel;
using System.Reflection;

namespace Origin.Application.Extensions;

public static class EnumExtension
{
    public static string GetDescription(this Enum value)
    {
        FieldInfo? field = value.GetType().GetField(value.ToString());

        if (field != null)
        {
            DescriptionAttribute? attribute = (DescriptionAttribute?)Attribute.GetCustomAttribute(field,
                typeof(DescriptionAttribute));
            return attribute?.Description ?? value.ToString();
        }

        return value.ToString();
    }
}
