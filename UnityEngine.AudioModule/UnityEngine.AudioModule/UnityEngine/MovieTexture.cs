using System;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000FC RID: 252
	public sealed class MovieTexture : Texture
	{
		// Token: 0x060003BF RID: 959 RVA: 0x00009097 File Offset: 0x00007297
		public static void FeatureRemoved()
		{
			throw new Exception("MovieTexture has been removed from Unity. Use VideoPlayer instead.");
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000090A4 File Offset: 0x000072A4
		public void Play()
		{
			MovieTexture.FeatureRemoved();
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000090A4 File Offset: 0x000072A4
		public void Stop()
		{
			MovieTexture.FeatureRemoved();
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000090A4 File Offset: 0x000072A4
		public void Pause()
		{
			MovieTexture.FeatureRemoved();
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000090B0 File Offset: 0x000072B0
		public AudioClip audioClip
		{
			get
			{
				MovieTexture.FeatureRemoved();
				return null;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x000090CC File Offset: 0x000072CC
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x000090A4 File Offset: 0x000072A4
		public bool loop
		{
			get
			{
				MovieTexture.FeatureRemoved();
				return false;
			}
			set
			{
				MovieTexture.FeatureRemoved();
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x000090E8 File Offset: 0x000072E8
		public bool isPlaying
		{
			get
			{
				MovieTexture.FeatureRemoved();
				return false;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00009104 File Offset: 0x00007304
		public bool isReadyToPlay
		{
			get
			{
				MovieTexture.FeatureRemoved();
				return false;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00009120 File Offset: 0x00007320
		public float duration
		{
			get
			{
				MovieTexture.FeatureRemoved();
				return 1f;
			}
		}
	}
}
