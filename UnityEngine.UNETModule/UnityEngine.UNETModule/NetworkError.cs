using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000081 RID: 129
	public enum NetworkError
	{
		// Token: 0x0400008C RID: 140
		Ok,
		// Token: 0x0400008D RID: 141
		WrongHost,
		// Token: 0x0400008E RID: 142
		WrongConnection,
		// Token: 0x0400008F RID: 143
		WrongChannel,
		// Token: 0x04000090 RID: 144
		NoResources,
		// Token: 0x04000091 RID: 145
		BadMessage,
		// Token: 0x04000092 RID: 146
		Timeout,
		// Token: 0x04000093 RID: 147
		MessageToLong,
		// Token: 0x04000094 RID: 148
		WrongOperation,
		// Token: 0x04000095 RID: 149
		VersionMismatch,
		// Token: 0x04000096 RID: 150
		CRCMismatch,
		// Token: 0x04000097 RID: 151
		DNSFailure,
		// Token: 0x04000098 RID: 152
		UsageError
	}
}
