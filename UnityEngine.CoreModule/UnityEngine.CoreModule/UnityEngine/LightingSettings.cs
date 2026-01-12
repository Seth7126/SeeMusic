using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001B0 RID: 432
	public sealed class LightingSettings : Object
	{
		// Token: 0x06000867 RID: 2151 RVA: 0x0001B8F8 File Offset: 0x00019AF8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LightingSettingsDontStripMe()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightingSettings.NativeMethodInfoPtr_LightingSettingsDontStripMe_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0001B93C File Offset: 0x00019B3C
		// Note: this type is marked as 'beforefieldinit'.
		static LightingSettings()
		{
			Il2CppClassPointerStore<LightingSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "LightingSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightingSettings>.NativeClassPtr);
			LightingSettings.NativeMethodInfoPtr_LightingSettingsDontStripMe_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightingSettings>.NativeClassPtr, 100663909);
			LightingSettings.Internal_CreateDelegateField = IL2CPP.ResolveICall<LightingSettings.Internal_CreateDelegate>("UnityEngine.LightingSettings::Internal_Create");
			LightingSettings.get_bakedGIDelegateField = IL2CPP.ResolveICall<LightingSettings.get_bakedGIDelegate>("UnityEngine.LightingSettings::get_bakedGI");
			LightingSettings.set_bakedGIDelegateField = IL2CPP.ResolveICall<LightingSettings.set_bakedGIDelegate>("UnityEngine.LightingSettings::set_bakedGI");
			LightingSettings.get_realtimeGIDelegateField = IL2CPP.ResolveICall<LightingSettings.get_realtimeGIDelegate>("UnityEngine.LightingSettings::get_realtimeGI");
			LightingSettings.set_realtimeGIDelegateField = IL2CPP.ResolveICall<LightingSettings.set_realtimeGIDelegate>("UnityEngine.LightingSettings::set_realtimeGI");
			LightingSettings.get_realtimeEnvironmentLightingDelegateField = IL2CPP.ResolveICall<LightingSettings.get_realtimeEnvironmentLightingDelegate>("UnityEngine.LightingSettings::get_realtimeEnvironmentLighting");
			LightingSettings.set_realtimeEnvironmentLightingDelegateField = IL2CPP.ResolveICall<LightingSettings.set_realtimeEnvironmentLightingDelegate>("UnityEngine.LightingSettings::set_realtimeEnvironmentLighting");
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public LightingSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0001B9F2 File Offset: 0x00019BF2
		public static void Internal_Create(LightingSettings self)
		{
			LightingSettings.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0001BA07 File Offset: 0x00019C07
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x0001BA19 File Offset: 0x00019C19
		public bool bakedGI
		{
			get
			{
				return LightingSettings.get_bakedGIDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightingSettings.set_bakedGIDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0001BA2F File Offset: 0x00019C2F
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x0001BA41 File Offset: 0x00019C41
		public bool realtimeGI
		{
			get
			{
				return LightingSettings.get_realtimeGIDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightingSettings.set_realtimeGIDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0001BA57 File Offset: 0x00019C57
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x0001BA69 File Offset: 0x00019C69
		public bool realtimeEnvironmentLighting
		{
			get
			{
				return LightingSettings.get_realtimeEnvironmentLightingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightingSettings.set_realtimeEnvironmentLightingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x04000575 RID: 1397
		private static readonly IntPtr NativeMethodInfoPtr_LightingSettingsDontStripMe_Internal_Void_0;

		// Token: 0x04000576 RID: 1398
		private static readonly LightingSettings.Internal_CreateDelegate Internal_CreateDelegateField;

		// Token: 0x04000577 RID: 1399
		private static readonly LightingSettings.get_bakedGIDelegate get_bakedGIDelegateField;

		// Token: 0x04000578 RID: 1400
		private static readonly LightingSettings.set_bakedGIDelegate set_bakedGIDelegateField;

		// Token: 0x04000579 RID: 1401
		private static readonly LightingSettings.get_realtimeGIDelegate get_realtimeGIDelegateField;

		// Token: 0x0400057A RID: 1402
		private static readonly LightingSettings.set_realtimeGIDelegate set_realtimeGIDelegateField;

		// Token: 0x0400057B RID: 1403
		private static readonly LightingSettings.get_realtimeEnvironmentLightingDelegate get_realtimeEnvironmentLightingDelegateField;

		// Token: 0x0400057C RID: 1404
		private static readonly LightingSettings.set_realtimeEnvironmentLightingDelegate set_realtimeEnvironmentLightingDelegateField;

		// Token: 0x020001B1 RID: 433
		// (Invoke) Token: 0x06000872 RID: 2162
		private delegate void Internal_CreateDelegate(IntPtr self);

		// Token: 0x020001B2 RID: 434
		// (Invoke) Token: 0x06000874 RID: 2164
		private delegate bool get_bakedGIDelegate(IntPtr @this);

		// Token: 0x020001B3 RID: 435
		// (Invoke) Token: 0x06000876 RID: 2166
		private delegate void set_bakedGIDelegate(IntPtr @this, bool value);

		// Token: 0x020001B4 RID: 436
		// (Invoke) Token: 0x06000878 RID: 2168
		private delegate bool get_realtimeGIDelegate(IntPtr @this);

		// Token: 0x020001B5 RID: 437
		// (Invoke) Token: 0x0600087A RID: 2170
		private delegate void set_realtimeGIDelegate(IntPtr @this, bool value);

		// Token: 0x020001B6 RID: 438
		// (Invoke) Token: 0x0600087C RID: 2172
		private delegate bool get_realtimeEnvironmentLightingDelegate(IntPtr @this);

		// Token: 0x020001B7 RID: 439
		// (Invoke) Token: 0x0600087E RID: 2174
		private delegate void set_realtimeEnvironmentLightingDelegate(IntPtr @this, bool value);
	}
}
