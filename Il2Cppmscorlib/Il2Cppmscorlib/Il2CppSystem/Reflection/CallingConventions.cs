using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005EA RID: 1514
	[OriginalName("mscorlib.dll", "System.Reflection", "CallingConventions")]
	[Flags]
	public enum CallingConventions
	{
		// Token: 0x04003A4E RID: 14926
		Standard = 1,
		// Token: 0x04003A4F RID: 14927
		VarArgs = 2,
		// Token: 0x04003A50 RID: 14928
		Any = 3,
		// Token: 0x04003A51 RID: 14929
		HasThis = 32,
		// Token: 0x04003A52 RID: 14930
		ExplicitThis = 64
	}
}
