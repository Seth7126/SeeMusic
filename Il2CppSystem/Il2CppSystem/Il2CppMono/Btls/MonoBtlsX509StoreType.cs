using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Btls
{
	// Token: 0x020000A1 RID: 161
	[OriginalName("System.dll", "Mono.Btls", "MonoBtlsX509StoreType")]
	public enum MonoBtlsX509StoreType
	{
		// Token: 0x040004AC RID: 1196
		Custom,
		// Token: 0x040004AD RID: 1197
		MachineTrustedRoots,
		// Token: 0x040004AE RID: 1198
		MachineIntermediateCA,
		// Token: 0x040004AF RID: 1199
		MachineUntrusted,
		// Token: 0x040004B0 RID: 1200
		UserTrustedRoots,
		// Token: 0x040004B1 RID: 1201
		UserIntermediateCA,
		// Token: 0x040004B2 RID: 1202
		UserUntrusted
	}
}
