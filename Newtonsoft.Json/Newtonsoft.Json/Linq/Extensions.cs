using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000102 RID: 258
	public static class Extensions : Object
	{
		// Token: 0x06000CA3 RID: 3235 RVA: 0x00046BA8 File Offset: 0x00044DA8
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 894616, RefRangeEnd = 894627, XrefRangeStart = 894616, XrefRangeEnd = 894616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static U Value<U>(this IEnumerable<JToken> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Extensions.MethodInfoStoreGeneric_Value_Public_Static_U_IEnumerable_1_JToken_0<U>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<U>(intPtr, false, true);
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00046C00 File Offset: 0x00044E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 894627, XrefRangeEnd = 894639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static U Value<T, U>(this IEnumerable<T> value) where T : JToken
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Extensions.MethodInfoStoreGeneric_Value_Public_Static_U_IEnumerable_1_T_0<T, U>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<U>(intPtr, false, true);
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00046C58 File Offset: 0x00044E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 894639, XrefRangeEnd = 894688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static U Convert<T, U>(this T token) where T : JToken
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = token;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref token;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Extensions.MethodInfoStoreGeneric_Convert_Internal_Static_U_T_0<T, U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<U>(intPtr2, false, true);
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00046CEC File Offset: 0x00044EEC
		// Note: this type is marked as 'beforefieldinit'.
		static Extensions()
		{
			Il2CppClassPointerStore<Extensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Linq", "Extensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Extensions>.NativeClassPtr);
			Extensions.NativeMethodInfoPtr_Value_Public_Static_U_IEnumerable_1_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extensions>.NativeClassPtr, 100664932);
			Extensions.NativeMethodInfoPtr_Value_Public_Static_U_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extensions>.NativeClassPtr, 100664933);
			Extensions.NativeMethodInfoPtr_Convert_Internal_Static_U_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extensions>.NativeClassPtr, 100664934);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00002B3B File Offset: 0x00000D3B
		public Extensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeMethodInfoPtr_Value_Public_Static_U_IEnumerable_1_JToken_0;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeMethodInfoPtr_Value_Public_Static_U_IEnumerable_1_T_0;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Internal_Static_U_T_0;

		// Token: 0x02000103 RID: 259
		private sealed class MethodInfoStoreGeneric_Value_Public_Static_U_IEnumerable_1_JToken_0<U>
		{
			// Token: 0x0400099F RID: 2463
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Extensions.NativeMethodInfoPtr_Value_Public_Static_U_IEnumerable_1_JToken_0, Il2CppClassPointerStore<Extensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000104 RID: 260
		private sealed class MethodInfoStoreGeneric_Value_Public_Static_U_IEnumerable_1_T_0<T, U>
		{
			// Token: 0x040009A0 RID: 2464
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Extensions.NativeMethodInfoPtr_Value_Public_Static_U_IEnumerable_1_T_0, Il2CppClassPointerStore<Extensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000105 RID: 261
		private sealed class MethodInfoStoreGeneric_Convert_Internal_Static_U_T_0<T, U>
		{
			// Token: 0x040009A1 RID: 2465
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Extensions.NativeMethodInfoPtr_Convert_Internal_Static_U_T_0, Il2CppClassPointerStore<Extensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr))
			}))));
		}
	}
}
