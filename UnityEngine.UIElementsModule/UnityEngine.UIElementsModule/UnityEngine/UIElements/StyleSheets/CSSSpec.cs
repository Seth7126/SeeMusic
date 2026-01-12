using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x020003B8 RID: 952
	public static class CSSSpec
	{
		// Token: 0x06003185 RID: 12677 RVA: 0x000E6684 File Offset: 0x000E4884
		public static int GetSelectorSpecificity(string selector)
		{
			int num = 0;
			Il2CppReferenceArray<StyleSelectorPart> il2CppReferenceArray;
			bool flag = CSSSpec.ParseSelector(selector, out il2CppReferenceArray);
			if (flag)
			{
				num = CSSSpec.GetSelectorSpecificity(il2CppReferenceArray);
			}
			return num;
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x000E66B0 File Offset: 0x000E48B0
		public static int GetSelectorSpecificity(Il2CppReferenceArray<StyleSelectorPart> parts)
		{
			int num = 1;
			for (int i = 0; i < parts.Length; i++)
			{
				switch (parts[i].type)
				{
				case StyleSelectorType.Type:
					num++;
					break;
				case StyleSelectorType.Class:
				case StyleSelectorType.PseudoClass:
					num += 10;
					break;
				case StyleSelectorType.RecursivePseudoClass:
					throw new ArgumentException("Recursive pseudo classes are not supported");
				case StyleSelectorType.ID:
					num += 100;
					break;
				}
			}
			return num;
		}

		// Token: 0x06003187 RID: 12679 RVA: 0x00003789 File Offset: 0x00001989
		public static bool ParseSelector(string selector, out StyleSelectorPart parts)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
