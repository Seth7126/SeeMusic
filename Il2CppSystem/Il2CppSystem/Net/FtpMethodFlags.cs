using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net
{
	// Token: 0x02000183 RID: 387
	[OriginalName("System.dll", "System.Net", "FtpMethodFlags")]
	[Flags]
	public enum FtpMethodFlags
	{
		// Token: 0x04001283 RID: 4739
		None = 0,
		// Token: 0x04001284 RID: 4740
		IsDownload = 1,
		// Token: 0x04001285 RID: 4741
		IsUpload = 2,
		// Token: 0x04001286 RID: 4742
		TakesParameter = 4,
		// Token: 0x04001287 RID: 4743
		MayTakeParameter = 8,
		// Token: 0x04001288 RID: 4744
		DoesNotTakeParameter = 16,
		// Token: 0x04001289 RID: 4745
		ParameterIsDirectory = 32,
		// Token: 0x0400128A RID: 4746
		ShouldParseForResponseUri = 64,
		// Token: 0x0400128B RID: 4747
		HasHttpCommand = 128,
		// Token: 0x0400128C RID: 4748
		MustChangeWorkingDirectoryToPath = 256
	}
}
