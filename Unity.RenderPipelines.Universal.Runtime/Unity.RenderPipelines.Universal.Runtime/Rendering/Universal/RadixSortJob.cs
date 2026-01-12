using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000149 RID: 329
	public sealed class RadixSortJob : ValueType
	{
		// Token: 0x060012AF RID: 4783 RVA: 0x0005487C File Offset: 0x00052A7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736478, RefRangeEnd = 736479, XrefRangeStart = 736472, XrefRangeEnd = 736478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadixSortJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x000548C4 File Offset: 0x00052AC4
		// Note: this type is marked as 'beforefieldinit'.
		static RadixSortJob()
		{
			Il2CppClassPointerStore<RadixSortJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "RadixSortJob");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadixSortJob>.NativeClassPtr);
			RadixSortJob.NativeFieldInfoPtr_keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadixSortJob>.NativeClassPtr, "keys");
			RadixSortJob.NativeFieldInfoPtr_indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadixSortJob>.NativeClassPtr, "indices");
			RadixSortJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadixSortJob>.NativeClassPtr, 100665069);
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x0001105C File Offset: 0x0000F25C
		public RadixSortJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00054930 File Offset: 0x00052B30
		public RadixSortJob()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadixSortJob>.NativeClassPtr))
		{
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x00054944 File Offset: 0x00052B44
		// (set) Token: 0x060012B4 RID: 4788 RVA: 0x00054976 File Offset: 0x00052B76
		public NativeArray<uint> keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadixSortJob.NativeFieldInfoPtr_keys);
				return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadixSortJob.NativeFieldInfoPtr_keys), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x000549AC File Offset: 0x00052BAC
		// (set) Token: 0x060012B6 RID: 4790 RVA: 0x000549DE File Offset: 0x00052BDE
		public NativeArray<int> indices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadixSortJob.NativeFieldInfoPtr_indices);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadixSortJob.NativeFieldInfoPtr_indices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000D6C RID: 3436
		private static readonly IntPtr NativeFieldInfoPtr_keys;

		// Token: 0x04000D6D RID: 3437
		private static readonly IntPtr NativeFieldInfoPtr_indices;

		// Token: 0x04000D6E RID: 3438
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0;
	}
}
