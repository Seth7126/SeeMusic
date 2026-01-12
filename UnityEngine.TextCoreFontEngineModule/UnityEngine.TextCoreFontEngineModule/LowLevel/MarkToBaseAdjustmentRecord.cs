using System;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public struct MarkToBaseAdjustmentRecord
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000200 RID: 512 RVA: 0x000080A8 File Offset: 0x000062A8
		// (set) Token: 0x06000201 RID: 513 RVA: 0x000080C0 File Offset: 0x000062C0
		public uint baseGlyphID
		{
			get
			{
				return this.m_BaseGlyphID;
			}
			set
			{
				this.m_BaseGlyphID = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000202 RID: 514 RVA: 0x000080CC File Offset: 0x000062CC
		// (set) Token: 0x06000203 RID: 515 RVA: 0x000080E4 File Offset: 0x000062E4
		public GlyphAnchorPoint baseGlyphAnchorPoint
		{
			get
			{
				return this.m_BaseGlyphAnchorPoint;
			}
			set
			{
				this.m_BaseGlyphAnchorPoint = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000204 RID: 516 RVA: 0x000080F0 File Offset: 0x000062F0
		// (set) Token: 0x06000205 RID: 517 RVA: 0x00008108 File Offset: 0x00006308
		public uint markGlyphID
		{
			get
			{
				return this.m_MarkGlyphID;
			}
			set
			{
				this.m_MarkGlyphID = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00008114 File Offset: 0x00006314
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000812C File Offset: 0x0000632C
		public MarkPositionAdjustment markPositionAdjustment
		{
			get
			{
				return this.m_MarkPositionAdjustment;
			}
			set
			{
				this.m_MarkPositionAdjustment = value;
			}
		}

		// Token: 0x0400014E RID: 334
		public uint m_BaseGlyphID;

		// Token: 0x0400014F RID: 335
		public GlyphAnchorPoint m_BaseGlyphAnchorPoint;

		// Token: 0x04000150 RID: 336
		public uint m_MarkGlyphID;

		// Token: 0x04000151 RID: 337
		public MarkPositionAdjustment m_MarkPositionAdjustment;
	}
}
