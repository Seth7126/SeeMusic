using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x02000371 RID: 881
	[OriginalName("System.Core.dll", "System.IO.Pipes", "PipeOptions")]
	[Flags]
	public enum PipeOptions
	{
		// Token: 0x040013CE RID: 5070
		None = 0,
		// Token: 0x040013CF RID: 5071
		WriteThrough = -2147483648,
		// Token: 0x040013D0 RID: 5072
		Asynchronous = 1073741824,
		// Token: 0x040013D1 RID: 5073
		CurrentUserOnly = 536870912
	}
}
