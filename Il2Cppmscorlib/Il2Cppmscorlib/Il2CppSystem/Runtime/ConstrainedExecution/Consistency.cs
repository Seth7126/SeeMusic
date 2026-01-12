using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Runtime.ConstrainedExecution
{
	// Token: 0x0200055B RID: 1371
	[OriginalName("mscorlib.dll", "System.Runtime.ConstrainedExecution", "Consistency")]
	public enum Consistency
	{
		// Token: 0x04003805 RID: 14341
		MayCorruptProcess,
		// Token: 0x04003806 RID: 14342
		MayCorruptAppDomain,
		// Token: 0x04003807 RID: 14343
		MayCorruptInstance,
		// Token: 0x04003808 RID: 14344
		WillNotCorruptState
	}
}
