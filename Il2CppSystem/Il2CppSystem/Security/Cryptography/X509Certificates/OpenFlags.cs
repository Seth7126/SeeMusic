using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000140 RID: 320
	[OriginalName("System.dll", "System.Security.Cryptography.X509Certificates", "OpenFlags")]
	[Flags]
	public enum OpenFlags
	{
		// Token: 0x04000EF8 RID: 3832
		ReadOnly = 0,
		// Token: 0x04000EF9 RID: 3833
		ReadWrite = 1,
		// Token: 0x04000EFA RID: 3834
		MaxAllowed = 2,
		// Token: 0x04000EFB RID: 3835
		OpenExistingOnly = 4,
		// Token: 0x04000EFC RID: 3836
		IncludeArchived = 8
	}
}
