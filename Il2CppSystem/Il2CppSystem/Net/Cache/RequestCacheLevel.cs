using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net.Cache
{
	// Token: 0x02000246 RID: 582
	[OriginalName("System.dll", "System.Net.Cache", "RequestCacheLevel")]
	public enum RequestCacheLevel
	{
		// Token: 0x04001B3B RID: 6971
		Default,
		// Token: 0x04001B3C RID: 6972
		BypassCache,
		// Token: 0x04001B3D RID: 6973
		CacheOnly,
		// Token: 0x04001B3E RID: 6974
		CacheIfAvailable,
		// Token: 0x04001B3F RID: 6975
		Revalidate,
		// Token: 0x04001B40 RID: 6976
		Reload,
		// Token: 0x04001B41 RID: 6977
		NoCacheNoStore
	}
}
