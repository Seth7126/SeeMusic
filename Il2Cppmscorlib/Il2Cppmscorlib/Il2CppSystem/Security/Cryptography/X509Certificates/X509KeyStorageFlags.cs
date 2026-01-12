using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x020003E1 RID: 993
	[OriginalName("mscorlib.dll", "System.Security.Cryptography.X509Certificates", "X509KeyStorageFlags")]
	[Flags]
	public enum X509KeyStorageFlags
	{
		// Token: 0x04002A20 RID: 10784
		DefaultKeySet = 0,
		// Token: 0x04002A21 RID: 10785
		UserKeySet = 1,
		// Token: 0x04002A22 RID: 10786
		MachineKeySet = 2,
		// Token: 0x04002A23 RID: 10787
		Exportable = 4,
		// Token: 0x04002A24 RID: 10788
		UserProtected = 8,
		// Token: 0x04002A25 RID: 10789
		PersistKeySet = 16,
		// Token: 0x04002A26 RID: 10790
		EphemeralKeySet = 32
	}
}
