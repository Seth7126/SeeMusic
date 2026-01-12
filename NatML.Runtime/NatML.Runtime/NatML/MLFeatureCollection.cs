using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace NatML
{
	// Token: 0x02000014 RID: 20
	public sealed class MLFeatureCollection<TFeature> : ValueType
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00005A90 File Offset: 0x00003C90
		public unsafe int Count
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 629950, RefRangeEnd = 629972, XrefRangeStart = 629950, XrefRangeEnd = 629972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureCollection<TFeature>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000047 RID: 71
		public unsafe TFeature this[int index]
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1120432, RefRangeEnd = 1120434, XrefRangeStart = 1120432, XrefRangeEnd = 1120432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureCollection<TFeature>.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TFeature_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TFeature>(intPtr, false, true);
				}
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005B4C File Offset: 0x00003D4C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLFeatureCollection(Il2CppArrayBase<TFeature> features)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(features);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureCollection<TFeature>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TFeature_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005BB4 File Offset: 0x00003DB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120437, RefRangeEnd = 1120439, XrefRangeStart = 1120434, XrefRangeEnd = 1120437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureCollection<TFeature>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005BFC File Offset: 0x00003DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120439, XrefRangeEnd = 1120443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<TFeature> System_Collections_Generic_IEnumerable_TFeature__GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureCollection<TFeature>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TFeature__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TFeature_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TFeature>>(intPtr3) : null;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00005C58 File Offset: 0x00003E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120443, XrefRangeEnd = 1120445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureCollection<TFeature>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00005CB4 File Offset: 0x00003EB4
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Il2CppArrayBase<TFeature>(MLFeatureCollection<TFeature> collection)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(collection));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureCollection<TFeature>.NativeMethodInfoPtr_op_Implicit_Public_Static_Il2CppArrayBase_1_TFeature_MLFeatureCollection_1_TFeature_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<TFeature>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005D0C File Offset: 0x00003F0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1120447, RefRangeEnd = 1120448, XrefRangeStart = 1120445, XrefRangeEnd = 1120447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator MLFeatureCollection<TFeature>(Il2CppArrayBase<TFeature> features)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(features);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureCollection<TFeature>.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeatureCollection_1_TFeature_Il2CppArrayBase_1_TFeature_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MLFeatureCollection<TFeature>(intPtr);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005D60 File Offset: 0x00003F60
		// Note: this type is marked as 'beforefieldinit'.
		static MLFeatureCollection()
		{
			Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLFeatureCollection`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TFeature>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr);
			MLFeatureCollection<TFeature>.NativeFieldInfoPtr_features = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, "features");
			MLFeatureCollection<TFeature>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, 100663360);
			MLFeatureCollection<TFeature>.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TFeature_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, 100663361);
			MLFeatureCollection<TFeature>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, 100663362);
			MLFeatureCollection<TFeature>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, 100663363);
			MLFeatureCollection<TFeature>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TFeature__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, 100663364);
			MLFeatureCollection<TFeature>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, 100663365);
			MLFeatureCollection<TFeature>.NativeMethodInfoPtr_op_Implicit_Public_Static_Il2CppArrayBase_1_TFeature_MLFeatureCollection_1_TFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, 100663366);
			MLFeatureCollection<TFeature>.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeatureCollection_1_TFeature_Il2CppArrayBase_1_TFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr, 100663367);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00004243 File Offset: 0x00002443
		public MLFeatureCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00005E7F File Offset: 0x0000407F
		public MLFeatureCollection()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLFeatureCollection<TFeature>>.NativeClassPtr))
		{
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00005E94 File Offset: 0x00004094
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00005EBD File Offset: 0x000040BD
		public unsafe Il2CppArrayBase<TFeature> features
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLFeatureCollection<TFeature>.NativeFieldInfoPtr_features);
				return Il2CppArrayBase<TFeature>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLFeatureCollection<TFeature>.NativeFieldInfoPtr_features), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeFieldInfoPtr_features;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TFeature_Int32_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TFeature_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TFeature__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TFeature_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Il2CppArrayBase_1_TFeature_MLFeatureCollection_1_TFeature_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeatureCollection_1_TFeature_Il2CppArrayBase_1_TFeature_0;
	}
}
