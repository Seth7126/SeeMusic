using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000218 RID: 536
	public sealed class LightmapSettings : Object
	{
		// Token: 0x06000AF3 RID: 2803 RVA: 0x000233D4 File Offset: 0x000215D4
		// Note: this type is marked as 'beforefieldinit'.
		static LightmapSettings()
		{
			Il2CppClassPointerStore<LightmapSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "LightmapSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightmapSettings>.NativeClassPtr);
			LightmapSettings.get_lightmapsDelegateField = IL2CPP.ResolveICall<LightmapSettings.get_lightmapsDelegate>("UnityEngine.LightmapSettings::get_lightmaps");
			LightmapSettings.set_lightmapsDelegateField = IL2CPP.ResolveICall<LightmapSettings.set_lightmapsDelegate>("UnityEngine.LightmapSettings::set_lightmaps");
			LightmapSettings.get_lightmapsModeDelegateField = IL2CPP.ResolveICall<LightmapSettings.get_lightmapsModeDelegate>("UnityEngine.LightmapSettings::get_lightmapsMode");
			LightmapSettings.set_lightmapsModeDelegateField = IL2CPP.ResolveICall<LightmapSettings.set_lightmapsModeDelegate>("UnityEngine.LightmapSettings::set_lightmapsMode");
			LightmapSettings.get_lightProbesDelegateField = IL2CPP.ResolveICall<LightmapSettings.get_lightProbesDelegate>("UnityEngine.LightmapSettings::get_lightProbes");
			LightmapSettings.set_lightProbesDelegateField = IL2CPP.ResolveICall<LightmapSettings.set_lightProbesDelegate>("UnityEngine.LightmapSettings::set_lightProbes");
			LightmapSettings.ResetDelegateField = IL2CPP.ResolveICall<LightmapSettings.ResetDelegate>("UnityEngine.LightmapSettings::Reset");
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public LightmapSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00023470 File Offset: 0x00021670
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x0000854F File Offset: 0x0000674F
		public static LightmapsModeLegacy lightmapsModeLegacy
		{
			get
			{
				return LightmapsModeLegacy.Single;
			}
			set
			{
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00023484 File Offset: 0x00021684
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x0000854F File Offset: 0x0000674F
		public static ColorSpace bakedColorSpace
		{
			get
			{
				return QualitySettings.desiredColorSpace;
			}
			set
			{
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0002349C File Offset: 0x0002169C
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x000234CB File Offset: 0x000216CB
		public static Il2CppReferenceArray<LightmapData> lightmaps
		{
			get
			{
				IntPtr intPtr = LightmapSettings.get_lightmapsDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LightmapData>>(intPtr2) : null;
			}
			set
			{
				LightmapSettings.set_lightmapsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x000234E0 File Offset: 0x000216E0
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x000234EC File Offset: 0x000216EC
		public static LightmapsMode lightmapsMode
		{
			get
			{
				return LightmapSettings.get_lightmapsModeDelegateField();
			}
			set
			{
				LightmapSettings.set_lightmapsModeDelegateField(value);
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x000234FC File Offset: 0x000216FC
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x0002352B File Offset: 0x0002172B
		public static LightProbes lightProbes
		{
			get
			{
				IntPtr intPtr = LightmapSettings.get_lightProbesDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightProbes>(intPtr2) : null;
			}
			set
			{
				LightmapSettings.set_lightProbesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00023540 File Offset: 0x00021740
		public static void Reset()
		{
			LightmapSettings.ResetDelegateField();
		}

		// Token: 0x04000677 RID: 1655
		private static readonly LightmapSettings.get_lightmapsDelegate get_lightmapsDelegateField;

		// Token: 0x04000678 RID: 1656
		private static readonly LightmapSettings.set_lightmapsDelegate set_lightmapsDelegateField;

		// Token: 0x04000679 RID: 1657
		private static readonly LightmapSettings.get_lightmapsModeDelegate get_lightmapsModeDelegateField;

		// Token: 0x0400067A RID: 1658
		private static readonly LightmapSettings.set_lightmapsModeDelegate set_lightmapsModeDelegateField;

		// Token: 0x0400067B RID: 1659
		private static readonly LightmapSettings.get_lightProbesDelegate get_lightProbesDelegateField;

		// Token: 0x0400067C RID: 1660
		private static readonly LightmapSettings.set_lightProbesDelegate set_lightProbesDelegateField;

		// Token: 0x0400067D RID: 1661
		private static readonly LightmapSettings.ResetDelegate ResetDelegateField;

		// Token: 0x02000219 RID: 537
		// (Invoke) Token: 0x06000B01 RID: 2817
		private delegate IntPtr get_lightmapsDelegate();

		// Token: 0x0200021A RID: 538
		// (Invoke) Token: 0x06000B03 RID: 2819
		private delegate void set_lightmapsDelegate(IntPtr value);

		// Token: 0x0200021B RID: 539
		// (Invoke) Token: 0x06000B05 RID: 2821
		private delegate LightmapsMode get_lightmapsModeDelegate();

		// Token: 0x0200021C RID: 540
		// (Invoke) Token: 0x06000B07 RID: 2823
		private delegate void set_lightmapsModeDelegate(LightmapsMode value);

		// Token: 0x0200021D RID: 541
		// (Invoke) Token: 0x06000B09 RID: 2825
		private delegate IntPtr get_lightProbesDelegate();

		// Token: 0x0200021E RID: 542
		// (Invoke) Token: 0x06000B0B RID: 2827
		private delegate void set_lightProbesDelegate(IntPtr value);

		// Token: 0x0200021F RID: 543
		// (Invoke) Token: 0x06000B0D RID: 2829
		private delegate void ResetDelegate();
	}
}
