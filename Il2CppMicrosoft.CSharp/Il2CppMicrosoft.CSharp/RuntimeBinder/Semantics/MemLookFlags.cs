using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200006A RID: 106
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MemLookFlags")]
	[Flags]
	public enum MemLookFlags : uint
	{
		// Token: 0x040005E3 RID: 1507
		None = 0U,
		// Token: 0x040005E4 RID: 1508
		Ctor = 2U,
		// Token: 0x040005E5 RID: 1509
		NewObj = 16U,
		// Token: 0x040005E6 RID: 1510
		Operator = 8U,
		// Token: 0x040005E7 RID: 1511
		Indexer = 4U,
		// Token: 0x040005E8 RID: 1512
		UserCallable = 256U,
		// Token: 0x040005E9 RID: 1513
		BaseCall = 64U,
		// Token: 0x040005EA RID: 1514
		MustBeInvocable = 536870912U,
		// Token: 0x040005EB RID: 1515
		All = 536871262U
	}
}
