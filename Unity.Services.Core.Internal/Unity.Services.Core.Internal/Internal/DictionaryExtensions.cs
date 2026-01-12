using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Unity.Services.Core.Internal
{
	// Token: 0x0200004F RID: 79
	public static class DictionaryExtensions : Object
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x0000A960 File Offset: 0x00008B60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161137, RefRangeEnd = 1161138, XrefRangeStart = 1161119, XrefRangeEnd = 1161137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TDictionary MergeAllowOverride<TDictionary, TKey, TValue>(this TDictionary self, IDictionary<TKey, TValue> dictionary)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TDictionary).IsValueType)
				{
					TDictionary tdictionary = self;
					intPtr = ((tdictionary is string) ? IL2CPP.ManagedStringToIl2Cpp(tdictionary as string) : IL2CPP.Il2CppObjectBaseToPtr(tdictionary as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref self;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dictionary);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DictionaryExtensions.MethodInfoStoreGeneric_MergeAllowOverride_Public_Static_TDictionary_TDictionary_IDictionary_2_TKey_TValue_0<TDictionary, TKey, TValue>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<TDictionary>(intPtr2, false, true);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000AA0C File Offset: 0x00008C0C
		[CallerCount(0)]
		public unsafe static bool ValueEquals<TKey, TValue>(this IDictionary<TKey, TValue> x, IDictionary<TKey, TValue> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictionaryExtensions.MethodInfoStoreGeneric_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_0<TKey, TValue>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000AA7C File Offset: 0x00008C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161138, XrefRangeEnd = 1161166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValueEquals<TKey, TValue, TComparer>(this IDictionary<TKey, TValue> x, IDictionary<TKey, TValue> y, TComparer valueComparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TComparer).IsValueType)
			{
				TComparer tcomparer = valueComparer;
				intPtr = ((tcomparer is string) ? IL2CPP.ManagedStringToIl2Cpp(tcomparer as string) : IL2CPP.Il2CppObjectBaseToPtr(tcomparer as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref valueComparer;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DictionaryExtensions.MethodInfoStoreGeneric_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_TComparer_0<TKey, TValue, TComparer>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000AB44 File Offset: 0x00008D44
		// Note: this type is marked as 'beforefieldinit'.
		static DictionaryExtensions()
		{
			Il2CppClassPointerStore<DictionaryExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "DictionaryExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DictionaryExtensions>.NativeClassPtr);
			DictionaryExtensions.NativeMethodInfoPtr_MergeAllowOverride_Public_Static_TDictionary_TDictionary_IDictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryExtensions>.NativeClassPtr, 100663473);
			DictionaryExtensions.NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryExtensions>.NativeClassPtr, 100663474);
			DictionaryExtensions.NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_TComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryExtensions>.NativeClassPtr, 100663475);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002E68 File Offset: 0x00001068
		public DictionaryExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_MergeAllowOverride_Public_Static_TDictionary_TDictionary_IDictionary_2_TKey_TValue_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_TComparer_0;

		// Token: 0x02000050 RID: 80
		private sealed class MethodInfoStoreGeneric_MergeAllowOverride_Public_Static_TDictionary_TDictionary_IDictionary_2_TKey_TValue_0<TDictionary, TKey, TValue>
		{
			// Token: 0x0400012B RID: 299
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DictionaryExtensions.NativeMethodInfoPtr_MergeAllowOverride_Public_Static_TDictionary_TDictionary_IDictionary_2_TKey_TValue_0, Il2CppClassPointerStore<DictionaryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TDictionary>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000051 RID: 81
		private sealed class MethodInfoStoreGeneric_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_0<TKey, TValue>
		{
			// Token: 0x0400012C RID: 300
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DictionaryExtensions.NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_0, Il2CppClassPointerStore<DictionaryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000052 RID: 82
		private sealed class MethodInfoStoreGeneric_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_TComparer_0<TKey, TValue, TComparer>
		{
			// Token: 0x0400012D RID: 301
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DictionaryExtensions.NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_IDictionary_2_TKey_TValue_IDictionary_2_TKey_TValue_TComparer_0, Il2CppClassPointerStore<DictionaryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComparer>.NativeClassPtr))
			}))));
		}
	}
}
