using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000153 RID: 339
	public sealed class ZBinningJob : ValueType
	{
		// Token: 0x060012FB RID: 4859 RVA: 0x00055A3C File Offset: 0x00053C3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736516, RefRangeEnd = 736517, XrefRangeStart = 736502, XrefRangeEnd = 736516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZBinningJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x00055A98 File Offset: 0x00053C98
		// Note: this type is marked as 'beforefieldinit'.
		static ZBinningJob()
		{
			Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ZBinningJob");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr);
			ZBinningJob.NativeFieldInfoPtr_batchCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr, "batchCount");
			ZBinningJob.NativeFieldInfoPtr_bins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr, "bins");
			ZBinningJob.NativeFieldInfoPtr_minMaxZs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr, "minMaxZs");
			ZBinningJob.NativeFieldInfoPtr_binOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr, "binOffset");
			ZBinningJob.NativeFieldInfoPtr_zFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr, "zFactor");
			ZBinningJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr, 100665079);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0001105C File Offset: 0x0000F25C
		public ZBinningJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00055B40 File Offset: 0x00053D40
		public ZBinningJob()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZBinningJob>.NativeClassPtr))
		{
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060012FF RID: 4863 RVA: 0x00055B54 File Offset: 0x00053D54
		// (set) Token: 0x06001300 RID: 4864 RVA: 0x00055B72 File Offset: 0x00053D72
		public unsafe static int batchCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ZBinningJob.NativeFieldInfoPtr_batchCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZBinningJob.NativeFieldInfoPtr_batchCount, (void*)(&value));
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001301 RID: 4865 RVA: 0x00055B84 File Offset: 0x00053D84
		// (set) Token: 0x06001302 RID: 4866 RVA: 0x00055BB6 File Offset: 0x00053DB6
		public NativeArray<ZBin> bins
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZBinningJob.NativeFieldInfoPtr_bins);
				return new NativeArray<ZBin>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<ZBin>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZBinningJob.NativeFieldInfoPtr_bins), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<ZBin>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001303 RID: 4867 RVA: 0x00055BEC File Offset: 0x00053DEC
		// (set) Token: 0x06001304 RID: 4868 RVA: 0x00055C1E File Offset: 0x00053E1E
		public NativeArray<LightMinMaxZ> minMaxZs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZBinningJob.NativeFieldInfoPtr_minMaxZs);
				return new NativeArray<LightMinMaxZ>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<LightMinMaxZ>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZBinningJob.NativeFieldInfoPtr_minMaxZs), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<LightMinMaxZ>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x00055C54 File Offset: 0x00053E54
		// (set) Token: 0x06001306 RID: 4870 RVA: 0x00055C7C File Offset: 0x00053E7C
		public unsafe int binOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZBinningJob.NativeFieldInfoPtr_binOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZBinningJob.NativeFieldInfoPtr_binOffset)) = value;
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x00055CA0 File Offset: 0x00053EA0
		// (set) Token: 0x06001308 RID: 4872 RVA: 0x00055CC8 File Offset: 0x00053EC8
		public unsafe float zFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZBinningJob.NativeFieldInfoPtr_zFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZBinningJob.NativeFieldInfoPtr_zFactor)) = value;
			}
		}

		// Token: 0x04000DA5 RID: 3493
		private static readonly IntPtr NativeFieldInfoPtr_batchCount;

		// Token: 0x04000DA6 RID: 3494
		private static readonly IntPtr NativeFieldInfoPtr_bins;

		// Token: 0x04000DA7 RID: 3495
		private static readonly IntPtr NativeFieldInfoPtr_minMaxZs;

		// Token: 0x04000DA8 RID: 3496
		private static readonly IntPtr NativeFieldInfoPtr_binOffset;

		// Token: 0x04000DA9 RID: 3497
		private static readonly IntPtr NativeFieldInfoPtr_zFactor;

		// Token: 0x04000DAA RID: 3498
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0;
	}
}
