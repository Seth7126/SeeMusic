using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000062 RID: 98
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "OpSigFlags")]
	[Flags]
	public enum OpSigFlags
	{
		// Token: 0x0400055A RID: 1370
		None = 0,
		// Token: 0x0400055B RID: 1371
		Convert = 1,
		// Token: 0x0400055C RID: 1372
		CanLift = 2,
		// Token: 0x0400055D RID: 1373
		AutoLift = 4,
		// Token: 0x0400055E RID: 1374
		Value = 7,
		// Token: 0x0400055F RID: 1375
		Reference = 1,
		// Token: 0x04000560 RID: 1376
		BoolBit = 3
	}
}
