using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.IO
{
	// Token: 0x0200078F RID: 1935
	[OriginalName("mscorlib.dll", "System.IO", "FileAttributes")]
	[Flags]
	public enum FileAttributes
	{
		// Token: 0x04004FD7 RID: 20439
		ReadOnly = 1,
		// Token: 0x04004FD8 RID: 20440
		Hidden = 2,
		// Token: 0x04004FD9 RID: 20441
		System = 4,
		// Token: 0x04004FDA RID: 20442
		Directory = 16,
		// Token: 0x04004FDB RID: 20443
		Archive = 32,
		// Token: 0x04004FDC RID: 20444
		Device = 64,
		// Token: 0x04004FDD RID: 20445
		Normal = 128,
		// Token: 0x04004FDE RID: 20446
		Temporary = 256,
		// Token: 0x04004FDF RID: 20447
		SparseFile = 512,
		// Token: 0x04004FE0 RID: 20448
		ReparsePoint = 1024,
		// Token: 0x04004FE1 RID: 20449
		Compressed = 2048,
		// Token: 0x04004FE2 RID: 20450
		Offline = 4096,
		// Token: 0x04004FE3 RID: 20451
		NotContentIndexed = 8192,
		// Token: 0x04004FE4 RID: 20452
		Encrypted = 16384,
		// Token: 0x04004FE5 RID: 20453
		IntegrityStream = 32768,
		// Token: 0x04004FE6 RID: 20454
		NoScrubData = 131072
	}
}
