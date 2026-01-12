using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x0200003F RID: 63
	[OriginalName("Mono.Security.dll", "Mono.Security.Interface", "MonoSslPolicyErrors")]
	[Flags]
	public enum MonoSslPolicyErrors
	{
		// Token: 0x04000329 RID: 809
		None = 0,
		// Token: 0x0400032A RID: 810
		RemoteCertificateNotAvailable = 1,
		// Token: 0x0400032B RID: 811
		RemoteCertificateNameMismatch = 2,
		// Token: 0x0400032C RID: 812
		RemoteCertificateChainErrors = 4
	}
}
