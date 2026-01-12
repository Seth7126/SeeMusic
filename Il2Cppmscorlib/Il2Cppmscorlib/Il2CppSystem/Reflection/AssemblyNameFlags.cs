using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E4 RID: 1508
	[OriginalName("mscorlib.dll", "System.Reflection", "AssemblyNameFlags")]
	[Flags]
	public enum AssemblyNameFlags
	{
		// Token: 0x04003A25 RID: 14885
		None = 0,
		// Token: 0x04003A26 RID: 14886
		PublicKey = 1,
		// Token: 0x04003A27 RID: 14887
		EnableJITcompileOptimizer = 16384,
		// Token: 0x04003A28 RID: 14888
		EnableJITcompileTracking = 32768,
		// Token: 0x04003A29 RID: 14889
		Retargetable = 256
	}
}
