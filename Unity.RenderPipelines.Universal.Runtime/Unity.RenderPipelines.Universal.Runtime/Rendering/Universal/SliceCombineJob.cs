using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200014B RID: 331
	public sealed class SliceCombineJob : ValueType
	{
		// Token: 0x060012C1 RID: 4801 RVA: 0x00054C78 File Offset: 0x00052E78
		[CallerCount(0)]
		public unsafe void Execute(int idY)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idY;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliceCombineJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00054CD4 File Offset: 0x00052ED4
		// Note: this type is marked as 'beforefieldinit'.
		static SliceCombineJob()
		{
			Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "SliceCombineJob");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr);
			SliceCombineJob.NativeFieldInfoPtr_tileResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr, "tileResolution");
			SliceCombineJob.NativeFieldInfoPtr_wordsPerTile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr, "wordsPerTile");
			SliceCombineJob.NativeFieldInfoPtr_sliceLightMasksH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr, "sliceLightMasksH");
			SliceCombineJob.NativeFieldInfoPtr_sliceLightMasksV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr, "sliceLightMasksV");
			SliceCombineJob.NativeFieldInfoPtr_lightMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr, "lightMasks");
			SliceCombineJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr, 100665071);
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0001105C File Offset: 0x0000F25C
		public SliceCombineJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00054D7C File Offset: 0x00052F7C
		public SliceCombineJob()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliceCombineJob>.NativeClassPtr))
		{
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x00054D90 File Offset: 0x00052F90
		// (set) Token: 0x060012C6 RID: 4806 RVA: 0x00054DB8 File Offset: 0x00052FB8
		public unsafe int2 tileResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_tileResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_tileResolution)) = value;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x00054DDC File Offset: 0x00052FDC
		// (set) Token: 0x060012C8 RID: 4808 RVA: 0x00054E04 File Offset: 0x00053004
		public unsafe int wordsPerTile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_wordsPerTile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_wordsPerTile)) = value;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x00054E28 File Offset: 0x00053028
		// (set) Token: 0x060012CA RID: 4810 RVA: 0x00054E5A File Offset: 0x0005305A
		public NativeArray<uint> sliceLightMasksH
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_sliceLightMasksH);
				return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_sliceLightMasksH), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x00054E90 File Offset: 0x00053090
		// (set) Token: 0x060012CC RID: 4812 RVA: 0x00054EC2 File Offset: 0x000530C2
		public NativeArray<uint> sliceLightMasksV
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_sliceLightMasksV);
				return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_sliceLightMasksV), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x00054EF8 File Offset: 0x000530F8
		// (set) Token: 0x060012CE RID: 4814 RVA: 0x00054F2A File Offset: 0x0005312A
		public NativeArray<uint> lightMasks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_lightMasks);
				return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliceCombineJob.NativeFieldInfoPtr_lightMasks), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000D73 RID: 3443
		private static readonly IntPtr NativeFieldInfoPtr_tileResolution;

		// Token: 0x04000D74 RID: 3444
		private static readonly IntPtr NativeFieldInfoPtr_wordsPerTile;

		// Token: 0x04000D75 RID: 3445
		private static readonly IntPtr NativeFieldInfoPtr_sliceLightMasksH;

		// Token: 0x04000D76 RID: 3446
		private static readonly IntPtr NativeFieldInfoPtr_sliceLightMasksV;

		// Token: 0x04000D77 RID: 3447
		private static readonly IntPtr NativeFieldInfoPtr_lightMasks;

		// Token: 0x04000D78 RID: 3448
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0;
	}
}
