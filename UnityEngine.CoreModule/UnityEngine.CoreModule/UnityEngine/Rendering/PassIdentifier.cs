using System;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C72 RID: 3186
	public struct PassIdentifier
	{
		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06003C8F RID: 15503 RVA: 0x000B5134 File Offset: 0x000B3334
		public uint SubshaderIndex
		{
			get
			{
				return this.m_SubShaderIndex;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06003C90 RID: 15504 RVA: 0x000B514C File Offset: 0x000B334C
		public uint PassIndex
		{
			get
			{
				return this.m_PassIndex;
			}
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x000B5164 File Offset: 0x000B3364
		public override bool Equals(Object o)
		{
			bool flag;
			if (o is PassIdentifier)
			{
				PassIdentifier passIdentifier = (PassIdentifier)o;
				flag = this.Equals(passIdentifier);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06003C92 RID: 15506 RVA: 0x000B5190 File Offset: 0x000B3390
		public bool Equals(PassIdentifier rhs)
		{
			return this.m_SubShaderIndex == rhs.m_SubShaderIndex && this.m_PassIndex == rhs.m_PassIndex;
		}

		// Token: 0x06003C93 RID: 15507 RVA: 0x000B51C4 File Offset: 0x000B33C4
		public static bool operator ==(PassIdentifier lhs, PassIdentifier rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x06003C94 RID: 15508 RVA: 0x000B51E0 File Offset: 0x000B33E0
		public static bool operator !=(PassIdentifier lhs, PassIdentifier rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06003C95 RID: 15509 RVA: 0x000B51FC File Offset: 0x000B33FC
		public override int GetHashCode()
		{
			return this.m_SubShaderIndex.GetHashCode() ^ this.m_PassIndex.GetHashCode();
		}

		// Token: 0x0400274F RID: 10063
		public readonly uint m_SubShaderIndex;

		// Token: 0x04002750 RID: 10064
		public readonly uint m_PassIndex;
	}
}
