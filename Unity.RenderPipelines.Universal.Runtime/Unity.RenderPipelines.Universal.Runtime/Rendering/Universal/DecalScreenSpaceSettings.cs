using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000128 RID: 296
	[Serializable]
	public class DecalScreenSpaceSettings : Object
	{
		// Token: 0x060010B4 RID: 4276 RVA: 0x0004C1E0 File Offset: 0x0004A3E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734572, XrefRangeEnd = 734573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalScreenSpaceSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalScreenSpaceSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalScreenSpaceSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0004C22C File Offset: 0x0004A42C
		// Note: this type is marked as 'beforefieldinit'.
		static DecalScreenSpaceSettings()
		{
			Il2CppClassPointerStore<DecalScreenSpaceSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalScreenSpaceSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalScreenSpaceSettings>.NativeClassPtr);
			DecalScreenSpaceSettings.NativeFieldInfoPtr_normalBlend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalScreenSpaceSettings>.NativeClassPtr, "normalBlend");
			DecalScreenSpaceSettings.NativeFieldInfoPtr_useGBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalScreenSpaceSettings>.NativeClassPtr, "useGBuffer");
			DecalScreenSpaceSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalScreenSpaceSettings>.NativeClassPtr, 100664910);
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DecalScreenSpaceSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0004C298 File Offset: 0x0004A498
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x0004C2C0 File Offset: 0x0004A4C0
		public unsafe DecalNormalBlend normalBlend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalScreenSpaceSettings.NativeFieldInfoPtr_normalBlend);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalScreenSpaceSettings.NativeFieldInfoPtr_normalBlend)) = value;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0004C2E4 File Offset: 0x0004A4E4
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x0004C30C File Offset: 0x0004A50C
		public unsafe bool useGBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalScreenSpaceSettings.NativeFieldInfoPtr_useGBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalScreenSpaceSettings.NativeFieldInfoPtr_useGBuffer)) = value;
			}
		}

		// Token: 0x04000C0A RID: 3082
		private static readonly IntPtr NativeFieldInfoPtr_normalBlend;

		// Token: 0x04000C0B RID: 3083
		private static readonly IntPtr NativeFieldInfoPtr_useGBuffer;

		// Token: 0x04000C0C RID: 3084
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
