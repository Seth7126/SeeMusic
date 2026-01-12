using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.VirtualTexturing
{
	// Token: 0x0200001A RID: 26
	public static class Streaming
	{
		// Token: 0x06000046 RID: 70 RVA: 0x000023D7 File Offset: 0x000005D7
		public static void RequestRegion(Material mat, int stackNameId, Rect r, int mipMap, int numMips)
		{
			Streaming.RequestRegion_Injected(mat, stackNameId, ref r, mipMap, numMips);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000023E5 File Offset: 0x000005E5
		public static void GetTextureStackSize(Material mat, int stackNameId, out int width, out int height)
		{
			Streaming.GetTextureStackSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mat), stackNameId, out width, out height);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000246F File Offset: 0x0000066F
		public static void SetCPUCacheSize(int sizeInMegabytes)
		{
			Streaming.SetCPUCacheSizeDelegateField(sizeInMegabytes);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000247F File Offset: 0x0000067F
		public static int GetCPUCacheSize()
		{
			return Streaming.GetCPUCacheSizeDelegateField();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000248B File Offset: 0x0000068B
		public static void SetGPUCacheSettings(Il2CppStructArray<GPUCacheSetting> cacheSettings)
		{
			Streaming.SetGPUCacheSettingsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(cacheSettings));
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000024A0 File Offset: 0x000006A0
		public static Il2CppStructArray<GPUCacheSetting> GetGPUCacheSettings()
		{
			IntPtr intPtr = Streaming.GetGPUCacheSettingsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GPUCacheSetting>>(intPtr2) : null;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000024CF File Offset: 0x000006CF
		public static void RequestRegion_Injected(Material mat, int stackNameId, ref Rect r, int mipMap, int numMips)
		{
			Streaming.RequestRegion_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mat), stackNameId, ref r, mipMap, numMips);
		}

		// Token: 0x04000018 RID: 24
		private static readonly Streaming.GetTextureStackSizeDelegate GetTextureStackSizeDelegateField = IL2CPP.ResolveICall<Streaming.GetTextureStackSizeDelegate>("UnityEngine.Rendering.VirtualTexturing.Streaming::GetTextureStackSize");

		// Token: 0x04000019 RID: 25
		private static readonly Streaming.SetCPUCacheSizeDelegate SetCPUCacheSizeDelegateField = IL2CPP.ResolveICall<Streaming.SetCPUCacheSizeDelegate>("UnityEngine.Rendering.VirtualTexturing.Streaming::SetCPUCacheSize");

		// Token: 0x0400001A RID: 26
		private static readonly Streaming.GetCPUCacheSizeDelegate GetCPUCacheSizeDelegateField = IL2CPP.ResolveICall<Streaming.GetCPUCacheSizeDelegate>("UnityEngine.Rendering.VirtualTexturing.Streaming::GetCPUCacheSize");

		// Token: 0x0400001B RID: 27
		private static readonly Streaming.SetGPUCacheSettingsDelegate SetGPUCacheSettingsDelegateField = IL2CPP.ResolveICall<Streaming.SetGPUCacheSettingsDelegate>("UnityEngine.Rendering.VirtualTexturing.Streaming::SetGPUCacheSettings");

		// Token: 0x0400001C RID: 28
		private static readonly Streaming.GetGPUCacheSettingsDelegate GetGPUCacheSettingsDelegateField = IL2CPP.ResolveICall<Streaming.GetGPUCacheSettingsDelegate>("UnityEngine.Rendering.VirtualTexturing.Streaming::GetGPUCacheSettings");

		// Token: 0x0400001D RID: 29
		private static readonly Streaming.RequestRegion_InjectedDelegate RequestRegion_InjectedDelegateField = IL2CPP.ResolveICall<Streaming.RequestRegion_InjectedDelegate>("UnityEngine.Rendering.VirtualTexturing.Streaming::RequestRegion_Injected");

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600004F RID: 79
		private delegate void GetTextureStackSizeDelegate(IntPtr mat, int stackNameId, [Out] IntPtr width, [Out] IntPtr height);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000051 RID: 81
		private delegate void SetCPUCacheSizeDelegate(int sizeInMegabytes);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000053 RID: 83
		private delegate int GetCPUCacheSizeDelegate();

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000055 RID: 85
		private delegate void SetGPUCacheSettingsDelegate(IntPtr cacheSettings);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x06000057 RID: 87
		private delegate IntPtr GetGPUCacheSettingsDelegate();

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x06000059 RID: 89
		private delegate void RequestRegion_InjectedDelegate(IntPtr mat, int stackNameId, IntPtr r, int mipMap, int numMips);
	}
}
