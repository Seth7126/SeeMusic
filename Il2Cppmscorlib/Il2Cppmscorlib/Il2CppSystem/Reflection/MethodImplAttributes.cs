using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005FF RID: 1535
	[OriginalName("mscorlib.dll", "System.Reflection", "MethodImplAttributes")]
	public enum MethodImplAttributes
	{
		// Token: 0x04003B26 RID: 15142
		CodeTypeMask = 3,
		// Token: 0x04003B27 RID: 15143
		IL = 0,
		// Token: 0x04003B28 RID: 15144
		Native,
		// Token: 0x04003B29 RID: 15145
		EnumValue2,
		// Token: 0x04003B2A RID: 15146
		Runtime,
		// Token: 0x04003B2B RID: 15147
		ManagedMask,
		// Token: 0x04003B2C RID: 15148
		Unmanaged = 4,
		// Token: 0x04003B2D RID: 15149
		Managed = 0,
		// Token: 0x04003B2E RID: 15150
		ForwardRef = 16,
		// Token: 0x04003B2F RID: 15151
		PreserveSig = 128,
		// Token: 0x04003B30 RID: 15152
		InternalCall = 4096,
		// Token: 0x04003B31 RID: 15153
		Synchronized = 32,
		// Token: 0x04003B32 RID: 15154
		NoInlining = 8,
		// Token: 0x04003B33 RID: 15155
		AggressiveInlining = 256,
		// Token: 0x04003B34 RID: 15156
		NoOptimization = 64,
		// Token: 0x04003B35 RID: 15157
		MaxMethodImplVal = 65535,
		// Token: 0x04003B36 RID: 15158
		SecurityMitigations = 1024
	}
}
