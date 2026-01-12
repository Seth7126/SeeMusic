using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000126 RID: 294
	[Serializable]
	public class DBufferSettings : Object
	{
		// Token: 0x060010AF RID: 4271 RVA: 0x0004C0F0 File Offset: 0x0004A2F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734571, XrefRangeEnd = 734572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DBufferSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DBufferSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0004C13C File Offset: 0x0004A33C
		// Note: this type is marked as 'beforefieldinit'.
		static DBufferSettings()
		{
			Il2CppClassPointerStore<DBufferSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DBufferSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DBufferSettings>.NativeClassPtr);
			DBufferSettings.NativeFieldInfoPtr_surfaceData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferSettings>.NativeClassPtr, "surfaceData");
			DBufferSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferSettings>.NativeClassPtr, 100664909);
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DBufferSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x0004C194 File Offset: 0x0004A394
		// (set) Token: 0x060010B3 RID: 4275 RVA: 0x0004C1BC File Offset: 0x0004A3BC
		public unsafe DecalSurfaceData surfaceData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferSettings.NativeFieldInfoPtr_surfaceData);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferSettings.NativeFieldInfoPtr_surfaceData)) = value;
			}
		}

		// Token: 0x04000C04 RID: 3076
		private static readonly IntPtr NativeFieldInfoPtr_surfaceData;

		// Token: 0x04000C05 RID: 3077
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
