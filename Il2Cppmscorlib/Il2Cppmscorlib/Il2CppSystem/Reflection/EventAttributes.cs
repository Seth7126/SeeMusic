using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005EE RID: 1518
	[OriginalName("mscorlib.dll", "System.Reflection", "EventAttributes")]
	[Flags]
	public enum EventAttributes
	{
		// Token: 0x04003A65 RID: 14949
		None = 0,
		// Token: 0x04003A66 RID: 14950
		SpecialName = 512,
		// Token: 0x04003A67 RID: 14951
		RTSpecialName = 1024,
		// Token: 0x04003A68 RID: 14952
		ReservedMask = 1024
	}
}
