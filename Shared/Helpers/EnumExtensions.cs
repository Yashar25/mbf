using System.ComponentModel;
using System.Reflection;

namespace Shared.Helpers;
public static class EnumExtensions {
    public static string GetDescription (this Enum value) {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
        FieldInfo fieldInfo = value.GetType().GetField(value.ToString());

        DescriptionAttribute[] attributes =
            (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

        return attributes.Length > 0 ? attributes[0].Description : value.ToString();
    }

    public static T Parse<T> (string value) where T : Enum {
        return (T)Enum.Parse(typeof(T), value, true);
    }
}
