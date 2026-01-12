using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x020000C7 RID: 199
	[OriginalName("mscorlib.dll", "System", "AttributeTargets")]
	[Flags]
	public enum AttributeTargets
	{
		// Token: 0x0400079C RID: 1948
		Assembly = 1,
		// Token: 0x0400079D RID: 1949
		Module = 2,
		// Token: 0x0400079E RID: 1950
		Class = 4,
		// Token: 0x0400079F RID: 1951
		Struct = 8,
		// Token: 0x040007A0 RID: 1952
		Enum = 16,
		// Token: 0x040007A1 RID: 1953
		Constructor = 32,
		// Token: 0x040007A2 RID: 1954
		Method = 64,
		// Token: 0x040007A3 RID: 1955
		Property = 128,
		// Token: 0x040007A4 RID: 1956
		Field = 256,
		// Token: 0x040007A5 RID: 1957
		Event = 512,
		// Token: 0x040007A6 RID: 1958
		Interface = 1024,
		// Token: 0x040007A7 RID: 1959
		Parameter = 2048,
		// Token: 0x040007A8 RID: 1960
		Delegate = 4096,
		// Token: 0x040007A9 RID: 1961
		ReturnValue = 8192,
		// Token: 0x040007AA RID: 1962
		GenericParameter = 16384,
		// Token: 0x040007AB RID: 1963
		All = 32767
	}
}
