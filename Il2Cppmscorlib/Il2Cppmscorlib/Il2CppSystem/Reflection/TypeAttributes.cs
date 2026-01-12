using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000615 RID: 1557
	[OriginalName("mscorlib.dll", "System.Reflection", "TypeAttributes")]
	[Flags]
	public enum TypeAttributes
	{
		// Token: 0x04003C61 RID: 15457
		VisibilityMask = 7,
		// Token: 0x04003C62 RID: 15458
		NotPublic = 0,
		// Token: 0x04003C63 RID: 15459
		Public = 1,
		// Token: 0x04003C64 RID: 15460
		NestedPublic = 2,
		// Token: 0x04003C65 RID: 15461
		NestedPrivate = 3,
		// Token: 0x04003C66 RID: 15462
		NestedFamily = 4,
		// Token: 0x04003C67 RID: 15463
		NestedAssembly = 5,
		// Token: 0x04003C68 RID: 15464
		NestedFamANDAssem = 6,
		// Token: 0x04003C69 RID: 15465
		NestedFamORAssem = 7,
		// Token: 0x04003C6A RID: 15466
		LayoutMask = 24,
		// Token: 0x04003C6B RID: 15467
		AutoLayout = 0,
		// Token: 0x04003C6C RID: 15468
		SequentialLayout = 8,
		// Token: 0x04003C6D RID: 15469
		ExplicitLayout = 16,
		// Token: 0x04003C6E RID: 15470
		ClassSemanticsMask = 32,
		// Token: 0x04003C6F RID: 15471
		Class = 0,
		// Token: 0x04003C70 RID: 15472
		Interface = 32,
		// Token: 0x04003C71 RID: 15473
		Abstract = 128,
		// Token: 0x04003C72 RID: 15474
		Sealed = 256,
		// Token: 0x04003C73 RID: 15475
		SpecialName = 1024,
		// Token: 0x04003C74 RID: 15476
		Import = 4096,
		// Token: 0x04003C75 RID: 15477
		Serializable = 8192,
		// Token: 0x04003C76 RID: 15478
		WindowsRuntime = 16384,
		// Token: 0x04003C77 RID: 15479
		StringFormatMask = 196608,
		// Token: 0x04003C78 RID: 15480
		AnsiClass = 0,
		// Token: 0x04003C79 RID: 15481
		UnicodeClass = 65536,
		// Token: 0x04003C7A RID: 15482
		AutoClass = 131072,
		// Token: 0x04003C7B RID: 15483
		CustomFormatClass = 196608,
		// Token: 0x04003C7C RID: 15484
		CustomFormatMask = 12582912,
		// Token: 0x04003C7D RID: 15485
		BeforeFieldInit = 1048576,
		// Token: 0x04003C7E RID: 15486
		RTSpecialName = 2048,
		// Token: 0x04003C7F RID: 15487
		HasSecurity = 262144,
		// Token: 0x04003C80 RID: 15488
		ReservedMask = 264192
	}
}
