using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace NatML
{
	// Token: 0x02000016 RID: 22
	public class MLModel : Object
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000060E4 File Offset: 0x000042E4
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0000613C File Offset: 0x0000433C
		public unsafe Il2CppReferenceArray<MLFeatureType> inputs
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLModel.NativeMethodInfoPtr_get_inputs_Public_get_Il2CppReferenceArray_1_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MLFeatureType>>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLModel.NativeMethodInfoPtr_set_inputs_Protected_set_Void_Il2CppReferenceArray_1_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00006198 File Offset: 0x00004398
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000061F0 File Offset: 0x000043F0
		public unsafe Il2CppReferenceArray<MLFeatureType> outputs
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLModel.NativeMethodInfoPtr_get_outputs_Public_get_Il2CppReferenceArray_1_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MLFeatureType>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLModel.NativeMethodInfoPtr_set_outputs_Protected_set_Void_Il2CppReferenceArray_1_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000624C File Offset: 0x0000444C
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000062A4 File Offset: 0x000044A4
		public unsafe IReadOnlyDictionary<string, string> metadata
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLModel.NativeMethodInfoPtr_get_metadata_Public_get_IReadOnlyDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, string>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLModel.NativeMethodInfoPtr_set_metadata_Protected_set_Void_IReadOnlyDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00006300 File Offset: 0x00004500
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLModel.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006350 File Offset: 0x00004550
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLModel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLModel.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000639C File Offset: 0x0000459C
		// Note: this type is marked as 'beforefieldinit'.
		static MLModel()
		{
			Il2CppClassPointerStore<MLModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLModel>.NativeClassPtr);
			MLModel.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_MLFeatureType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLModel>.NativeClassPtr, "<inputs>k__BackingField");
			MLModel.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_MLFeatureType_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLModel>.NativeClassPtr, "<outputs>k__BackingField");
			MLModel.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLModel>.NativeClassPtr, "<metadata>k__BackingField");
			MLModel.NativeMethodInfoPtr_get_inputs_Public_get_Il2CppReferenceArray_1_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModel>.NativeClassPtr, 100663370);
			MLModel.NativeMethodInfoPtr_set_inputs_Protected_set_Void_Il2CppReferenceArray_1_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModel>.NativeClassPtr, 100663371);
			MLModel.NativeMethodInfoPtr_get_outputs_Public_get_Il2CppReferenceArray_1_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModel>.NativeClassPtr, 100663372);
			MLModel.NativeMethodInfoPtr_set_outputs_Protected_set_Void_Il2CppReferenceArray_1_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModel>.NativeClassPtr, 100663373);
			MLModel.NativeMethodInfoPtr_get_metadata_Public_get_IReadOnlyDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModel>.NativeClassPtr, 100663374);
			MLModel.NativeMethodInfoPtr_set_metadata_Protected_set_Void_IReadOnlyDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModel>.NativeClassPtr, 100663375);
			MLModel.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModel>.NativeClassPtr, 100663376);
			MLModel.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModel>.NativeClassPtr, 100663377);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00002833 File Offset: 0x00000A33
		public MLModel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000105 RID: 261 RVA: 0x000064A8 File Offset: 0x000046A8
		// (set) Token: 0x06000106 RID: 262 RVA: 0x000064DC File Offset: 0x000046DC
		public unsafe Il2CppReferenceArray<MLFeatureType> field_Private_Il2CppReferenceArray_1_MLFeatureType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModel.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_MLFeatureType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MLFeatureType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModel.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_MLFeatureType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00006504 File Offset: 0x00004704
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00006538 File Offset: 0x00004738
		public unsafe Il2CppReferenceArray<MLFeatureType> field_Private_Il2CppReferenceArray_1_MLFeatureType_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModel.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_MLFeatureType_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MLFeatureType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModel.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_MLFeatureType_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00006560 File Offset: 0x00004760
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00006594 File Offset: 0x00004794
		public unsafe IReadOnlyDictionary<string, string> field_Private_IReadOnlyDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModel.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModel.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_MLFeatureType_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_MLFeatureType_1;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_get_inputs_Public_get_Il2CppReferenceArray_1_MLFeatureType_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_set_inputs_Protected_set_Void_Il2CppReferenceArray_1_MLFeatureType_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_get_outputs_Public_get_Il2CppReferenceArray_1_MLFeatureType_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_set_outputs_Protected_set_Void_Il2CppReferenceArray_1_MLFeatureType_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_get_metadata_Public_get_IReadOnlyDictionary_2_String_String_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_set_metadata_Protected_set_Void_IReadOnlyDictionary_2_String_String_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
