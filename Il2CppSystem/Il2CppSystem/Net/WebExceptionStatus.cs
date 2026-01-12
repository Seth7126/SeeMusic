using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net
{
	// Token: 0x020001A8 RID: 424
	[OriginalName("System.dll", "System.Net", "WebExceptionStatus")]
	public enum WebExceptionStatus
	{
		// Token: 0x04001426 RID: 5158
		Success,
		// Token: 0x04001427 RID: 5159
		NameResolutionFailure,
		// Token: 0x04001428 RID: 5160
		ConnectFailure,
		// Token: 0x04001429 RID: 5161
		ReceiveFailure,
		// Token: 0x0400142A RID: 5162
		SendFailure,
		// Token: 0x0400142B RID: 5163
		PipelineFailure,
		// Token: 0x0400142C RID: 5164
		RequestCanceled,
		// Token: 0x0400142D RID: 5165
		ProtocolError,
		// Token: 0x0400142E RID: 5166
		ConnectionClosed,
		// Token: 0x0400142F RID: 5167
		TrustFailure,
		// Token: 0x04001430 RID: 5168
		SecureChannelFailure,
		// Token: 0x04001431 RID: 5169
		ServerProtocolViolation,
		// Token: 0x04001432 RID: 5170
		KeepAliveFailure,
		// Token: 0x04001433 RID: 5171
		Pending,
		// Token: 0x04001434 RID: 5172
		Timeout,
		// Token: 0x04001435 RID: 5173
		ProxyNameResolutionFailure,
		// Token: 0x04001436 RID: 5174
		UnknownError,
		// Token: 0x04001437 RID: 5175
		MessageLengthLimitExceeded,
		// Token: 0x04001438 RID: 5176
		CacheEntryNotFound,
		// Token: 0x04001439 RID: 5177
		RequestProhibitedByCachePolicy,
		// Token: 0x0400143A RID: 5178
		RequestProhibitedByProxy
	}
}
