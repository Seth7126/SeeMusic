using System;
using Il2CppSystem.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x02000395 RID: 917
	public class UxmlDoubleAttributeDescription : TypedUxmlAttributeDescription<double>
	{
		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x060030E1 RID: 12513 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x00003789 File Offset: 0x00001989
		public override double GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x00003789 File Offset: 0x00001989
		public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref double value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x000E4A6C File Offset: 0x000E2C6C
		public static double ConvertValueToDouble(string v, double defaultValue)
		{
			double num;
			bool flag = v == null || !double.TryParse(v, 167, CultureInfo.InvariantCulture, ref num);
			double num2;
			if (flag)
			{
				num2 = defaultValue;
			}
			else
			{
				num2 = num;
			}
			return num2;
		}

		// Token: 0x02000396 RID: 918
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
