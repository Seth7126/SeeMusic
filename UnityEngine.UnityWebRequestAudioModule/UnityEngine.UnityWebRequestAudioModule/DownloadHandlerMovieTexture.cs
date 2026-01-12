using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Networking
{
	// Token: 0x02000008 RID: 8
	public sealed class DownloadHandlerMovieTexture : DownloadHandler
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002628 File Offset: 0x00000828
		public override Il2CppStructArray<byte> GetData()
		{
			DownloadHandlerMovieTexture.FeatureRemoved();
			return null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002641 File Offset: 0x00000841
		public override string GetText()
		{
			throw new NotSupportedException("String access is not supported for movies");
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002650 File Offset: 0x00000850
		public MovieTexture movieTexture
		{
			get
			{
				DownloadHandlerMovieTexture.FeatureRemoved();
				return null;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000266C File Offset: 0x0000086C
		public static MovieTexture GetContent(UnityWebRequest uwr)
		{
			DownloadHandlerMovieTexture.FeatureRemoved();
			return null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002685 File Offset: 0x00000885
		public static void FeatureRemoved()
		{
			throw new Exception("Movie texture has been removed, use VideoPlayer instead");
		}
	}
}
