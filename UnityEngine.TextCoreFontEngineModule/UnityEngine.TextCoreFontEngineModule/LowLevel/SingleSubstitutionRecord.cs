using System;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000059 RID: 89
	[Serializable]
	public struct SingleSubstitutionRecord
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000210 RID: 528 RVA: 0x000081C8 File Offset: 0x000063C8
		// (set) Token: 0x06000211 RID: 529 RVA: 0x000081E0 File Offset: 0x000063E0
		public uint targetGlyphID
		{
			get
			{
				return this.m_TargetGlyphID;
			}
			set
			{
				this.m_TargetGlyphID = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000212 RID: 530 RVA: 0x000081EC File Offset: 0x000063EC
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00008204 File Offset: 0x00006404
		public uint substituteGlyphID
		{
			get
			{
				return this.m_SubstituteGlyphID;
			}
			set
			{
				this.m_SubstituteGlyphID = value;
			}
		}

		// Token: 0x04000159 RID: 345
		public uint m_TargetGlyphID;

		// Token: 0x0400015A RID: 346
		public uint m_SubstituteGlyphID;
	}
}
