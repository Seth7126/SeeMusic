using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200053B RID: 1339
	[OriginalName("mscorlib.dll", "System.Runtime.InteropServices", "DllImportSearchPath")]
	[Flags]
	public enum DllImportSearchPath
	{
		// Token: 0x04003734 RID: 14132
		UseDllDirectoryForDependencies = 256,
		// Token: 0x04003735 RID: 14133
		ApplicationDirectory = 512,
		// Token: 0x04003736 RID: 14134
		UserDirectories = 1024,
		// Token: 0x04003737 RID: 14135
		System32 = 2048,
		// Token: 0x04003738 RID: 14136
		SafeDirectories = 4096,
		// Token: 0x04003739 RID: 14137
		AssemblyDirectory = 2,
		// Token: 0x0400373A RID: 14138
		LegacyBehavior = 0
	}
}
