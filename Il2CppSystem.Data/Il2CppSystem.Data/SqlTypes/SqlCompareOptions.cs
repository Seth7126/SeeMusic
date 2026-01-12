using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B8 RID: 184
	[OriginalName("System.Data.dll", "System.Data.SqlTypes", "SqlCompareOptions")]
	[Flags]
	public enum SqlCompareOptions
	{
		// Token: 0x04000DEC RID: 3564
		None = 0,
		// Token: 0x04000DED RID: 3565
		IgnoreCase = 1,
		// Token: 0x04000DEE RID: 3566
		IgnoreNonSpace = 2,
		// Token: 0x04000DEF RID: 3567
		IgnoreKanaType = 8,
		// Token: 0x04000DF0 RID: 3568
		IgnoreWidth = 16,
		// Token: 0x04000DF1 RID: 3569
		BinarySort = 32768,
		// Token: 0x04000DF2 RID: 3570
		BinarySort2 = 16384
	}
}
