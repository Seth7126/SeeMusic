using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005FD RID: 1533
	[OriginalName("mscorlib.dll", "System.Reflection", "MethodAttributes")]
	[Flags]
	public enum MethodAttributes
	{
		// Token: 0x04003AE9 RID: 15081
		MemberAccessMask = 7,
		// Token: 0x04003AEA RID: 15082
		PrivateScope = 0,
		// Token: 0x04003AEB RID: 15083
		Private = 1,
		// Token: 0x04003AEC RID: 15084
		FamANDAssem = 2,
		// Token: 0x04003AED RID: 15085
		Assembly = 3,
		// Token: 0x04003AEE RID: 15086
		Family = 4,
		// Token: 0x04003AEF RID: 15087
		FamORAssem = 5,
		// Token: 0x04003AF0 RID: 15088
		Public = 6,
		// Token: 0x04003AF1 RID: 15089
		Static = 16,
		// Token: 0x04003AF2 RID: 15090
		Final = 32,
		// Token: 0x04003AF3 RID: 15091
		Virtual = 64,
		// Token: 0x04003AF4 RID: 15092
		HideBySig = 128,
		// Token: 0x04003AF5 RID: 15093
		CheckAccessOnOverride = 512,
		// Token: 0x04003AF6 RID: 15094
		VtableLayoutMask = 256,
		// Token: 0x04003AF7 RID: 15095
		ReuseSlot = 0,
		// Token: 0x04003AF8 RID: 15096
		NewSlot = 256,
		// Token: 0x04003AF9 RID: 15097
		Abstract = 1024,
		// Token: 0x04003AFA RID: 15098
		SpecialName = 2048,
		// Token: 0x04003AFB RID: 15099
		PinvokeImpl = 8192,
		// Token: 0x04003AFC RID: 15100
		UnmanagedExport = 8,
		// Token: 0x04003AFD RID: 15101
		RTSpecialName = 4096,
		// Token: 0x04003AFE RID: 15102
		HasSecurity = 16384,
		// Token: 0x04003AFF RID: 15103
		RequireSecObject = 32768,
		// Token: 0x04003B00 RID: 15104
		ReservedMask = 53248
	}
}
