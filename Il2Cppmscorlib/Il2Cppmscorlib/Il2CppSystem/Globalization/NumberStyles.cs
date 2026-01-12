using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000670 RID: 1648
	[OriginalName("mscorlib.dll", "System.Globalization", "NumberStyles")]
	[Flags]
	public enum NumberStyles
	{
		// Token: 0x04004233 RID: 16947
		None = 0,
		// Token: 0x04004234 RID: 16948
		AllowLeadingWhite = 1,
		// Token: 0x04004235 RID: 16949
		AllowTrailingWhite = 2,
		// Token: 0x04004236 RID: 16950
		AllowLeadingSign = 4,
		// Token: 0x04004237 RID: 16951
		AllowTrailingSign = 8,
		// Token: 0x04004238 RID: 16952
		AllowParentheses = 16,
		// Token: 0x04004239 RID: 16953
		AllowDecimalPoint = 32,
		// Token: 0x0400423A RID: 16954
		AllowThousands = 64,
		// Token: 0x0400423B RID: 16955
		AllowExponent = 128,
		// Token: 0x0400423C RID: 16956
		AllowCurrencySymbol = 256,
		// Token: 0x0400423D RID: 16957
		AllowHexSpecifier = 512,
		// Token: 0x0400423E RID: 16958
		Integer = 7,
		// Token: 0x0400423F RID: 16959
		HexNumber = 515,
		// Token: 0x04004240 RID: 16960
		Number = 111,
		// Token: 0x04004241 RID: 16961
		Float = 167,
		// Token: 0x04004242 RID: 16962
		Currency = 383,
		// Token: 0x04004243 RID: 16963
		Any = 511
	}
}
