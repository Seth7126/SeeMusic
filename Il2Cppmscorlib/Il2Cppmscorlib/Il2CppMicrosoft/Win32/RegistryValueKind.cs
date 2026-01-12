using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.Win32
{
	// Token: 0x02000080 RID: 128
	[OriginalName("mscorlib.dll", "Microsoft.Win32", "RegistryValueKind")]
	public enum RegistryValueKind
	{
		// Token: 0x04000528 RID: 1320
		String = 1,
		// Token: 0x04000529 RID: 1321
		ExpandString,
		// Token: 0x0400052A RID: 1322
		Binary,
		// Token: 0x0400052B RID: 1323
		DWord,
		// Token: 0x0400052C RID: 1324
		MultiString = 7,
		// Token: 0x0400052D RID: 1325
		QWord = 11,
		// Token: 0x0400052E RID: 1326
		Unknown = 0,
		// Token: 0x0400052F RID: 1327
		None = -1
	}
}
