using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003A1 RID: 929
	[OriginalName("mscorlib.dll", "System.Security.Cryptography", "CspProviderFlags")]
	[Flags]
	[Serializable]
	public enum CspProviderFlags
	{
		// Token: 0x040027EB RID: 10219
		NoFlags = 0,
		// Token: 0x040027EC RID: 10220
		UseMachineKeyStore = 1,
		// Token: 0x040027ED RID: 10221
		UseDefaultKeyContainer = 2,
		// Token: 0x040027EE RID: 10222
		UseNonExportableKey = 4,
		// Token: 0x040027EF RID: 10223
		UseExistingKey = 8,
		// Token: 0x040027F0 RID: 10224
		UseArchivableKey = 16,
		// Token: 0x040027F1 RID: 10225
		UseUserProtectedKey = 32,
		// Token: 0x040027F2 RID: 10226
		NoPrompt = 64,
		// Token: 0x040027F3 RID: 10227
		CreateEphemeralKey = 128
	}
}
