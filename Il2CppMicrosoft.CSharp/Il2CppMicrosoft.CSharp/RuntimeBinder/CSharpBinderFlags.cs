using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x0200000D RID: 13
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpBinderFlags")]
	[Flags]
	public enum CSharpBinderFlags
	{
		// Token: 0x0400004A RID: 74
		None = 0,
		// Token: 0x0400004B RID: 75
		CheckedContext = 1,
		// Token: 0x0400004C RID: 76
		InvokeSimpleName = 2,
		// Token: 0x0400004D RID: 77
		InvokeSpecialName = 4,
		// Token: 0x0400004E RID: 78
		BinaryOperationLogical = 8,
		// Token: 0x0400004F RID: 79
		ConvertExplicit = 16,
		// Token: 0x04000050 RID: 80
		ConvertArrayIndex = 32,
		// Token: 0x04000051 RID: 81
		ResultIndexed = 64,
		// Token: 0x04000052 RID: 82
		ValueFromCompoundAssignment = 128,
		// Token: 0x04000053 RID: 83
		ResultDiscarded = 256
	}
}
