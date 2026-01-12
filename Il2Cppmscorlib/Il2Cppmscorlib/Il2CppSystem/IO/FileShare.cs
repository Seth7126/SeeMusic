using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.IO
{
	// Token: 0x02000761 RID: 1889
	[OriginalName("mscorlib.dll", "System.IO", "FileShare")]
	[Flags]
	public enum FileShare
	{
		// Token: 0x04004D2B RID: 19755
		None = 0,
		// Token: 0x04004D2C RID: 19756
		Read = 1,
		// Token: 0x04004D2D RID: 19757
		Write = 2,
		// Token: 0x04004D2E RID: 19758
		ReadWrite = 3,
		// Token: 0x04004D2F RID: 19759
		Delete = 4,
		// Token: 0x04004D30 RID: 19760
		Inheritable = 16
	}
}
