using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Security.Protocol.Ntlm
{
	// Token: 0x02000033 RID: 51
	[OriginalName("Mono.Security.dll", "Mono.Security.Protocol.Ntlm", "NtlmFlags")]
	[Flags]
	public enum NtlmFlags
	{
		// Token: 0x040001B9 RID: 441
		NegotiateUnicode = 1,
		// Token: 0x040001BA RID: 442
		NegotiateOem = 2,
		// Token: 0x040001BB RID: 443
		RequestTarget = 4,
		// Token: 0x040001BC RID: 444
		NegotiateNtlm = 512,
		// Token: 0x040001BD RID: 445
		NegotiateDomainSupplied = 4096,
		// Token: 0x040001BE RID: 446
		NegotiateWorkstationSupplied = 8192,
		// Token: 0x040001BF RID: 447
		NegotiateAlwaysSign = 32768,
		// Token: 0x040001C0 RID: 448
		NegotiateNtlm2Key = 524288,
		// Token: 0x040001C1 RID: 449
		Negotiate128 = 536870912,
		// Token: 0x040001C2 RID: 450
		Negotiate56 = -2147483648
	}
}
