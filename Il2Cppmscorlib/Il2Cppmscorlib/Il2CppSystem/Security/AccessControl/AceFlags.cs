using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x020003FA RID: 1018
	[OriginalName("mscorlib.dll", "System.Security.AccessControl", "AceFlags")]
	[Flags]
	public enum AceFlags : byte
	{
		// Token: 0x04002BA6 RID: 11174
		None = 0,
		// Token: 0x04002BA7 RID: 11175
		ObjectInherit = 1,
		// Token: 0x04002BA8 RID: 11176
		ContainerInherit = 2,
		// Token: 0x04002BA9 RID: 11177
		NoPropagateInherit = 4,
		// Token: 0x04002BAA RID: 11178
		InheritOnly = 8,
		// Token: 0x04002BAB RID: 11179
		InheritanceFlags = 15,
		// Token: 0x04002BAC RID: 11180
		Inherited = 16,
		// Token: 0x04002BAD RID: 11181
		SuccessfulAccess = 64,
		// Token: 0x04002BAE RID: 11182
		FailedAccess = 128,
		// Token: 0x04002BAF RID: 11183
		AuditFlags = 192
	}
}
