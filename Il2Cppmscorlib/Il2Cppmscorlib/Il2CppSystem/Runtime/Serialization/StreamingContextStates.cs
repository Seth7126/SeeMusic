using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004D8 RID: 1240
	[OriginalName("mscorlib.dll", "System.Runtime.Serialization", "StreamingContextStates")]
	[Flags]
	[Serializable]
	public enum StreamingContextStates
	{
		// Token: 0x040032F9 RID: 13049
		CrossProcess = 1,
		// Token: 0x040032FA RID: 13050
		CrossMachine = 2,
		// Token: 0x040032FB RID: 13051
		File = 4,
		// Token: 0x040032FC RID: 13052
		Persistence = 8,
		// Token: 0x040032FD RID: 13053
		Remoting = 16,
		// Token: 0x040032FE RID: 13054
		Other = 32,
		// Token: 0x040032FF RID: 13055
		Clone = 64,
		// Token: 0x04003300 RID: 13056
		CrossAppDomain = 128,
		// Token: 0x04003301 RID: 13057
		All = 255
	}
}
