using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000540 RID: 1344
	[OriginalName("mscorlib.dll", "System.Runtime.InteropServices", "CallingConvention")]
	[Serializable]
	public enum CallingConvention
	{
		// Token: 0x04003753 RID: 14163
		Winapi = 1,
		// Token: 0x04003754 RID: 14164
		Cdecl,
		// Token: 0x04003755 RID: 14165
		StdCall,
		// Token: 0x04003756 RID: 14166
		ThisCall,
		// Token: 0x04003757 RID: 14167
		FastCall
	}
}
