using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000397 RID: 919
	public class UxmlColorAttributeDescription : TypedUxmlAttributeDescription<Color>
	{
		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x060030E5 RID: 12517 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x00003789 File Offset: 0x00001989
		public override Color GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x00003789 File Offset: 0x00001989
		public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref Color value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x000E4AA4 File Offset: 0x000E2CA4
		public static Color ConvertValueToColor(string v, Color defaultValue)
		{
			Color color;
			bool flag = v == null || !ColorUtility.TryParseHtmlString(v, out color);
			Color color2;
			if (flag)
			{
				color2 = defaultValue;
			}
			else
			{
				color2 = color;
			}
			return color2;
		}

		// Token: 0x02000398 RID: 920
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
