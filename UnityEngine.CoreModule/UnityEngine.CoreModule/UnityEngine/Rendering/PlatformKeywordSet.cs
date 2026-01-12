using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C71 RID: 3185
	public struct PlatformKeywordSet
	{
		// Token: 0x06003C8B RID: 15499 RVA: 0x000B50C4 File Offset: 0x000B32C4
		public ulong ComputeKeywordMask(BuiltinShaderDefine define)
		{
			return (ulong)(1L << (int)((define % (BuiltinShaderDefine)64) & BuiltinShaderDefine.SHADER_API_GLES30));
		}

		// Token: 0x06003C8C RID: 15500 RVA: 0x000B50E0 File Offset: 0x000B32E0
		public bool IsEnabled(BuiltinShaderDefine define)
		{
			return (this.m_Bits & this.ComputeKeywordMask(define)) > 0UL;
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x000B5104 File Offset: 0x000B3304
		public void Enable(BuiltinShaderDefine define)
		{
			this.m_Bits |= this.ComputeKeywordMask(define);
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x000B511B File Offset: 0x000B331B
		public void Disable(BuiltinShaderDefine define)
		{
			this.m_Bits &= ~this.ComputeKeywordMask(define);
		}

		// Token: 0x0400274D RID: 10061
		public const int k_SizeInBits = 64;

		// Token: 0x0400274E RID: 10062
		public ulong m_Bits;
	}
}
