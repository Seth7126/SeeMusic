using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Security.X509
{
	// Token: 0x02000015 RID: 21
	[OriginalName("Mono.Security.dll", "Mono.Security.X509", "X509ChainStatusFlags")]
	[Flags]
	[Serializable]
	public enum X509ChainStatusFlags
	{
		// Token: 0x04000128 RID: 296
		InvalidBasicConstraints = 1024,
		// Token: 0x04000129 RID: 297
		NoError = 0,
		// Token: 0x0400012A RID: 298
		NotSignatureValid = 8,
		// Token: 0x0400012B RID: 299
		NotTimeNested = 2,
		// Token: 0x0400012C RID: 300
		NotTimeValid = 1,
		// Token: 0x0400012D RID: 301
		PartialChain = 65536,
		// Token: 0x0400012E RID: 302
		UntrustedRoot = 32
	}
}
