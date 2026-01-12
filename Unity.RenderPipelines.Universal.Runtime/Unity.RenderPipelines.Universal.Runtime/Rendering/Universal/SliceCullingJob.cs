using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200014C RID: 332
	public sealed class SliceCullingJob : ValueType
	{
		// Token: 0x060012CF RID: 4815 RVA: 0x00054F60 File Offset: 0x00053160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736480, XrefRangeEnd = 736484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliceCullingJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00054FBC File Offset: 0x000531BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736488, RefRangeEnd = 736489, XrefRangeStart = 736484, XrefRangeEnd = 736488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ContainsLight(SliceCullingJob.Plane leftPlane, SliceCullingJob.Plane rightPlane, int lightIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref leftPlane;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightPlane;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliceCullingJob.NativeMethodInfoPtr_ContainsLight_Private_Boolean_Plane_Plane_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0005504C File Offset: 0x0005324C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736490, RefRangeEnd = 736492, XrefRangeStart = 736489, XrefRangeEnd = 736490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SliceCullingJob.Plane ComputePlane(float3 p0, float3 p1, float3 p2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliceCullingJob.NativeMethodInfoPtr_ComputePlane_Private_Static_Plane_float3_float3_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x000550C8 File Offset: 0x000532C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736492, RefRangeEnd = 736494, XrefRangeStart = 736492, XrefRangeEnd = 736492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SphereBehindPlane(SliceCullingJob.Sphere sphere, SliceCullingJob.Plane plane)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sphere;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref plane;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliceCullingJob.NativeMethodInfoPtr_SphereBehindPlane_Private_Static_Boolean_Sphere_Plane_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00055130 File Offset: 0x00053330
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736494, RefRangeEnd = 736496, XrefRangeStart = 736494, XrefRangeEnd = 736494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PointBehindPlane(float3 p, SliceCullingJob.Plane plane)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref plane;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliceCullingJob.NativeMethodInfoPtr_PointBehindPlane_Private_Static_Boolean_float3_Plane_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x00055198 File Offset: 0x00053398
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736499, RefRangeEnd = 736501, XrefRangeStart = 736496, XrefRangeEnd = 736499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ConeBehindPlane(SliceCullingJob.Cone cone, SliceCullingJob.Plane plane)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cone;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref plane;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliceCullingJob.NativeMethodInfoPtr_ConeBehindPlane_Private_Static_Boolean_Cone_Plane_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00055200 File Offset: 0x00053400
		// Note: this type is marked as 'beforefieldinit'.
		static SliceCullingJob()
		{
			Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "SliceCullingJob");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr);
			SliceCullingJob.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "scale");
			SliceCullingJob.NativeFieldInfoPtr_viewOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "viewOrigin");
			SliceCullingJob.NativeFieldInfoPtr_viewForward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "viewForward");
			SliceCullingJob.NativeFieldInfoPtr_viewRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "viewRight");
			SliceCullingJob.NativeFieldInfoPtr_viewUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "viewUp");
			SliceCullingJob.NativeFieldInfoPtr_lightTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "lightTypes");
			SliceCullingJob.NativeFieldInfoPtr_radiuses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "radiuses");
			SliceCullingJob.NativeFieldInfoPtr_directions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "directions");
			SliceCullingJob.NativeFieldInfoPtr_positions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "positions");
			SliceCullingJob.NativeFieldInfoPtr_coneRadiuses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "coneRadiuses");
			SliceCullingJob.NativeFieldInfoPtr_lightsPerTile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "lightsPerTile");
			SliceCullingJob.NativeFieldInfoPtr_sliceLightMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "sliceLightMasks");
			SliceCullingJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, 100665072);
			SliceCullingJob.NativeMethodInfoPtr_ContainsLight_Private_Boolean_Plane_Plane_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, 100665073);
			SliceCullingJob.NativeMethodInfoPtr_ComputePlane_Private_Static_Plane_float3_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, 100665074);
			SliceCullingJob.NativeMethodInfoPtr_SphereBehindPlane_Private_Static_Boolean_Sphere_Plane_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, 100665075);
			SliceCullingJob.NativeMethodInfoPtr_PointBehindPlane_Private_Static_Boolean_float3_Plane_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, 100665076);
			SliceCullingJob.NativeMethodInfoPtr_ConeBehindPlane_Private_Static_Boolean_Cone_Plane_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, 100665077);
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0001105C File Offset: 0x0000F25C
		public SliceCullingJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x00055398 File Offset: 0x00053598
		public SliceCullingJob()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr))
		{
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x000553AC File Offset: 0x000535AC
		// (set) Token: 0x060012D9 RID: 4825 RVA: 0x000553D4 File Offset: 0x000535D4
		public unsafe float scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_scale)) = value;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x000553F8 File Offset: 0x000535F8
		// (set) Token: 0x060012DB RID: 4827 RVA: 0x00055420 File Offset: 0x00053620
		public unsafe float3 viewOrigin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_viewOrigin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_viewOrigin)) = value;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x00055444 File Offset: 0x00053644
		// (set) Token: 0x060012DD RID: 4829 RVA: 0x0005546C File Offset: 0x0005366C
		public unsafe float3 viewForward
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_viewForward);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_viewForward)) = value;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x00055490 File Offset: 0x00053690
		// (set) Token: 0x060012DF RID: 4831 RVA: 0x000554B8 File Offset: 0x000536B8
		public unsafe float3 viewRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_viewRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_viewRight)) = value;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x000554DC File Offset: 0x000536DC
		// (set) Token: 0x060012E1 RID: 4833 RVA: 0x00055504 File Offset: 0x00053704
		public unsafe float3 viewUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_viewUp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_viewUp)) = value;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x00055528 File Offset: 0x00053728
		// (set) Token: 0x060012E3 RID: 4835 RVA: 0x0005555A File Offset: 0x0005375A
		public NativeArray<LightType> lightTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_lightTypes);
				return new NativeArray<LightType>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<LightType>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_lightTypes), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<LightType>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x00055590 File Offset: 0x00053790
		// (set) Token: 0x060012E5 RID: 4837 RVA: 0x000555C2 File Offset: 0x000537C2
		public NativeArray<float> radiuses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_radiuses);
				return new NativeArray<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_radiuses), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x000555F8 File Offset: 0x000537F8
		// (set) Token: 0x060012E7 RID: 4839 RVA: 0x0005562A File Offset: 0x0005382A
		public NativeArray<float3> directions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_directions);
				return new NativeArray<float3>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float3>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_directions), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float3>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x00055660 File Offset: 0x00053860
		// (set) Token: 0x060012E9 RID: 4841 RVA: 0x00055692 File Offset: 0x00053892
		public NativeArray<float3> positions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_positions);
				return new NativeArray<float3>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float3>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_positions), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float3>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x000556C8 File Offset: 0x000538C8
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x000556FA File Offset: 0x000538FA
		public NativeArray<float> coneRadiuses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_coneRadiuses);
				return new NativeArray<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_coneRadiuses), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x00055730 File Offset: 0x00053930
		// (set) Token: 0x060012ED RID: 4845 RVA: 0x00055758 File Offset: 0x00053958
		public unsafe int lightsPerTile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_lightsPerTile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_lightsPerTile)) = value;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x0005577C File Offset: 0x0005397C
		// (set) Token: 0x060012EF RID: 4847 RVA: 0x000557AE File Offset: 0x000539AE
		public NativeArray<uint> sliceLightMasks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_sliceLightMasks);
				return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCullingJob.NativeFieldInfoPtr_sliceLightMasks), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000D79 RID: 3449
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x04000D7A RID: 3450
		private static readonly IntPtr NativeFieldInfoPtr_viewOrigin;

		// Token: 0x04000D7B RID: 3451
		private static readonly IntPtr NativeFieldInfoPtr_viewForward;

		// Token: 0x04000D7C RID: 3452
		private static readonly IntPtr NativeFieldInfoPtr_viewRight;

		// Token: 0x04000D7D RID: 3453
		private static readonly IntPtr NativeFieldInfoPtr_viewUp;

		// Token: 0x04000D7E RID: 3454
		private static readonly IntPtr NativeFieldInfoPtr_lightTypes;

		// Token: 0x04000D7F RID: 3455
		private static readonly IntPtr NativeFieldInfoPtr_radiuses;

		// Token: 0x04000D80 RID: 3456
		private static readonly IntPtr NativeFieldInfoPtr_directions;

		// Token: 0x04000D81 RID: 3457
		private static readonly IntPtr NativeFieldInfoPtr_positions;

		// Token: 0x04000D82 RID: 3458
		private static readonly IntPtr NativeFieldInfoPtr_coneRadiuses;

		// Token: 0x04000D83 RID: 3459
		private static readonly IntPtr NativeFieldInfoPtr_lightsPerTile;

		// Token: 0x04000D84 RID: 3460
		private static readonly IntPtr NativeFieldInfoPtr_sliceLightMasks;

		// Token: 0x04000D85 RID: 3461
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x04000D86 RID: 3462
		private static readonly IntPtr NativeMethodInfoPtr_ContainsLight_Private_Boolean_Plane_Plane_Int32_0;

		// Token: 0x04000D87 RID: 3463
		private static readonly IntPtr NativeMethodInfoPtr_ComputePlane_Private_Static_Plane_float3_float3_float3_0;

		// Token: 0x04000D88 RID: 3464
		private static readonly IntPtr NativeMethodInfoPtr_SphereBehindPlane_Private_Static_Boolean_Sphere_Plane_0;

		// Token: 0x04000D89 RID: 3465
		private static readonly IntPtr NativeMethodInfoPtr_PointBehindPlane_Private_Static_Boolean_float3_Plane_0;

		// Token: 0x04000D8A RID: 3466
		private static readonly IntPtr NativeMethodInfoPtr_ConeBehindPlane_Private_Static_Boolean_Cone_Plane_0;

		// Token: 0x0200014D RID: 333
		[StructLayout(2)]
		public struct Cone
		{
			// Token: 0x060012F0 RID: 4848 RVA: 0x000557E4 File Offset: 0x000539E4
			// Note: this type is marked as 'beforefieldinit'.
			static Cone()
			{
				Il2CppClassPointerStore<SliceCullingJob.Cone>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "Cone");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliceCullingJob.Cone>.NativeClassPtr);
				SliceCullingJob.Cone.NativeFieldInfoPtr_tip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob.Cone>.NativeClassPtr, "tip");
				SliceCullingJob.Cone.NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob.Cone>.NativeClassPtr, "direction");
				SliceCullingJob.Cone.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob.Cone>.NativeClassPtr, "height");
				SliceCullingJob.Cone.NativeFieldInfoPtr_radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob.Cone>.NativeClassPtr, "radius");
			}

			// Token: 0x060012F1 RID: 4849 RVA: 0x0005585F File Offset: 0x00053A5F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SliceCullingJob.Cone>.NativeClassPtr, ref this));
			}

			// Token: 0x04000D8B RID: 3467
			private static readonly IntPtr NativeFieldInfoPtr_tip;

			// Token: 0x04000D8C RID: 3468
			private static readonly IntPtr NativeFieldInfoPtr_direction;

			// Token: 0x04000D8D RID: 3469
			private static readonly IntPtr NativeFieldInfoPtr_height;

			// Token: 0x04000D8E RID: 3470
			private static readonly IntPtr NativeFieldInfoPtr_radius;

			// Token: 0x04000D8F RID: 3471
			[FieldOffset(0)]
			public float3 tip;

			// Token: 0x04000D90 RID: 3472
			[FieldOffset(12)]
			public float3 direction;

			// Token: 0x04000D91 RID: 3473
			[FieldOffset(24)]
			public float height;

			// Token: 0x04000D92 RID: 3474
			[FieldOffset(28)]
			public float radius;
		}

		// Token: 0x0200014E RID: 334
		[StructLayout(2)]
		public struct Sphere
		{
			// Token: 0x060012F2 RID: 4850 RVA: 0x00055874 File Offset: 0x00053A74
			// Note: this type is marked as 'beforefieldinit'.
			static Sphere()
			{
				Il2CppClassPointerStore<SliceCullingJob.Sphere>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "Sphere");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliceCullingJob.Sphere>.NativeClassPtr);
				SliceCullingJob.Sphere.NativeFieldInfoPtr_center = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob.Sphere>.NativeClassPtr, "center");
				SliceCullingJob.Sphere.NativeFieldInfoPtr_radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob.Sphere>.NativeClassPtr, "radius");
			}

			// Token: 0x060012F3 RID: 4851 RVA: 0x000558C7 File Offset: 0x00053AC7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SliceCullingJob.Sphere>.NativeClassPtr, ref this));
			}

			// Token: 0x04000D93 RID: 3475
			private static readonly IntPtr NativeFieldInfoPtr_center;

			// Token: 0x04000D94 RID: 3476
			private static readonly IntPtr NativeFieldInfoPtr_radius;

			// Token: 0x04000D95 RID: 3477
			[FieldOffset(0)]
			public float3 center;

			// Token: 0x04000D96 RID: 3478
			[FieldOffset(12)]
			public float radius;
		}

		// Token: 0x0200014F RID: 335
		[StructLayout(2)]
		public struct Plane
		{
			// Token: 0x060012F4 RID: 4852 RVA: 0x000558DC File Offset: 0x00053ADC
			// Note: this type is marked as 'beforefieldinit'.
			static Plane()
			{
				Il2CppClassPointerStore<SliceCullingJob.Plane>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SliceCullingJob>.NativeClassPtr, "Plane");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliceCullingJob.Plane>.NativeClassPtr);
				SliceCullingJob.Plane.NativeFieldInfoPtr_normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob.Plane>.NativeClassPtr, "normal");
				SliceCullingJob.Plane.NativeFieldInfoPtr_distanceToOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCullingJob.Plane>.NativeClassPtr, "distanceToOrigin");
			}

			// Token: 0x060012F5 RID: 4853 RVA: 0x0005592F File Offset: 0x00053B2F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SliceCullingJob.Plane>.NativeClassPtr, ref this));
			}

			// Token: 0x04000D97 RID: 3479
			private static readonly IntPtr NativeFieldInfoPtr_normal;

			// Token: 0x04000D98 RID: 3480
			private static readonly IntPtr NativeFieldInfoPtr_distanceToOrigin;

			// Token: 0x04000D99 RID: 3481
			[FieldOffset(0)]
			public float3 normal;

			// Token: 0x04000D9A RID: 3482
			[FieldOffset(12)]
			public float distanceToOrigin;
		}
	}
}
