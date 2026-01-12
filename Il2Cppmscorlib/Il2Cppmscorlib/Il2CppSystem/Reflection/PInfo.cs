using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200063B RID: 1595
	[OriginalName("mscorlib.dll", "System.Reflection", "PInfo")]
	[Flags]
	public enum PInfo
	{
		// Token: 0x04003EE7 RID: 16103
		Attributes = 1,
		// Token: 0x04003EE8 RID: 16104
		GetMethod = 2,
		// Token: 0x04003EE9 RID: 16105
		SetMethod = 4,
		// Token: 0x04003EEA RID: 16106
		ReflectedType = 8,
		// Token: 0x04003EEB RID: 16107
		DeclaringType = 16,
		// Token: 0x04003EEC RID: 16108
		Name = 32
	}
}
