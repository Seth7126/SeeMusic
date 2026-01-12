using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x0200013E RID: 318
	[OriginalName("System.dll", "System.Security.Cryptography", "AsnDecodeStatus")]
	public enum AsnDecodeStatus
	{
		// Token: 0x04000EDD RID: 3805
		NotDecoded = -1,
		// Token: 0x04000EDE RID: 3806
		Ok,
		// Token: 0x04000EDF RID: 3807
		BadAsn,
		// Token: 0x04000EE0 RID: 3808
		BadTag,
		// Token: 0x04000EE1 RID: 3809
		BadLength,
		// Token: 0x04000EE2 RID: 3810
		InformationNotAvailable
	}
}
