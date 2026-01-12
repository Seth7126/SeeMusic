using System;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000085 RID: 133
	public sealed class GUITexture
	{
		// Token: 0x0600072A RID: 1834 RVA: 0x00020402 File Offset: 0x0001E602
		public static void FeatureRemoved()
		{
			throw new Exception("GUITexture has been removed from Unity. Use UI.Image instead.");
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00020410 File Offset: 0x0001E610
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x0002043C File Offset: 0x0001E63C
		public Color color
		{
			get
			{
				GUITexture.FeatureRemoved();
				return new Color(0f, 0f, 0f);
			}
			set
			{
				GUITexture.FeatureRemoved();
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00020448 File Offset: 0x0001E648
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x0002043C File Offset: 0x0001E63C
		public Texture texture
		{
			get
			{
				GUITexture.FeatureRemoved();
				return null;
			}
			set
			{
				GUITexture.FeatureRemoved();
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00020464 File Offset: 0x0001E664
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x0002043C File Offset: 0x0001E63C
		public Rect pixelInset
		{
			get
			{
				GUITexture.FeatureRemoved();
				return default(Rect);
			}
			set
			{
				GUITexture.FeatureRemoved();
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00020488 File Offset: 0x0001E688
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x0002043C File Offset: 0x0001E63C
		public RectOffset border
		{
			get
			{
				GUITexture.FeatureRemoved();
				return null;
			}
			set
			{
				GUITexture.FeatureRemoved();
			}
		}
	}
}
