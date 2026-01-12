using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000110 RID: 272
	[Serializable]
	public sealed class PaniniProjection : VolumeComponent
	{
		// Token: 0x0600100F RID: 4111 RVA: 0x000498B0 File Offset: 0x00047AB0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 733835, RefRangeEnd = 733839, XrefRangeStart = 733835, XrefRangeEnd = 733839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaniniProjection.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x00049900 File Offset: 0x00047B00
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTileCompatible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaniniProjection.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x00049950 File Offset: 0x00047B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734191, XrefRangeEnd = 734202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaniniProjection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaniniProjection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaniniProjection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0004999C File Offset: 0x00047B9C
		// Note: this type is marked as 'beforefieldinit'.
		static PaniniProjection()
		{
			Il2CppClassPointerStore<PaniniProjection>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PaniniProjection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaniniProjection>.NativeClassPtr);
			PaniniProjection.NativeFieldInfoPtr_distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaniniProjection>.NativeClassPtr, "distance");
			PaniniProjection.NativeFieldInfoPtr_cropToFit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaniniProjection>.NativeClassPtr, "cropToFit");
			PaniniProjection.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaniniProjection>.NativeClassPtr, 100664859);
			PaniniProjection.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaniniProjection>.NativeClassPtr, 100664860);
			PaniniProjection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaniniProjection>.NativeClassPtr, 100664861);
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x00046E04 File Offset: 0x00045004
		public PaniniProjection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x00049A30 File Offset: 0x00047C30
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x00049A64 File Offset: 0x00047C64
		public unsafe ClampedFloatParameter distance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaniniProjection.NativeFieldInfoPtr_distance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaniniProjection.NativeFieldInfoPtr_distance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x00049A8C File Offset: 0x00047C8C
		// (set) Token: 0x06001017 RID: 4119 RVA: 0x00049AC0 File Offset: 0x00047CC0
		public unsafe ClampedFloatParameter cropToFit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaniniProjection.NativeFieldInfoPtr_cropToFit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaniniProjection.NativeFieldInfoPtr_cropToFit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B82 RID: 2946
		private static readonly IntPtr NativeFieldInfoPtr_distance;

		// Token: 0x04000B83 RID: 2947
		private static readonly IntPtr NativeFieldInfoPtr_cropToFit;

		// Token: 0x04000B84 RID: 2948
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B85 RID: 2949
		private static readonly IntPtr NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B86 RID: 2950
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
