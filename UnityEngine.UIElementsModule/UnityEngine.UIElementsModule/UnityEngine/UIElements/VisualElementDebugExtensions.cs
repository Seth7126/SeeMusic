using System;
using System.Runtime.InteropServices;

namespace UnityEngine.UIElements
{
	// Token: 0x0200038B RID: 907
	public static class VisualElementDebugExtensions
	{
		// Token: 0x060030C9 RID: 12489 RVA: 0x000E4930 File Offset: 0x000E2B30
		public static string GetDisplayName(VisualElement ve, [Optional] bool withHashCode)
		{
			bool flag = ve == null;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				string text2 = ve.GetType().Name;
				bool flag2 = !string.IsNullOrEmpty(ve.name);
				if (flag2)
				{
					text2 = text2 + "#" + ve.name;
				}
				if (withHashCode)
				{
					text2 = text2 + " (" + ve.GetHashCode().ToString("x8") + ")";
				}
				text = text2;
			}
			return text;
		}
	}
}
