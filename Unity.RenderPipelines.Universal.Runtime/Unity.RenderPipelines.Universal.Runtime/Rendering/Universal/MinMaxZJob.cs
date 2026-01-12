using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000148 RID: 328
	public sealed class MinMaxZJob : ValueType
	{
		// Token: 0x060012A3 RID: 4771 RVA: 0x000545F4 File Offset: 0x000527F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736443, XrefRangeEnd = 736472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxZJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00054650 File Offset: 0x00052850
		// Note: this type is marked as 'beforefieldinit'.
		static MinMaxZJob()
		{
			Il2CppClassPointerStore<MinMaxZJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "MinMaxZJob");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinMaxZJob>.NativeClassPtr);
			MinMaxZJob.NativeFieldInfoPtr_worldToViewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxZJob>.NativeClassPtr, "worldToViewMatrix");
			MinMaxZJob.NativeFieldInfoPtr_lights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxZJob>.NativeClassPtr, "lights");
			MinMaxZJob.NativeFieldInfoPtr_minMaxZs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxZJob>.NativeClassPtr, "minMaxZs");
			MinMaxZJob.NativeFieldInfoPtr_meanZs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxZJob>.NativeClassPtr, "meanZs");
			MinMaxZJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxZJob>.NativeClassPtr, 100665068);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x0001105C File Offset: 0x0000F25C
		public MinMaxZJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000546E4 File Offset: 0x000528E4
		public MinMaxZJob()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinMaxZJob>.NativeClassPtr))
		{
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060012A7 RID: 4775 RVA: 0x000546F8 File Offset: 0x000528F8
		// (set) Token: 0x060012A8 RID: 4776 RVA: 0x00054720 File Offset: 0x00052920
		public unsafe float4x4 worldToViewMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxZJob.NativeFieldInfoPtr_worldToViewMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxZJob.NativeFieldInfoPtr_worldToViewMatrix)) = value;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060012A9 RID: 4777 RVA: 0x00054744 File Offset: 0x00052944
		// (set) Token: 0x060012AA RID: 4778 RVA: 0x00054776 File Offset: 0x00052976
		public NativeArray<VisibleLight> lights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxZJob.NativeFieldInfoPtr_lights);
				return new NativeArray<VisibleLight>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<VisibleLight>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxZJob.NativeFieldInfoPtr_lights), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<VisibleLight>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060012AB RID: 4779 RVA: 0x000547AC File Offset: 0x000529AC
		// (set) Token: 0x060012AC RID: 4780 RVA: 0x000547DE File Offset: 0x000529DE
		public NativeArray<LightMinMaxZ> minMaxZs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxZJob.NativeFieldInfoPtr_minMaxZs);
				return new NativeArray<LightMinMaxZ>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<LightMinMaxZ>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxZJob.NativeFieldInfoPtr_minMaxZs), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<LightMinMaxZ>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060012AD RID: 4781 RVA: 0x00054814 File Offset: 0x00052A14
		// (set) Token: 0x060012AE RID: 4782 RVA: 0x00054846 File Offset: 0x00052A46
		public NativeArray<float> meanZs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxZJob.NativeFieldInfoPtr_meanZs);
				return new NativeArray<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxZJob.NativeFieldInfoPtr_meanZs), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000D67 RID: 3431
		private static readonly IntPtr NativeFieldInfoPtr_worldToViewMatrix;

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeFieldInfoPtr_lights;

		// Token: 0x04000D69 RID: 3433
		private static readonly IntPtr NativeFieldInfoPtr_minMaxZs;

		// Token: 0x04000D6A RID: 3434
		private static readonly IntPtr NativeFieldInfoPtr_meanZs;

		// Token: 0x04000D6B RID: 3435
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0;
	}
}
