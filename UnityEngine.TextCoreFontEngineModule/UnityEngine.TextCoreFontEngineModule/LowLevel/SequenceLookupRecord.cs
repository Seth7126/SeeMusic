using System;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x0200005A RID: 90
	[Serializable]
	public struct SequenceLookupRecord
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00008210 File Offset: 0x00006410
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00008228 File Offset: 0x00006428
		public uint glyphSequenceIndex
		{
			get
			{
				return this.m_GlyphSequenceIndex;
			}
			set
			{
				this.m_GlyphSequenceIndex = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00008234 File Offset: 0x00006434
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000824C File Offset: 0x0000644C
		public uint lookupListIndex
		{
			get
			{
				return this.m_LookupListIndex;
			}
			set
			{
				this.m_LookupListIndex = value;
			}
		}

		// Token: 0x0400015B RID: 347
		public uint m_GlyphSequenceIndex;

		// Token: 0x0400015C RID: 348
		public uint m_LookupListIndex;
	}
}
