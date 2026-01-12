using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005F2 RID: 1522
	[OriginalName("mscorlib.dll", "System.Reflection", "FieldAttributes")]
	[Flags]
	public enum FieldAttributes
	{
		// Token: 0x04003A80 RID: 14976
		FieldAccessMask = 7,
		// Token: 0x04003A81 RID: 14977
		PrivateScope = 0,
		// Token: 0x04003A82 RID: 14978
		Private = 1,
		// Token: 0x04003A83 RID: 14979
		FamANDAssem = 2,
		// Token: 0x04003A84 RID: 14980
		Assembly = 3,
		// Token: 0x04003A85 RID: 14981
		Family = 4,
		// Token: 0x04003A86 RID: 14982
		FamORAssem = 5,
		// Token: 0x04003A87 RID: 14983
		Public = 6,
		// Token: 0x04003A88 RID: 14984
		Static = 16,
		// Token: 0x04003A89 RID: 14985
		InitOnly = 32,
		// Token: 0x04003A8A RID: 14986
		Literal = 64,
		// Token: 0x04003A8B RID: 14987
		NotSerialized = 128,
		// Token: 0x04003A8C RID: 14988
		SpecialName = 512,
		// Token: 0x04003A8D RID: 14989
		PinvokeImpl = 8192,
		// Token: 0x04003A8E RID: 14990
		RTSpecialName = 1024,
		// Token: 0x04003A8F RID: 14991
		HasFieldMarshal = 4096,
		// Token: 0x04003A90 RID: 14992
		HasDefault = 32768,
		// Token: 0x04003A91 RID: 14993
		HasFieldRVA = 256,
		// Token: 0x04003A92 RID: 14994
		ReservedMask = 38144
	}
}
