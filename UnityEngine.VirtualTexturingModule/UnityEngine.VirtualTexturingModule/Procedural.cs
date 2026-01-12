using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.VirtualTexturing
{
	// Token: 0x02000021 RID: 33
	public static class Procedural
	{
		// Token: 0x0600005A RID: 90 RVA: 0x000024F4 File Offset: 0x000006F4
		public static void SetCPUCacheSize(int sizeInMegabytes)
		{
			Procedural.SetCPUCacheSizeDelegateField(sizeInMegabytes);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002542 File Offset: 0x00000742
		public static int GetCPUCacheSize()
		{
			return Procedural.GetCPUCacheSizeDelegateField();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000254E File Offset: 0x0000074E
		public static void SetGPUCacheSettings(Il2CppStructArray<GPUCacheSetting> cacheSettings)
		{
			Procedural.SetGPUCacheSettingsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(cacheSettings));
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002564 File Offset: 0x00000764
		public static Il2CppStructArray<GPUCacheSetting> GetGPUCacheSettings()
		{
			IntPtr intPtr = Procedural.GetGPUCacheSettingsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GPUCacheSetting>>(intPtr2) : null;
		}

		// Token: 0x0400001E RID: 30
		private static readonly Procedural.SetCPUCacheSizeDelegate SetCPUCacheSizeDelegateField = IL2CPP.ResolveICall<Procedural.SetCPUCacheSizeDelegate>("UnityEngine.Rendering.VirtualTexturing.Procedural::SetCPUCacheSize");

		// Token: 0x0400001F RID: 31
		private static readonly Procedural.GetCPUCacheSizeDelegate GetCPUCacheSizeDelegateField = IL2CPP.ResolveICall<Procedural.GetCPUCacheSizeDelegate>("UnityEngine.Rendering.VirtualTexturing.Procedural::GetCPUCacheSize");

		// Token: 0x04000020 RID: 32
		private static readonly Procedural.SetGPUCacheSettingsDelegate SetGPUCacheSettingsDelegateField = IL2CPP.ResolveICall<Procedural.SetGPUCacheSettingsDelegate>("UnityEngine.Rendering.VirtualTexturing.Procedural::SetGPUCacheSettings");

		// Token: 0x04000021 RID: 33
		private static readonly Procedural.GetGPUCacheSettingsDelegate GetGPUCacheSettingsDelegateField = IL2CPP.ResolveICall<Procedural.GetGPUCacheSettingsDelegate>("UnityEngine.Rendering.VirtualTexturing.Procedural::GetGPUCacheSettings");

		// Token: 0x02000022 RID: 34
		public static class Binding
		{
		}

		// Token: 0x02000023 RID: 35
		public struct GPUTextureStackRequestLayerParameters
		{
		}

		// Token: 0x02000024 RID: 36
		public struct GPUTextureStackRequestParameters
		{
		}

		// Token: 0x02000025 RID: 37
		public struct CPUTextureStackRequestParameters
		{
		}

		// Token: 0x02000026 RID: 38
		public enum ProceduralTextureStackRequestStatus
		{
			// Token: 0x04000023 RID: 35
			StatusFree = 65535,
			// Token: 0x04000024 RID: 36
			StatusRequested,
			// Token: 0x04000025 RID: 37
			StatusProcessing,
			// Token: 0x04000026 RID: 38
			StatusComplete,
			// Token: 0x04000027 RID: 39
			StatusDropped
		}

		// Token: 0x02000027 RID: 39
		public enum RequestStatus
		{
			// Token: 0x04000029 RID: 41
			Dropped = 65539,
			// Token: 0x0400002A RID: 42
			Generated = 65538
		}

		// Token: 0x02000028 RID: 40
		public sealed class GPUTextureStack : Procedural.TextureStackBase<Procedural.GPUTextureStackRequestParameters>
		{
		}

		// Token: 0x02000029 RID: 41
		public sealed class CPUTextureStack : Procedural.TextureStackBase<Procedural.CPUTextureStackRequestParameters>
		{
		}

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000060 RID: 96
		private delegate void SetCPUCacheSizeDelegate(int sizeInMegabytes);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x06000062 RID: 98
		private delegate int GetCPUCacheSizeDelegate();

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000064 RID: 100
		private delegate void SetGPUCacheSettingsDelegate(IntPtr cacheSettings);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x06000066 RID: 102
		private delegate IntPtr GetGPUCacheSettingsDelegate();
	}
}
