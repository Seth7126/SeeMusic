using System;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000057 RID: 87
	[Serializable]
	public struct MarkToMarkAdjustmentRecord
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00008138 File Offset: 0x00006338
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00008150 File Offset: 0x00006350
		public uint baseMarkGlyphID
		{
			get
			{
				return this.m_BaseMarkGlyphID;
			}
			set
			{
				this.m_BaseMarkGlyphID = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000815C File Offset: 0x0000635C
		// (set) Token: 0x0600020B RID: 523 RVA: 0x00008174 File Offset: 0x00006374
		public GlyphAnchorPoint baseMarkGlyphAnchorPoint
		{
			get
			{
				return this.m_BaseMarkGlyphAnchorPoint;
			}
			set
			{
				this.m_BaseMarkGlyphAnchorPoint = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00008180 File Offset: 0x00006380
		// (set) Token: 0x0600020D RID: 525 RVA: 0x00008198 File Offset: 0x00006398
		public uint combiningMarkGlyphID
		{
			get
			{
				return this.m_CombiningMarkGlyphID;
			}
			set
			{
				this.m_CombiningMarkGlyphID = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600020E RID: 526 RVA: 0x000081A4 File Offset: 0x000063A4
		// (set) Token: 0x0600020F RID: 527 RVA: 0x000081BC File Offset: 0x000063BC
		public MarkPositionAdjustment combiningMarkPositionAdjustment
		{
			get
			{
				return this.m_CombiningMarkPositionAdjustment;
			}
			set
			{
				this.m_CombiningMarkPositionAdjustment = value;
			}
		}

		// Token: 0x04000152 RID: 338
		public uint m_BaseMarkGlyphID;

		// Token: 0x04000153 RID: 339
		public GlyphAnchorPoint m_BaseMarkGlyphAnchorPoint;

		// Token: 0x04000154 RID: 340
		public uint m_CombiningMarkGlyphID;

		// Token: 0x04000155 RID: 341
		public MarkPositionAdjustment m_CombiningMarkPositionAdjustment;
	}
}
