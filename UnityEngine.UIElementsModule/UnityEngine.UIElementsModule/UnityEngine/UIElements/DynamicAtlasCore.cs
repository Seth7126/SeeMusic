using System;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020003AD RID: 941
	public class DynamicAtlasCore
	{
		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06003125 RID: 12581 RVA: 0x00003789 File Offset: 0x00001989
		public int maxImageSize
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06003126 RID: 12582 RVA: 0x00003789 File Offset: 0x00001989
		public RenderTextureFormat format
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06003127 RID: 12583 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06003128 RID: 12584 RVA: 0x00003789 File Offset: 0x00001989
		public RenderTexture atlas
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x0600312A RID: 12586 RVA: 0x00003789 File Offset: 0x00001989
		public bool disposed
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x000E634D File Offset: 0x000E454D
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x00003789 File Offset: 0x00001989
		public virtual void Dispose(bool disposing)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x000E635F File Offset: 0x000E455F
		public static void LogDisposeError()
		{
			Debug.LogError("An attempt to use a disposed atlas manager has been detected.");
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x000E6370 File Offset: 0x000E4570
		public bool IsReleased()
		{
			return this.atlas != null && !this.atlas.IsCreated();
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x00003789 File Offset: 0x00001989
		public void UpdateTexture(Texture2D image)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x00003789 File Offset: 0x00001989
		public bool AllocateRect(int width, int height, out RectInt uvs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x00003789 File Offset: 0x00001989
		public void EnqueueBlit(Texture image, RectInt srcRect, int x, int y, bool addBorder, Color tint)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x00003789 File Offset: 0x00001989
		public void Commit()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003133 RID: 12595 RVA: 0x00003789 File Offset: 0x00001989
		public void UpdateAtlasTexture()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x00003789 File Offset: 0x00001989
		public RenderTexture CreateAtlasTexture()
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
