using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005FC RID: 1532
	[OriginalName("mscorlib.dll", "System.Reflection", "MemberTypes")]
	[Flags]
	public enum MemberTypes
	{
		// Token: 0x04003ADF RID: 15071
		Constructor = 1,
		// Token: 0x04003AE0 RID: 15072
		Event = 2,
		// Token: 0x04003AE1 RID: 15073
		Field = 4,
		// Token: 0x04003AE2 RID: 15074
		Method = 8,
		// Token: 0x04003AE3 RID: 15075
		Property = 16,
		// Token: 0x04003AE4 RID: 15076
		TypeInfo = 32,
		// Token: 0x04003AE5 RID: 15077
		Custom = 64,
		// Token: 0x04003AE6 RID: 15078
		NestedType = 128,
		// Token: 0x04003AE7 RID: 15079
		All = 191
	}
}
