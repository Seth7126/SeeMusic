using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000603 RID: 1539
	[OriginalName("mscorlib.dll", "System.Reflection", "ParameterAttributes")]
	[Flags]
	public enum ParameterAttributes
	{
		// Token: 0x04003B5D RID: 15197
		None = 0,
		// Token: 0x04003B5E RID: 15198
		In = 1,
		// Token: 0x04003B5F RID: 15199
		Out = 2,
		// Token: 0x04003B60 RID: 15200
		Lcid = 4,
		// Token: 0x04003B61 RID: 15201
		Retval = 8,
		// Token: 0x04003B62 RID: 15202
		Optional = 16,
		// Token: 0x04003B63 RID: 15203
		HasDefault = 4096,
		// Token: 0x04003B64 RID: 15204
		HasFieldMarshal = 8192,
		// Token: 0x04003B65 RID: 15205
		Reserved3 = 16384,
		// Token: 0x04003B66 RID: 15206
		Reserved4 = 32768,
		// Token: 0x04003B67 RID: 15207
		ReservedMask = 61440
	}
}
