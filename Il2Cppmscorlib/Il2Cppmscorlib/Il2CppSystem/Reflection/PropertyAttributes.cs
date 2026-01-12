using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000608 RID: 1544
	[OriginalName("mscorlib.dll", "System.Reflection", "PropertyAttributes")]
	[Flags]
	public enum PropertyAttributes
	{
		// Token: 0x04003B8C RID: 15244
		None = 0,
		// Token: 0x04003B8D RID: 15245
		SpecialName = 512,
		// Token: 0x04003B8E RID: 15246
		RTSpecialName = 1024,
		// Token: 0x04003B8F RID: 15247
		HasDefault = 4096,
		// Token: 0x04003B90 RID: 15248
		Reserved2 = 8192,
		// Token: 0x04003B91 RID: 15249
		Reserved3 = 16384,
		// Token: 0x04003B92 RID: 15250
		Reserved4 = 32768,
		// Token: 0x04003B93 RID: 15251
		ReservedMask = 62464
	}
}
