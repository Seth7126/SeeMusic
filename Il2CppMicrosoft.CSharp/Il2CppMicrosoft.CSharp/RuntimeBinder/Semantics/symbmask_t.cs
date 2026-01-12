using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000090 RID: 144
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "symbmask_t")]
	[Flags]
	public enum symbmask_t : long
	{
		// Token: 0x0400081F RID: 2079
		MASK_NamespaceSymbol = 1L,
		// Token: 0x04000820 RID: 2080
		MASK_AggregateSymbol = 2L,
		// Token: 0x04000821 RID: 2081
		MASK_TypeParameterSymbol = 4L,
		// Token: 0x04000822 RID: 2082
		MASK_FieldSymbol = 8L,
		// Token: 0x04000823 RID: 2083
		MASK_MethodSymbol = 32L,
		// Token: 0x04000824 RID: 2084
		MASK_PropertySymbol = 64L,
		// Token: 0x04000825 RID: 2085
		MASK_EventSymbol = 128L,
		// Token: 0x04000826 RID: 2086
		MASK_ALL = -1L,
		// Token: 0x04000827 RID: 2087
		MASK_Member = 232L
	}
}
