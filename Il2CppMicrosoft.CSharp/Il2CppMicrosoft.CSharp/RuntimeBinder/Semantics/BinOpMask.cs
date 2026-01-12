using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000046 RID: 70
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "BinOpMask")]
	[Flags]
	public enum BinOpMask
	{
		// Token: 0x04000433 RID: 1075
		None = 0,
		// Token: 0x04000434 RID: 1076
		Add = 1,
		// Token: 0x04000435 RID: 1077
		Sub = 2,
		// Token: 0x04000436 RID: 1078
		Mul = 4,
		// Token: 0x04000437 RID: 1079
		Shift = 8,
		// Token: 0x04000438 RID: 1080
		Equal = 16,
		// Token: 0x04000439 RID: 1081
		Compare = 32,
		// Token: 0x0400043A RID: 1082
		Bitwise = 64,
		// Token: 0x0400043B RID: 1083
		BitXor = 128,
		// Token: 0x0400043C RID: 1084
		Logical = 256,
		// Token: 0x0400043D RID: 1085
		Integer = 247,
		// Token: 0x0400043E RID: 1086
		Real = 55,
		// Token: 0x0400043F RID: 1087
		BoolNorm = 144,
		// Token: 0x04000440 RID: 1088
		Delegate = 19,
		// Token: 0x04000441 RID: 1089
		Enum = 242,
		// Token: 0x04000442 RID: 1090
		EnumUnder = 3,
		// Token: 0x04000443 RID: 1091
		UnderEnum = 1
	}
}
