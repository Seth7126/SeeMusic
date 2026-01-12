using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000326 RID: 806
	public class VectorImageRenderInfo : LinkedPoolItem<VectorImageRenderInfo>
	{
		// Token: 0x06002AA3 RID: 10915 RVA: 0x000C82B4 File Offset: 0x000C64B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667992, XrefRangeEnd = 667993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageRenderInfo.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000C82F8 File Offset: 0x000C64F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667993, XrefRangeEnd = 667996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VectorImageRenderInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VectorImageRenderInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageRenderInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x000C8344 File Offset: 0x000C6544
		// Note: this type is marked as 'beforefieldinit'.
		static VectorImageRenderInfo()
		{
			Il2CppClassPointerStore<VectorImageRenderInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "VectorImageRenderInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VectorImageRenderInfo>.NativeClassPtr);
			VectorImageRenderInfo.NativeFieldInfoPtr_useCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageRenderInfo>.NativeClassPtr, "useCount");
			VectorImageRenderInfo.NativeFieldInfoPtr_firstGradientRemap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageRenderInfo>.NativeClassPtr, "firstGradientRemap");
			VectorImageRenderInfo.NativeFieldInfoPtr_gradientSettingsAlloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageRenderInfo>.NativeClassPtr, "gradientSettingsAlloc");
			VectorImageRenderInfo.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageRenderInfo>.NativeClassPtr, 100668157);
			VectorImageRenderInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageRenderInfo>.NativeClassPtr, 100668158);
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000C83D8 File Offset: 0x000C65D8
		public VectorImageRenderInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06002AA7 RID: 10919 RVA: 0x000C83E4 File Offset: 0x000C65E4
		// (set) Token: 0x06002AA8 RID: 10920 RVA: 0x000C840C File Offset: 0x000C660C
		public unsafe int useCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageRenderInfo.NativeFieldInfoPtr_useCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageRenderInfo.NativeFieldInfoPtr_useCount)) = value;
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06002AA9 RID: 10921 RVA: 0x000C8430 File Offset: 0x000C6630
		// (set) Token: 0x06002AAA RID: 10922 RVA: 0x000C8464 File Offset: 0x000C6664
		public unsafe GradientRemap firstGradientRemap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageRenderInfo.NativeFieldInfoPtr_firstGradientRemap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GradientRemap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageRenderInfo.NativeFieldInfoPtr_firstGradientRemap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06002AAB RID: 10923 RVA: 0x000C848C File Offset: 0x000C668C
		// (set) Token: 0x06002AAC RID: 10924 RVA: 0x000C84BE File Offset: 0x000C66BE
		public Alloc gradientSettingsAlloc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageRenderInfo.NativeFieldInfoPtr_gradientSettingsAlloc);
				return new Alloc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Alloc>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageRenderInfo.NativeFieldInfoPtr_gradientSettingsAlloc), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Alloc>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04001DC8 RID: 7624
		private static readonly IntPtr NativeFieldInfoPtr_useCount;

		// Token: 0x04001DC9 RID: 7625
		private static readonly IntPtr NativeFieldInfoPtr_firstGradientRemap;

		// Token: 0x04001DCA RID: 7626
		private static readonly IntPtr NativeFieldInfoPtr_gradientSettingsAlloc;

		// Token: 0x04001DCB RID: 7627
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04001DCC RID: 7628
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
