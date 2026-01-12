using System;
using Il2CppSystem.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x02000387 RID: 903
	public static class StringUtilsExtensions
	{
		// Token: 0x060030BA RID: 12474 RVA: 0x00003789 File Offset: 0x00001989
		public static string ToPascalCase(string text)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x00003789 File Offset: 0x00001989
		public static string ToCamelCase(string text)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x00003789 File Offset: 0x00001989
		public static string ToKebabCase(string text)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x00003789 File Offset: 0x00001989
		public static string ToTrainCase(string text)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x00003789 File Offset: 0x00001989
		public static string ToSnakeCase(string text)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x000E46D8 File Offset: 0x000E28D8
		public static bool EndsWithIgnoreCaseFast(string a, string b)
		{
			int num = a.Length - 1;
			int num2 = b.Length - 1;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			while (num >= 0 && num2 >= 0 && (a.get_Chars(num) == b.get_Chars(num2) || char.ToLower(a.get_Chars(num), invariantCulture) == char.ToLower(b.get_Chars(num2), invariantCulture)))
			{
				num--;
				num2--;
			}
			return num2 < 0;
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x000E4754 File Offset: 0x000E2954
		public static bool StartsWithIgnoreCaseFast(string a, string b)
		{
			int length = a.Length;
			int length2 = b.Length;
			int num = 0;
			int num2 = 0;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			while (num < length && num2 < length2 && (a.get_Chars(num) == b.get_Chars(num2) || char.ToLower(a.get_Chars(num), invariantCulture) == char.ToLower(b.get_Chars(num2), invariantCulture)))
			{
				num++;
				num2++;
			}
			return num2 == length2;
		}
	}
}
