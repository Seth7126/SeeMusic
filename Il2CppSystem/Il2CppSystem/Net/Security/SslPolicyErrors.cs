using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net.Security
{
	// Token: 0x0200027A RID: 634
	[OriginalName("System.dll", "System.Net.Security", "SslPolicyErrors")]
	[Flags]
	public enum SslPolicyErrors
	{
		// Token: 0x04001E64 RID: 7780
		None = 0,
		// Token: 0x04001E65 RID: 7781
		RemoteCertificateNotAvailable = 1,
		// Token: 0x04001E66 RID: 7782
		RemoteCertificateNameMismatch = 2,
		// Token: 0x04001E67 RID: 7783
		RemoteCertificateChainErrors = 4
	}
}
