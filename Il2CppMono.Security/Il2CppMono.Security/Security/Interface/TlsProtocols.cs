using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x02000047 RID: 71
	[OriginalName("Mono.Security.dll", "Mono.Security.Interface", "TlsProtocols")]
	[Flags]
	public enum TlsProtocols
	{
		// Token: 0x04000377 RID: 887
		Zero = 0,
		// Token: 0x04000378 RID: 888
		Tls10Client = 128,
		// Token: 0x04000379 RID: 889
		Tls10Server = 64,
		// Token: 0x0400037A RID: 890
		Tls10 = 192,
		// Token: 0x0400037B RID: 891
		Tls11Client = 512,
		// Token: 0x0400037C RID: 892
		Tls11Server = 256,
		// Token: 0x0400037D RID: 893
		Tls11 = 768,
		// Token: 0x0400037E RID: 894
		Tls12Client = 2048,
		// Token: 0x0400037F RID: 895
		Tls12Server = 1024,
		// Token: 0x04000380 RID: 896
		Tls12 = 3072,
		// Token: 0x04000381 RID: 897
		ClientMask = 2688,
		// Token: 0x04000382 RID: 898
		ServerMask = 1344
	}
}
