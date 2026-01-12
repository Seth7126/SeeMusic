using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x020000C5 RID: 197
	[OriginalName("System.dll", "System", "UnescapeMode")]
	[Flags]
	public enum UnescapeMode
	{
		// Token: 0x040006C2 RID: 1730
		CopyOnly = 0,
		// Token: 0x040006C3 RID: 1731
		Escape = 1,
		// Token: 0x040006C4 RID: 1732
		Unescape = 2,
		// Token: 0x040006C5 RID: 1733
		EscapeUnescape = 3,
		// Token: 0x040006C6 RID: 1734
		V1ToStringFlag = 4,
		// Token: 0x040006C7 RID: 1735
		UnescapeAll = 8,
		// Token: 0x040006C8 RID: 1736
		UnescapeAllOrThrow = 24
	}
}
