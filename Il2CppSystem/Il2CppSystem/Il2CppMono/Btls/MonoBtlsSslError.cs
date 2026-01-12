using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Btls
{
	// Token: 0x02000087 RID: 135
	[OriginalName("System.dll", "Mono.Btls", "MonoBtlsSslError")]
	public enum MonoBtlsSslError
	{
		// Token: 0x040003A1 RID: 929
		None,
		// Token: 0x040003A2 RID: 930
		Ssl,
		// Token: 0x040003A3 RID: 931
		WantRead,
		// Token: 0x040003A4 RID: 932
		WantWrite,
		// Token: 0x040003A5 RID: 933
		WantX509Lookup,
		// Token: 0x040003A6 RID: 934
		Syscall,
		// Token: 0x040003A7 RID: 935
		ZeroReturn,
		// Token: 0x040003A8 RID: 936
		WantConnect,
		// Token: 0x040003A9 RID: 937
		WantAccept,
		// Token: 0x040003AA RID: 938
		WantChannelIdLookup,
		// Token: 0x040003AB RID: 939
		PendingSession = 11,
		// Token: 0x040003AC RID: 940
		PendingCertificate,
		// Token: 0x040003AD RID: 941
		WantPrivateKeyOperation
	}
}
