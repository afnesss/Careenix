using System.Text;

namespace Careenix.Jobs.Extensions;

public static class EnumExtensions
{
    public static string ToKebabCase(this Enum value)
    {
        var name = value.ToString();
        var builder = new StringBuilder();

        for (var i = 0; i < name.Length; i++)
        {
            if (i > 0 && char.IsUpper(name[i]))
            {
                builder.Append('-');
            }

            builder.Append(char.ToLowerInvariant(name[i]));
        }

        return builder.ToString();
    }
}
