using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x0200002A RID: 42
	public static class ObjectExtensions : Object
	{
		// Token: 0x06000166 RID: 358 RVA: 0x00008A94 File Offset: 0x00006C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144621, XrefRangeEnd = 1144625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasProperty(this Object obj, string propertyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectExtensions.NativeMethodInfoPtr_HasProperty_Public_Static_Boolean_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00008B04 File Offset: 0x00006D04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144629, RefRangeEnd = 1144630, XrefRangeStart = 1144625, XrefRangeEnd = 1144629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T TryGetPropertyValue<T>(this Object obj, string propertyName, T defaultValue = default(T))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultValue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultValue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectExtensions.MethodInfoStoreGeneric_TryGetPropertyValue_Public_Static_T_Object_String_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00008BC8 File Offset: 0x00006DC8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectExtensions()
		{
			Il2CppClassPointerStore<ObjectExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "ObjectExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectExtensions>.NativeClassPtr);
			ObjectExtensions.NativeMethodInfoPtr_HasProperty_Public_Static_Boolean_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectExtensions>.NativeClassPtr, 100663451);
			ObjectExtensions.NativeMethodInfoPtr_TryGetPropertyValue_Public_Static_T_Object_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectExtensions>.NativeClassPtr, 100663452);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00002BBC File Offset: 0x00000DBC
		public ObjectExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_HasProperty_Public_Static_Boolean_Object_String_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_TryGetPropertyValue_Public_Static_T_Object_String_T_0;

		// Token: 0x0200002B RID: 43
		private sealed class MethodInfoStoreGeneric_TryGetPropertyValue_Public_Static_T_Object_String_T_0<T>
		{
			// Token: 0x040000ED RID: 237
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectExtensions.NativeMethodInfoPtr_TryGetPropertyValue_Public_Static_T_Object_String_T_0, Il2CppClassPointerStore<ObjectExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
