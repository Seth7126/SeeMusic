using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000129 RID: 297
	[Serializable]
	public class DecalSettings : Object
	{
		// Token: 0x060010BB RID: 4283 RVA: 0x0004C330 File Offset: 0x0004A530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734573, XrefRangeEnd = 734574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0004C37C File Offset: 0x0004A57C
		// Note: this type is marked as 'beforefieldinit'.
		static DecalSettings()
		{
			Il2CppClassPointerStore<DecalSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalSettings>.NativeClassPtr);
			DecalSettings.NativeFieldInfoPtr_technique = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSettings>.NativeClassPtr, "technique");
			DecalSettings.NativeFieldInfoPtr_maxDrawDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSettings>.NativeClassPtr, "maxDrawDistance");
			DecalSettings.NativeFieldInfoPtr_dBufferSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSettings>.NativeClassPtr, "dBufferSettings");
			DecalSettings.NativeFieldInfoPtr_screenSpaceSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSettings>.NativeClassPtr, "screenSpaceSettings");
			DecalSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalSettings>.NativeClassPtr, 100664911);
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DecalSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x0004C410 File Offset: 0x0004A610
		// (set) Token: 0x060010BF RID: 4287 RVA: 0x0004C438 File Offset: 0x0004A638
		public unsafe DecalTechniqueOption technique
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSettings.NativeFieldInfoPtr_technique);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSettings.NativeFieldInfoPtr_technique)) = value;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0004C45C File Offset: 0x0004A65C
		// (set) Token: 0x060010C1 RID: 4289 RVA: 0x0004C484 File Offset: 0x0004A684
		public unsafe float maxDrawDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSettings.NativeFieldInfoPtr_maxDrawDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSettings.NativeFieldInfoPtr_maxDrawDistance)) = value;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0004C4A8 File Offset: 0x0004A6A8
		// (set) Token: 0x060010C3 RID: 4291 RVA: 0x0004C4DC File Offset: 0x0004A6DC
		public unsafe DBufferSettings dBufferSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSettings.NativeFieldInfoPtr_dBufferSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DBufferSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSettings.NativeFieldInfoPtr_dBufferSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0004C504 File Offset: 0x0004A704
		// (set) Token: 0x060010C5 RID: 4293 RVA: 0x0004C538 File Offset: 0x0004A738
		public unsafe DecalScreenSpaceSettings screenSpaceSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSettings.NativeFieldInfoPtr_screenSpaceSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalScreenSpaceSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSettings.NativeFieldInfoPtr_screenSpaceSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C0D RID: 3085
		private static readonly IntPtr NativeFieldInfoPtr_technique;

		// Token: 0x04000C0E RID: 3086
		private static readonly IntPtr NativeFieldInfoPtr_maxDrawDistance;

		// Token: 0x04000C0F RID: 3087
		private static readonly IntPtr NativeFieldInfoPtr_dBufferSettings;

		// Token: 0x04000C10 RID: 3088
		private static readonly IntPtr NativeFieldInfoPtr_screenSpaceSettings;

		// Token: 0x04000C11 RID: 3089
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
