using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Authentication
{
	// Token: 0x02000136 RID: 310
	[OriginalName("System.dll", "System.Security.Authentication", "SslProtocols")]
	[Flags]
	public enum SslProtocols
	{
		// Token: 0x04000E6C RID: 3692
		None = 0,
		// Token: 0x04000E6D RID: 3693
		Ssl2 = 12,
		// Token: 0x04000E6E RID: 3694
		Ssl3 = 48,
		// Token: 0x04000E6F RID: 3695
		Tls = 192,
		// Token: 0x04000E70 RID: 3696
		Tls11 = 768,
		// Token: 0x04000E71 RID: 3697
		Tls12 = 3072,
		// Token: 0x04000E72 RID: 3698
		Tls13 = 12288,
		// Token: 0x04000E73 RID: 3699
		Default = 240
	}
}
