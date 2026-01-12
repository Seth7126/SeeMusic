using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x020003FC RID: 1020
	[OriginalName("mscorlib.dll", "System.Security.AccessControl", "AceType")]
	public enum AceType : byte
	{
		// Token: 0x04002BB6 RID: 11190
		AccessAllowed,
		// Token: 0x04002BB7 RID: 11191
		AccessDenied,
		// Token: 0x04002BB8 RID: 11192
		SystemAudit,
		// Token: 0x04002BB9 RID: 11193
		SystemAlarm,
		// Token: 0x04002BBA RID: 11194
		AccessAllowedCompound,
		// Token: 0x04002BBB RID: 11195
		AccessAllowedObject,
		// Token: 0x04002BBC RID: 11196
		AccessDeniedObject,
		// Token: 0x04002BBD RID: 11197
		SystemAuditObject,
		// Token: 0x04002BBE RID: 11198
		SystemAlarmObject,
		// Token: 0x04002BBF RID: 11199
		AccessAllowedCallback,
		// Token: 0x04002BC0 RID: 11200
		AccessDeniedCallback,
		// Token: 0x04002BC1 RID: 11201
		AccessAllowedCallbackObject,
		// Token: 0x04002BC2 RID: 11202
		AccessDeniedCallbackObject,
		// Token: 0x04002BC3 RID: 11203
		SystemAuditCallback,
		// Token: 0x04002BC4 RID: 11204
		SystemAlarmCallback,
		// Token: 0x04002BC5 RID: 11205
		SystemAuditCallbackObject,
		// Token: 0x04002BC6 RID: 11206
		SystemAlarmCallbackObject,
		// Token: 0x04002BC7 RID: 11207
		MaxDefinedAceType = 16
	}
}
