using System;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x02000C3D RID: 3133
	public struct CameraParameters
	{
		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06003C45 RID: 15429 RVA: 0x000B4DA8 File Offset: 0x000B2FA8
		// (set) Token: 0x06003C46 RID: 15430 RVA: 0x000B4DC0 File Offset: 0x000B2FC0
		public float hologramOpacity
		{
			get
			{
				return this.m_HologramOpacity;
			}
			set
			{
				this.m_HologramOpacity = value;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06003C47 RID: 15431 RVA: 0x000B4DCC File Offset: 0x000B2FCC
		// (set) Token: 0x06003C48 RID: 15432 RVA: 0x000B4DE4 File Offset: 0x000B2FE4
		public float frameRate
		{
			get
			{
				return this.m_FrameRate;
			}
			set
			{
				this.m_FrameRate = value;
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06003C49 RID: 15433 RVA: 0x000B4DF0 File Offset: 0x000B2FF0
		// (set) Token: 0x06003C4A RID: 15434 RVA: 0x000B4E08 File Offset: 0x000B3008
		public int cameraResolutionWidth
		{
			get
			{
				return this.m_CameraResolutionWidth;
			}
			set
			{
				this.m_CameraResolutionWidth = value;
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06003C4B RID: 15435 RVA: 0x000B4E14 File Offset: 0x000B3014
		// (set) Token: 0x06003C4C RID: 15436 RVA: 0x000B4E2C File Offset: 0x000B302C
		public int cameraResolutionHeight
		{
			get
			{
				return this.m_CameraResolutionHeight;
			}
			set
			{
				this.m_CameraResolutionHeight = value;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06003C4D RID: 15437 RVA: 0x000B4E38 File Offset: 0x000B3038
		// (set) Token: 0x06003C4E RID: 15438 RVA: 0x000B4E50 File Offset: 0x000B3050
		public CapturePixelFormat pixelFormat
		{
			get
			{
				return this.m_PixelFormat;
			}
			set
			{
				this.m_PixelFormat = value;
			}
		}

		// Token: 0x04002686 RID: 9862
		public float m_HologramOpacity;

		// Token: 0x04002687 RID: 9863
		public float m_FrameRate;

		// Token: 0x04002688 RID: 9864
		public int m_CameraResolutionWidth;

		// Token: 0x04002689 RID: 9865
		public int m_CameraResolutionHeight;

		// Token: 0x0400268A RID: 9866
		public CapturePixelFormat m_PixelFormat;

		// Token: 0x02000C3E RID: 3134
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
