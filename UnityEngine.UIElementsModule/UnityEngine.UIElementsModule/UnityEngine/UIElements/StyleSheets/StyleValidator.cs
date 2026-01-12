using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x020003BC RID: 956
	public class StyleValidator
	{
		// Token: 0x0600319C RID: 12700 RVA: 0x000E672C File Offset: 0x000E492C
		public bool IsUnitMissing(string propertySyntax, string propertyValue, out string unitHint)
		{
			unitHint = null;
			float num;
			bool flag = !float.TryParse(propertyValue, ref num);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = propertySyntax.Contains("<length>") || propertySyntax.Contains("<length-percentage>");
				if (flag3)
				{
					unitHint = "px or %";
				}
				else
				{
					bool flag4 = propertySyntax.Contains("<time>");
					if (flag4)
					{
						unitHint = "s or ms";
					}
				}
				flag2 = !string.IsNullOrEmpty(unitHint);
			}
			return flag2;
		}

		// Token: 0x0600319D RID: 12701 RVA: 0x000E67A0 File Offset: 0x000E49A0
		public bool IsUnsupportedColor(string propertySyntax)
		{
			return propertySyntax.StartsWith("<color>");
		}
	}
}
