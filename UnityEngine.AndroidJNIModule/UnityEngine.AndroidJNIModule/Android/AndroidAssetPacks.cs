using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Android
{
	// Token: 0x02000061 RID: 97
	public static class AndroidAssetPacks
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000DA40 File Offset: 0x0000BC40
		public static bool coreUnityAssetPacksDownloaded
		{
			get
			{
				return AndroidAssetPacks.CoreUnityAssetPacksDownloaded();
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000DA58 File Offset: 0x0000BC58
		public static string dataPackName
		{
			get
			{
				return AndroidAssetPacks.GetDataPackName();
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000DA70 File Offset: 0x0000BC70
		public static string streamingAssetsPackName
		{
			get
			{
				return AndroidAssetPacks.GetStreamingAssetsPackName();
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000DA87 File Offset: 0x0000BC87
		public static bool CoreUnityAssetPacksDownloaded()
		{
			return AndroidAssetPacks.CoreUnityAssetPacksDownloadedDelegateField();
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000DAA4 File Offset: 0x0000BCA4
		public static Il2CppStringArray GetCoreUnityAssetPackNames()
		{
			return new Il2CppReferenceArray<string>(0L);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000DAC0 File Offset: 0x0000BCC0
		public static GetAssetPackStateAsyncOperation GetAssetPackStateAsync(Il2CppStringArray assetPackNames)
		{
			return null;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000DA32 File Offset: 0x0000BC32
		public static void DownloadAssetPackAsync(Il2CppStringArray assetPackNames, Action<AndroidAssetPackInfo> callback)
		{
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000DAD4 File Offset: 0x0000BCD4
		public static DownloadAssetPackAsyncOperation DownloadAssetPackAsync(Il2CppStringArray assetPackNames)
		{
			return null;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000DA32 File Offset: 0x0000BC32
		public static void RequestToUseMobileDataAsync(Action<AndroidAssetPackUseMobileDataRequestResult> callback)
		{
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000DAE8 File Offset: 0x0000BCE8
		public static RequestToUseMobileDataAsyncOperation RequestToUseMobileDataAsync()
		{
			return null;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		public static string GetAssetPackPath(string assetPackName)
		{
			return "";
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000DA32 File Offset: 0x0000BC32
		public static void CancelAssetPackDownload(Il2CppStringArray assetPackNames)
		{
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000DA32 File Offset: 0x0000BC32
		public static void RemoveAssetPack(string assetPackName)
		{
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000DB14 File Offset: 0x0000BD14
		public static string GetDataPackName()
		{
			return "UnityDataAssetPack";
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000DB2C File Offset: 0x0000BD2C
		public static string GetStreamingAssetsPackName()
		{
			return "UnityStreamingAssetsPack";
		}

		// Token: 0x040001C6 RID: 454
		private static readonly AndroidAssetPacks.CoreUnityAssetPacksDownloadedDelegate CoreUnityAssetPacksDownloadedDelegateField = IL2CPP.ResolveICall<AndroidAssetPacks.CoreUnityAssetPacksDownloadedDelegate>("UnityEngine.Android.AndroidAssetPacks::CoreUnityAssetPacksDownloaded");

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x06000281 RID: 641
		private delegate bool CoreUnityAssetPacksDownloadedDelegate();
	}
}
