using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000048 RID: 72
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "BindingFlag")]
	[Flags]
	public enum BindingFlag
	{
		// Token: 0x0400044B RID: 1099
		BIND_RVALUEREQUIRED = 1,
		// Token: 0x0400044C RID: 1100
		BIND_MEMBERSET = 2,
		// Token: 0x0400044D RID: 1101
		BIND_FIXEDVALUE = 16,
		// Token: 0x0400044E RID: 1102
		BIND_ARGUMENTS = 32,
		// Token: 0x0400044F RID: 1103
		BIND_BASECALL = 64,
		// Token: 0x04000450 RID: 1104
		BIND_USINGVALUE = 128,
		// Token: 0x04000451 RID: 1105
		BIND_STMTEXPRONLY = 256,
		// Token: 0x04000452 RID: 1106
		BIND_TYPEOK = 512,
		// Token: 0x04000453 RID: 1107
		BIND_MAYBECONFUSEDNEGATIVECAST = 1024,
		// Token: 0x04000454 RID: 1108
		BIND_METHODNOTOK = 2048,
		// Token: 0x04000455 RID: 1109
		BIND_DECLNOTOK = 4096,
		// Token: 0x04000456 RID: 1110
		BIND_NOPARAMS = 8192,
		// Token: 0x04000457 RID: 1111
		BIND_SPECULATIVELY = 16384
	}
}
