using System;

namespace UnityEngine.Yoga
{
	// Token: 0x0200004C RID: 76
	public static class YogaValueExtensions
	{
		// Token: 0x0600024F RID: 591 RVA: 0x0000ABBC File Offset: 0x00008DBC
		public static YogaValue Percent(float value)
		{
			return YogaValue.Percent(value);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000ABD4 File Offset: 0x00008DD4
		public static YogaValue Pt(float value)
		{
			return YogaValue.Point(value);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000ABEC File Offset: 0x00008DEC
		public static YogaValue Percent(int value)
		{
			return YogaValue.Percent((float)value);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000AC08 File Offset: 0x00008E08
		public static YogaValue Pt(int value)
		{
			return YogaValue.Point((float)value);
		}
	}
}
