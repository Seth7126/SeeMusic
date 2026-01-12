using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x0200000E RID: 14
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpCallFlags")]
	[Flags]
	public enum CSharpCallFlags
	{
		// Token: 0x04000055 RID: 85
		None = 0,
		// Token: 0x04000056 RID: 86
		SimpleNameCall = 1,
		// Token: 0x04000057 RID: 87
		EventHookup = 2,
		// Token: 0x04000058 RID: 88
		ResultDiscarded = 4
	}
}
