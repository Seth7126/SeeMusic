using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x02000110 RID: 272
	[OriginalName("mscorlib.dll", "System", "LazyState")]
	public enum LazyState
	{
		// Token: 0x04000D21 RID: 3361
		NoneViaConstructor,
		// Token: 0x04000D22 RID: 3362
		NoneViaFactory,
		// Token: 0x04000D23 RID: 3363
		NoneException,
		// Token: 0x04000D24 RID: 3364
		PublicationOnlyViaConstructor,
		// Token: 0x04000D25 RID: 3365
		PublicationOnlyViaFactory,
		// Token: 0x04000D26 RID: 3366
		PublicationOnlyWait,
		// Token: 0x04000D27 RID: 3367
		PublicationOnlyException,
		// Token: 0x04000D28 RID: 3368
		ExecutionAndPublicationViaConstructor,
		// Token: 0x04000D29 RID: 3369
		ExecutionAndPublicationViaFactory,
		// Token: 0x04000D2A RID: 3370
		ExecutionAndPublicationException
	}
}
