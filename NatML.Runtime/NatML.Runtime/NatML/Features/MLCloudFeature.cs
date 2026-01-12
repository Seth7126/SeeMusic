using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using NatML.API.Types;

namespace NatML.Features
{
	// Token: 0x02000033 RID: 51
	public sealed class MLCloudFeature : ValueType
	{
		// Token: 0x06000263 RID: 611 RVA: 0x0000D774 File Offset: 0x0000B974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121877, XrefRangeEnd = 1121879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLCloudFeature.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000D7BC File Offset: 0x0000B9BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1121881, RefRangeEnd = 1121882, XrefRangeStart = 1121879, XrefRangeEnd = 1121881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLCloudFeature(MemoryStream data, Dtype type, Il2CppStructArray<int> shape = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shape);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLCloudFeature.NativeMethodInfoPtr__ctor_Public_Void_MemoryStream_Dtype_Il2CppStructArray_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000D850 File Offset: 0x0000BA50
		// Note: this type is marked as 'beforefieldinit'.
		static MLCloudFeature()
		{
			Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "MLCloudFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr);
			MLCloudFeature.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr, "data");
			MLCloudFeature.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr, "type");
			MLCloudFeature.NativeFieldInfoPtr_shape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr, "shape");
			MLCloudFeature.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr, 100663550);
			MLCloudFeature.NativeMethodInfoPtr__ctor_Public_Void_MemoryStream_Dtype_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr, 100663551);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00004243 File Offset: 0x00002443
		public MLCloudFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000D8E4 File Offset: 0x0000BAE4
		public MLCloudFeature()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLCloudFeature>.NativeClassPtr))
		{
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000D8F8 File Offset: 0x0000BAF8
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000D92C File Offset: 0x0000BB2C
		public unsafe MemoryStream data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLCloudFeature.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLCloudFeature.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000D954 File Offset: 0x0000BB54
		// (set) Token: 0x0600026B RID: 619 RVA: 0x0000D97C File Offset: 0x0000BB7C
		public unsafe Dtype type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLCloudFeature.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLCloudFeature.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000D9A0 File Offset: 0x0000BBA0
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000D9D4 File Offset: 0x0000BBD4
		public unsafe Il2CppStructArray<int> shape
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLCloudFeature.NativeFieldInfoPtr_shape);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLCloudFeature.NativeFieldInfoPtr_shape), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeFieldInfoPtr_shape;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MemoryStream_Dtype_Il2CppStructArray_1_Int32_0;
	}
}
