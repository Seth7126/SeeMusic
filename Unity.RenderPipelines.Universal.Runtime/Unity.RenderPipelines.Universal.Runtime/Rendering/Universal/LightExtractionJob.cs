using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000146 RID: 326
	public sealed class LightExtractionJob : ValueType
	{
		// Token: 0x06001291 RID: 4753 RVA: 0x000541EC File Offset: 0x000523EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736433, XrefRangeEnd = 736443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightExtractionJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00054248 File Offset: 0x00052448
		// Note: this type is marked as 'beforefieldinit'.
		static LightExtractionJob()
		{
			Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LightExtractionJob");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr);
			LightExtractionJob.NativeFieldInfoPtr_lights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr, "lights");
			LightExtractionJob.NativeFieldInfoPtr_lightTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr, "lightTypes");
			LightExtractionJob.NativeFieldInfoPtr_radiuses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr, "radiuses");
			LightExtractionJob.NativeFieldInfoPtr_directions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr, "directions");
			LightExtractionJob.NativeFieldInfoPtr_positions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr, "positions");
			LightExtractionJob.NativeFieldInfoPtr_coneRadiuses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr, "coneRadiuses");
			LightExtractionJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr, 100665067);
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x0001105C File Offset: 0x0000F25C
		public LightExtractionJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00054304 File Offset: 0x00052504
		public LightExtractionJob()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightExtractionJob>.NativeClassPtr))
		{
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x00054318 File Offset: 0x00052518
		// (set) Token: 0x06001296 RID: 4758 RVA: 0x0005434A File Offset: 0x0005254A
		public NativeArray<VisibleLight> lights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_lights);
				return new NativeArray<VisibleLight>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<VisibleLight>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_lights), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<VisibleLight>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x00054380 File Offset: 0x00052580
		// (set) Token: 0x06001298 RID: 4760 RVA: 0x000543B2 File Offset: 0x000525B2
		public NativeArray<LightType> lightTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_lightTypes);
				return new NativeArray<LightType>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<LightType>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_lightTypes), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<LightType>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x000543E8 File Offset: 0x000525E8
		// (set) Token: 0x0600129A RID: 4762 RVA: 0x0005441A File Offset: 0x0005261A
		public NativeArray<float> radiuses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_radiuses);
				return new NativeArray<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_radiuses), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x00054450 File Offset: 0x00052650
		// (set) Token: 0x0600129C RID: 4764 RVA: 0x00054482 File Offset: 0x00052682
		public NativeArray<float3> directions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_directions);
				return new NativeArray<float3>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float3>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_directions), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float3>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x000544B8 File Offset: 0x000526B8
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x000544EA File Offset: 0x000526EA
		public NativeArray<float3> positions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_positions);
				return new NativeArray<float3>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float3>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_positions), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float3>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x00054520 File Offset: 0x00052720
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x00054552 File Offset: 0x00052752
		public NativeArray<float> coneRadiuses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_coneRadiuses);
				return new NativeArray<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightExtractionJob.NativeFieldInfoPtr_coneRadiuses), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000D5C RID: 3420
		private static readonly IntPtr NativeFieldInfoPtr_lights;

		// Token: 0x04000D5D RID: 3421
		private static readonly IntPtr NativeFieldInfoPtr_lightTypes;

		// Token: 0x04000D5E RID: 3422
		private static readonly IntPtr NativeFieldInfoPtr_radiuses;

		// Token: 0x04000D5F RID: 3423
		private static readonly IntPtr NativeFieldInfoPtr_directions;

		// Token: 0x04000D60 RID: 3424
		private static readonly IntPtr NativeFieldInfoPtr_positions;

		// Token: 0x04000D61 RID: 3425
		private static readonly IntPtr NativeFieldInfoPtr_coneRadiuses;

		// Token: 0x04000D62 RID: 3426
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0;
	}
}
