using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000515 RID: 1301
	[OriginalName("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "MessageEnum")]
	[Flags]
	[Serializable]
	public enum MessageEnum
	{
		// Token: 0x0400366A RID: 13930
		NoArgs = 1,
		// Token: 0x0400366B RID: 13931
		ArgsInline = 2,
		// Token: 0x0400366C RID: 13932
		ArgsIsArray = 4,
		// Token: 0x0400366D RID: 13933
		ArgsInArray = 8,
		// Token: 0x0400366E RID: 13934
		NoContext = 16,
		// Token: 0x0400366F RID: 13935
		ContextInline = 32,
		// Token: 0x04003670 RID: 13936
		ContextInArray = 64,
		// Token: 0x04003671 RID: 13937
		MethodSignatureInArray = 128,
		// Token: 0x04003672 RID: 13938
		PropertyInArray = 256,
		// Token: 0x04003673 RID: 13939
		NoReturnValue = 512,
		// Token: 0x04003674 RID: 13940
		ReturnValueVoid = 1024,
		// Token: 0x04003675 RID: 13941
		ReturnValueInline = 2048,
		// Token: 0x04003676 RID: 13942
		ReturnValueInArray = 4096,
		// Token: 0x04003677 RID: 13943
		ExceptionInArray = 8192,
		// Token: 0x04003678 RID: 13944
		GenericMethod = 32768
	}
}
