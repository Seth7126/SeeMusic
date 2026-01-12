using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.IO
{
	// Token: 0x02000760 RID: 1888
	[OriginalName("mscorlib.dll", "System.IO", "FileOptions")]
	[Flags]
	public enum FileOptions
	{
		// Token: 0x04004D23 RID: 19747
		None = 0,
		// Token: 0x04004D24 RID: 19748
		WriteThrough = -2147483648,
		// Token: 0x04004D25 RID: 19749
		Asynchronous = 1073741824,
		// Token: 0x04004D26 RID: 19750
		RandomAccess = 268435456,
		// Token: 0x04004D27 RID: 19751
		DeleteOnClose = 67108864,
		// Token: 0x04004D28 RID: 19752
		SequentialScan = 134217728,
		// Token: 0x04004D29 RID: 19753
		Encrypted = 16384
	}
}
