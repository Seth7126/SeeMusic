using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200065D RID: 1629
	[OriginalName("mscorlib.dll", "System.Globalization", "CompareOptions")]
	[Flags]
	public enum CompareOptions
	{
		// Token: 0x040040D1 RID: 16593
		None = 0,
		// Token: 0x040040D2 RID: 16594
		IgnoreCase = 1,
		// Token: 0x040040D3 RID: 16595
		IgnoreNonSpace = 2,
		// Token: 0x040040D4 RID: 16596
		IgnoreSymbols = 4,
		// Token: 0x040040D5 RID: 16597
		IgnoreKanaType = 8,
		// Token: 0x040040D6 RID: 16598
		IgnoreWidth = 16,
		// Token: 0x040040D7 RID: 16599
		OrdinalIgnoreCase = 268435456,
		// Token: 0x040040D8 RID: 16600
		StringSort = 536870912,
		// Token: 0x040040D9 RID: 16601
		Ordinal = 1073741824
	}
}
