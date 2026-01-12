using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Configuration
{
	// Token: 0x02000005 RID: 5
	public static class ConfigurationUtils : Object
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000026FC File Offset: 0x000008FC
		public unsafe static IConfigurationLoader ConfigurationLoader
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184313, XrefRangeEnd = 1184317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationUtils.NativeMethodInfoPtr_get_ConfigurationLoader_Public_Static_get_IConfigurationLoader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IConfigurationLoader>(intPtr3) : null;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002744 File Offset: 0x00000944
		// Note: this type is marked as 'beforefieldinit'.
		static ConfigurationUtils()
		{
			Il2CppClassPointerStore<ConfigurationUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Configuration.dll", "Unity.Services.Core.Configuration", "ConfigurationUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfigurationUtils>.NativeClassPtr);
			ConfigurationUtils.NativeFieldInfoPtr_field_Private_Static_IConfigurationLoader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigurationUtils>.NativeClassPtr, "<ConfigurationLoader>k__BackingField");
			ConfigurationUtils.NativeMethodInfoPtr_get_ConfigurationLoader_Public_Static_get_IConfigurationLoader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationUtils>.NativeClassPtr, 100663309);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002140 File Offset: 0x00000340
		public ConfigurationUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000279C File Offset: 0x0000099C
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000027C7 File Offset: 0x000009C7
		public unsafe static IConfigurationLoader field_Private_Static_IConfigurationLoader_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConfigurationUtils.NativeFieldInfoPtr_field_Private_Static_IConfigurationLoader_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IConfigurationLoader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConfigurationUtils.NativeFieldInfoPtr_field_Private_Static_IConfigurationLoader_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_IConfigurationLoader_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_get_ConfigurationLoader_Public_Static_get_IConfigurationLoader_0;
	}
}
