using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using NatML.API.Types;

namespace NatML.Features
{
	// Token: 0x02000035 RID: 53
	[StructLayout(2)]
	public struct MLEdgeFeature
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000DE00 File Offset: 0x0000C000
		public unsafe void* data
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1121903, RefRangeEnd = 1121904, XrefRangeStart = 1121901, XrefRangeEnd = 1121903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeFeature.NativeMethodInfoPtr_get_data_Public_get_ptr_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000DE48 File Offset: 0x0000C048
		public unsafe Il2CppStructArray<int> shape
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1121912, RefRangeEnd = 1121913, XrefRangeStart = 1121904, XrefRangeEnd = 1121912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeFeature.NativeMethodInfoPtr_get_shape_Public_get_Il2CppStructArray_1_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000DE90 File Offset: 0x0000C090
		public unsafe Dtype dataType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121913, XrefRangeEnd = 1121917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeFeature.NativeMethodInfoPtr_get_dataType_Public_get_Dtype_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000DED4 File Offset: 0x0000C0D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1121918, RefRangeEnd = 1121921, XrefRangeStart = 1121917, XrefRangeEnd = 1121918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeFeature.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000DF08 File Offset: 0x0000C108
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator IntPtr(MLEdgeFeature feature)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref feature;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MLEdgeFeature_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000DF5C File Offset: 0x0000C15C
		// Note: this type is marked as 'beforefieldinit'.
		static MLEdgeFeature()
		{
			Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "MLEdgeFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr);
			MLEdgeFeature.NativeFieldInfoPtr_feature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr, "feature");
			MLEdgeFeature.NativeMethodInfoPtr_get_data_Public_get_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr, 100663560);
			MLEdgeFeature.NativeMethodInfoPtr_get_shape_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr, 100663561);
			MLEdgeFeature.NativeMethodInfoPtr_get_dataType_Public_get_Dtype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr, 100663562);
			MLEdgeFeature.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr, 100663563);
			MLEdgeFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MLEdgeFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr, 100663565);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000E004 File Offset: 0x0000C204
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MLEdgeFeature>.NativeClassPtr, ref this));
		}

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr_feature;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_get_data_Public_get_ptr_Void_0;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr_get_shape_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr_get_dataType_Public_get_Dtype_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MLEdgeFeature_0;

		// Token: 0x04000191 RID: 401
		[FieldOffset(0)]
		public readonly IntPtr feature;
	}
}
