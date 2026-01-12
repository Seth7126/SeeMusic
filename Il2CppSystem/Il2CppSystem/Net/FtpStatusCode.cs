using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net
{
	// Token: 0x02000193 RID: 403
	[OriginalName("System.dll", "System.Net", "FtpStatusCode")]
	public enum FtpStatusCode
	{
		// Token: 0x0400135F RID: 4959
		Undefined,
		// Token: 0x04001360 RID: 4960
		RestartMarker = 110,
		// Token: 0x04001361 RID: 4961
		ServiceTemporarilyNotAvailable = 120,
		// Token: 0x04001362 RID: 4962
		DataAlreadyOpen = 125,
		// Token: 0x04001363 RID: 4963
		OpeningData = 150,
		// Token: 0x04001364 RID: 4964
		CommandOK = 200,
		// Token: 0x04001365 RID: 4965
		CommandExtraneous = 202,
		// Token: 0x04001366 RID: 4966
		DirectoryStatus = 212,
		// Token: 0x04001367 RID: 4967
		FileStatus,
		// Token: 0x04001368 RID: 4968
		SystemType = 215,
		// Token: 0x04001369 RID: 4969
		SendUserCommand = 220,
		// Token: 0x0400136A RID: 4970
		ClosingControl,
		// Token: 0x0400136B RID: 4971
		ClosingData = 226,
		// Token: 0x0400136C RID: 4972
		EnteringPassive,
		// Token: 0x0400136D RID: 4973
		LoggedInProceed = 230,
		// Token: 0x0400136E RID: 4974
		ServerWantsSecureSession = 234,
		// Token: 0x0400136F RID: 4975
		FileActionOK = 250,
		// Token: 0x04001370 RID: 4976
		PathnameCreated = 257,
		// Token: 0x04001371 RID: 4977
		SendPasswordCommand = 331,
		// Token: 0x04001372 RID: 4978
		NeedLoginAccount,
		// Token: 0x04001373 RID: 4979
		FileCommandPending = 350,
		// Token: 0x04001374 RID: 4980
		ServiceNotAvailable = 421,
		// Token: 0x04001375 RID: 4981
		CantOpenData = 425,
		// Token: 0x04001376 RID: 4982
		ConnectionClosed,
		// Token: 0x04001377 RID: 4983
		ActionNotTakenFileUnavailableOrBusy = 450,
		// Token: 0x04001378 RID: 4984
		ActionAbortedLocalProcessingError,
		// Token: 0x04001379 RID: 4985
		ActionNotTakenInsufficientSpace,
		// Token: 0x0400137A RID: 4986
		CommandSyntaxError = 500,
		// Token: 0x0400137B RID: 4987
		ArgumentSyntaxError,
		// Token: 0x0400137C RID: 4988
		CommandNotImplemented,
		// Token: 0x0400137D RID: 4989
		BadCommandSequence,
		// Token: 0x0400137E RID: 4990
		NotLoggedIn = 530,
		// Token: 0x0400137F RID: 4991
		AccountNeeded = 532,
		// Token: 0x04001380 RID: 4992
		ActionNotTakenFileUnavailable = 550,
		// Token: 0x04001381 RID: 4993
		ActionAbortedUnknownPageType,
		// Token: 0x04001382 RID: 4994
		FileActionAborted,
		// Token: 0x04001383 RID: 4995
		ActionNotTakenFilenameNotAllowed
	}
}
