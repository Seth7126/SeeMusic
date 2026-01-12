using System;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200003B RID: 59
	public struct CharacterInfo
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00005200 File Offset: 0x00003400
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00005220 File Offset: 0x00003420
		public int advance
		{
			get
			{
				return (int)Math.Round((double)this.width, 1);
			}
			set
			{
				this.width = (float)value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000522C File Offset: 0x0000342C
		// (set) Token: 0x06000117 RID: 279 RVA: 0x0000524A File Offset: 0x0000344A
		public int glyphWidth
		{
			get
			{
				return (int)this.vert.width;
			}
			set
			{
				this.vert.width = (float)value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0000525C File Offset: 0x0000345C
		// (set) Token: 0x06000119 RID: 281 RVA: 0x0000527C File Offset: 0x0000347C
		public int glyphHeight
		{
			get
			{
				return (int)(-(int)this.vert.height);
			}
			set
			{
				float height = this.vert.height;
				this.vert.height = (float)(-(float)value);
				this.vert.y = this.vert.y + (height - this.vert.height);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000052C8 File Offset: 0x000034C8
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000052E6 File Offset: 0x000034E6
		public int bearing
		{
			get
			{
				return (int)this.vert.x;
			}
			set
			{
				this.vert.x = (float)value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000052F8 File Offset: 0x000034F8
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00005322 File Offset: 0x00003522
		public int minY
		{
			get
			{
				return (int)(this.vert.y + this.vert.height);
			}
			set
			{
				this.vert.height = (float)value - this.vert.y;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00005340 File Offset: 0x00003540
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00005360 File Offset: 0x00003560
		public int maxY
		{
			get
			{
				return (int)this.vert.y;
			}
			set
			{
				float y = this.vert.y;
				this.vert.y = (float)value;
				this.vert.height = this.vert.height + (y - this.vert.y);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000053A8 File Offset: 0x000035A8
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000053C8 File Offset: 0x000035C8
		public int minX
		{
			get
			{
				return (int)this.vert.x;
			}
			set
			{
				float x = this.vert.x;
				this.vert.x = (float)value;
				this.vert.width = this.vert.width + (x - this.vert.x);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00005410 File Offset: 0x00003610
		// (set) Token: 0x06000123 RID: 291 RVA: 0x0000543A File Offset: 0x0000363A
		public int maxX
		{
			get
			{
				return (int)(this.vert.x + this.vert.width);
			}
			set
			{
				this.vert.width = (float)value - this.vert.x;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00005458 File Offset: 0x00003658
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00005488 File Offset: 0x00003688
		public Vector2 uvBottomLeftUnFlipped
		{
			get
			{
				return new Vector2(this.uv.x, this.uv.y);
			}
			set
			{
				Vector2 uvTopRightUnFlipped = this.uvTopRightUnFlipped;
				this.uv.x = value.x;
				this.uv.y = value.y;
				this.uv.width = uvTopRightUnFlipped.x - this.uv.x;
				this.uv.height = uvTopRightUnFlipped.y - this.uv.y;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00005500 File Offset: 0x00003700
		// (set) Token: 0x06000127 RID: 295 RVA: 0x0000553C File Offset: 0x0000373C
		public Vector2 uvBottomRightUnFlipped
		{
			get
			{
				return new Vector2(this.uv.x + this.uv.width, this.uv.y);
			}
			set
			{
				Vector2 uvTopRightUnFlipped = this.uvTopRightUnFlipped;
				this.uv.width = value.x - this.uv.x;
				this.uv.y = value.y;
				this.uv.height = uvTopRightUnFlipped.y - this.uv.y;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000128 RID: 296 RVA: 0x000055A0 File Offset: 0x000037A0
		// (set) Token: 0x06000129 RID: 297 RVA: 0x000055E5 File Offset: 0x000037E5
		public Vector2 uvTopRightUnFlipped
		{
			get
			{
				return new Vector2(this.uv.x + this.uv.width, this.uv.y + this.uv.height);
			}
			set
			{
				this.uv.width = value.x - this.uv.x;
				this.uv.height = value.y - this.uv.y;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00005624 File Offset: 0x00003824
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00005660 File Offset: 0x00003860
		public Vector2 uvTopLeftUnFlipped
		{
			get
			{
				return new Vector2(this.uv.x, this.uv.y + this.uv.height);
			}
			set
			{
				Vector2 uvTopRightUnFlipped = this.uvTopRightUnFlipped;
				this.uv.x = value.x;
				this.uv.height = value.y - this.uv.y;
				this.uv.width = uvTopRightUnFlipped.x - this.uv.x;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600012C RID: 300 RVA: 0x000056C4 File Offset: 0x000038C4
		// (set) Token: 0x0600012D RID: 301 RVA: 0x000056DC File Offset: 0x000038DC
		public Vector2 uvBottomLeft
		{
			get
			{
				return this.uvBottomLeftUnFlipped;
			}
			set
			{
				this.uvBottomLeftUnFlipped = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000056E8 File Offset: 0x000038E8
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00005710 File Offset: 0x00003910
		public Vector2 uvBottomRight
		{
			get
			{
				return this.flipped ? this.uvTopLeftUnFlipped : this.uvBottomRightUnFlipped;
			}
			set
			{
				bool flag = this.flipped;
				if (flag)
				{
					this.uvTopLeftUnFlipped = value;
				}
				else
				{
					this.uvBottomRightUnFlipped = value;
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000573C File Offset: 0x0000393C
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00005754 File Offset: 0x00003954
		public Vector2 uvTopRight
		{
			get
			{
				return this.uvTopRightUnFlipped;
			}
			set
			{
				this.uvTopRightUnFlipped = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00005760 File Offset: 0x00003960
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00005788 File Offset: 0x00003988
		public Vector2 uvTopLeft
		{
			get
			{
				return this.flipped ? this.uvBottomRightUnFlipped : this.uvTopLeftUnFlipped;
			}
			set
			{
				bool flag = this.flipped;
				if (flag)
				{
					this.uvBottomRightUnFlipped = value;
				}
				else
				{
					this.uvTopLeftUnFlipped = value;
				}
			}
		}

		// Token: 0x040000B6 RID: 182
		public int index;

		// Token: 0x040000B7 RID: 183
		public Rect uv;

		// Token: 0x040000B8 RID: 184
		public Rect vert;

		// Token: 0x040000B9 RID: 185
		public float width;

		// Token: 0x040000BA RID: 186
		public int size;

		// Token: 0x040000BB RID: 187
		public FontStyle style;

		// Token: 0x040000BC RID: 188
		public bool flipped;
	}
}
