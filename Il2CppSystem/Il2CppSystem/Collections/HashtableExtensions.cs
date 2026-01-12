using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Collections
{
	// Token: 0x0200030D RID: 781
	public static class HashtableExtensions : Object
	{
		// Token: 0x06002CD2 RID: 11474 RVA: 0x000E1068 File Offset: 0x000DF268
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 615496, RefRangeEnd = 615500, XrefRangeStart = 615496, XrefRangeEnd = 615496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetValue<T>(this Hashtable table, Object key, out T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref value;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(HashtableExtensions.MethodInfoStoreGeneric_TryGetValue_Public_Static_Boolean_Hashtable_Object_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				value = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000E113C File Offset: 0x000DF33C
		// Note: this type is marked as 'beforefieldinit'.
		static HashtableExtensions()
		{
			Il2CppClassPointerStore<HashtableExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Collections", "HashtableExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashtableExtensions>.NativeClassPtr);
			HashtableExtensions.NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Hashtable_Object_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashtableExtensions>.NativeClassPtr, 100668695);
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x0000257C File Offset: 0x0000077C
		public HashtableExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040022F5 RID: 8949
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Hashtable_Object_byref_T_0;

		// Token: 0x0200030E RID: 782
		private sealed class MethodInfoStoreGeneric_TryGetValue_Public_Static_Boolean_Hashtable_Object_byref_T_0<T>
		{
			// Token: 0x040022F6 RID: 8950
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HashtableExtensions.NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Hashtable_Object_byref_T_0, Il2CppClassPointerStore<HashtableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
