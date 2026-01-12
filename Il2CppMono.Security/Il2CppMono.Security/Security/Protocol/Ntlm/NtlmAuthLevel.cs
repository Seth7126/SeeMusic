using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Security.Protocol.Ntlm
{
	// Token: 0x02000032 RID: 50
	[OriginalName("Mono.Security.dll", "Mono.Security.Protocol.Ntlm", "NtlmAuthLevel")]
	public enum NtlmAuthLevel
	{
		// Token: 0x040001B4 RID: 436
		LM_and_NTLM,
		// Token: 0x040001B5 RID: 437
		LM_and_NTLM_and_try_NTLMv2_Session,
		// Token: 0x040001B6 RID: 438
		NTLM_only,
		// Token: 0x040001B7 RID: 439
		NTLMv2_only
	}
}
