using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000728 RID: 1832
	public static class CollectionExtensions : Object
	{
		// Token: 0x06005A42 RID: 23106 RVA: 0x001EAB78 File Offset: 0x001E8D78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 849580, RefRangeEnd = 849583, XrefRangeStart = 849580, XrefRangeEnd = 849583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TValue GetValueOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dictionary, TKey key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dictionary);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TKey).IsValueType)
			{
				TKey tkey = key;
				intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref key;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CollectionExtensions.MethodInfoStoreGeneric_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_0<TKey, TValue>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<TValue>(intPtr2, false, true);
		}

		// Token: 0x06005A43 RID: 23107 RVA: 0x001EAC24 File Offset: 0x001E8E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364383, XrefRangeEnd = 1364385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TValue GetValueOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dictionary);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TKey).IsValueType)
			{
				TKey tkey = key;
				intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref key;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TValue).IsValueType)
			{
				TValue tvalue = defaultValue;
				intPtr2 = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref defaultValue;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CollectionExtensions.MethodInfoStoreGeneric_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_TValue_0<TKey, TValue>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<TValue>(intPtr3, false, true);
		}

		// Token: 0x06005A44 RID: 23108 RVA: 0x001EAD28 File Offset: 0x001E8F28
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionExtensions()
		{
			Il2CppClassPointerStore<CollectionExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "CollectionExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionExtensions>.NativeClassPtr);
			CollectionExtensions.NativeMethodInfoPtr_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionExtensions>.NativeClassPtr, 100675393);
			CollectionExtensions.NativeMethodInfoPtr_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionExtensions>.NativeClassPtr, 100675394);
		}

		// Token: 0x06005A45 RID: 23109 RVA: 0x0000215C File Offset: 0x0000035C
		public CollectionExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004BA5 RID: 19365
		private static readonly IntPtr NativeMethodInfoPtr_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_0;

		// Token: 0x04004BA6 RID: 19366
		private static readonly IntPtr NativeMethodInfoPtr_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_TValue_0;

		// Token: 0x02000729 RID: 1833
		private sealed class MethodInfoStoreGeneric_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_0<TKey, TValue>
		{
			// Token: 0x04004BA7 RID: 19367
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionExtensions.NativeMethodInfoPtr_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_0, Il2CppClassPointerStore<CollectionExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200072A RID: 1834
		private sealed class MethodInfoStoreGeneric_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_TValue_0<TKey, TValue>
		{
			// Token: 0x04004BA8 RID: 19368
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionExtensions.NativeMethodInfoPtr_GetValueOrDefault_Public_Static_TValue_IReadOnlyDictionary_2_TKey_TValue_TKey_TValue_0, Il2CppClassPointerStore<CollectionExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}
	}
}
