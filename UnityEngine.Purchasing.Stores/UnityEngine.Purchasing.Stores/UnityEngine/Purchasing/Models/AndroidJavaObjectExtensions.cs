using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Purchasing.Utils;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000EC RID: 236
	public static class AndroidJavaObjectExtensions : Object
	{
		// Token: 0x0600088A RID: 2186 RVA: 0x000280D8 File Offset: 0x000262D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1069981, RefRangeEnd = 1069985, XrefRangeStart = 1069963, XrefRangeEnd = 1069981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<T> Enumerate<T>(this AndroidJavaObject androidJavaList)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(androidJavaList);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectExtensions.MethodInfoStoreGeneric_Enumerate_Internal_Static_IEnumerable_1_T_AndroidJavaObject_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00028138 File Offset: 0x00026338
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1069989, RefRangeEnd = 1069991, XrefRangeStart = 1069985, XrefRangeEnd = 1069989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<IAndroidJavaObjectWrapper> EnumerateAndWrap(this AndroidJavaObject androidJavaList)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(androidJavaList);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectExtensions.NativeMethodInfoPtr_EnumerateAndWrap_Internal_Static_IEnumerable_1_IAndroidJavaObjectWrapper_AndroidJavaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IAndroidJavaObjectWrapper>>(intPtr3) : null;
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00028198 File Offset: 0x00026398
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1070010, RefRangeEnd = 1070012, XrefRangeStart = 1069991, XrefRangeEnd = 1070010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<IAndroidJavaObjectWrapper> Wrap(this IEnumerable<AndroidJavaObject> androidJavaList)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(androidJavaList);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectExtensions.NativeMethodInfoPtr_Wrap_Internal_Static_IEnumerable_1_IAndroidJavaObjectWrapper_IEnumerable_1_AndroidJavaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IAndroidJavaObjectWrapper>>(intPtr3) : null;
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x000281F8 File Offset: 0x000263F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070012, XrefRangeEnd = 1070017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IAndroidJavaObjectWrapper Wrap(this AndroidJavaObject androidJavaObject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(androidJavaObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectExtensions.NativeMethodInfoPtr_Wrap_Internal_Static_IAndroidJavaObjectWrapper_AndroidJavaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAndroidJavaObjectWrapper>(intPtr3) : null;
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00028258 File Offset: 0x00026458
		// Note: this type is marked as 'beforefieldinit'.
		static AndroidJavaObjectExtensions()
		{
			Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "AndroidJavaObjectExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr);
			AndroidJavaObjectExtensions.NativeMethodInfoPtr_Enumerate_Internal_Static_IEnumerable_1_T_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr, 100664126);
			AndroidJavaObjectExtensions.NativeMethodInfoPtr_EnumerateAndWrap_Internal_Static_IEnumerable_1_IAndroidJavaObjectWrapper_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr, 100664127);
			AndroidJavaObjectExtensions.NativeMethodInfoPtr_Wrap_Internal_Static_IEnumerable_1_IAndroidJavaObjectWrapper_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr, 100664128);
			AndroidJavaObjectExtensions.NativeMethodInfoPtr_Wrap_Internal_Static_IAndroidJavaObjectWrapper_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr, 100664129);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00002510 File Offset: 0x00000710
		public AndroidJavaObjectExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400057F RID: 1407
		private static readonly IntPtr NativeMethodInfoPtr_Enumerate_Internal_Static_IEnumerable_1_T_AndroidJavaObject_0;

		// Token: 0x04000580 RID: 1408
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateAndWrap_Internal_Static_IEnumerable_1_IAndroidJavaObjectWrapper_AndroidJavaObject_0;

		// Token: 0x04000581 RID: 1409
		private static readonly IntPtr NativeMethodInfoPtr_Wrap_Internal_Static_IEnumerable_1_IAndroidJavaObjectWrapper_IEnumerable_1_AndroidJavaObject_0;

		// Token: 0x04000582 RID: 1410
		private static readonly IntPtr NativeMethodInfoPtr_Wrap_Internal_Static_IAndroidJavaObjectWrapper_AndroidJavaObject_0;

		// Token: 0x020000ED RID: 237
		[ObfuscatedName("UnityEngine.Purchasing.Models.AndroidJavaObjectExtensions/<>c__DisplayClass0_0`1")]
		public sealed class __c__DisplayClass0_0<T> : Object
		{
			// Token: 0x06000890 RID: 2192 RVA: 0x000282D8 File Offset: 0x000264D8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass0_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000891 RID: 2193 RVA: 0x00028324 File Offset: 0x00026524
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069948, XrefRangeEnd = 1069958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _Enumerate_b__0(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>.NativeMethodInfoPtr__Enumerate_b__0_Internal_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x06000892 RID: 2194 RVA: 0x00028384 File Offset: 0x00026584
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass0_0()
			{
				Il2CppClassPointerStore<AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr, "<>c__DisplayClass0_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>>.NativeClassPtr);
				AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>.NativeFieldInfoPtr_androidJavaList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>>.NativeClassPtr, "androidJavaList");
				AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>>.NativeClassPtr, 100664130);
				AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>.NativeMethodInfoPtr__Enumerate_b__0_Internal_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>>.NativeClassPtr, 100664131);
			}

			// Token: 0x06000893 RID: 2195 RVA: 0x00002510 File Offset: 0x00000710
			public __c__DisplayClass0_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000212 RID: 530
			// (get) Token: 0x06000894 RID: 2196 RVA: 0x00028428 File Offset: 0x00026628
			// (set) Token: 0x06000895 RID: 2197 RVA: 0x0002845C File Offset: 0x0002665C
			public unsafe AndroidJavaObject androidJavaList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>.NativeFieldInfoPtr_androidJavaList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AndroidJavaObjectExtensions.__c__DisplayClass0_0<T>.NativeFieldInfoPtr_androidJavaList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000583 RID: 1411
			private static readonly IntPtr NativeFieldInfoPtr_androidJavaList;

			// Token: 0x04000584 RID: 1412
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000585 RID: 1413
			private static readonly IntPtr NativeMethodInfoPtr__Enumerate_b__0_Internal_T_Int32_0;
		}

		// Token: 0x020000EE RID: 238
		[ObfuscatedName("UnityEngine.Purchasing.Models.AndroidJavaObjectExtensions/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique : Object
		{
			// Token: 0x06000896 RID: 2198 RVA: 0x00028484 File Offset: 0x00026684
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000897 RID: 2199 RVA: 0x000284D0 File Offset: 0x000266D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069958, XrefRangeEnd = 1069963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAndroidJavaObjectWrapper _Wrap_b__2_0(AndroidJavaObject javaObject)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(javaObject);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeMethodInfoPtr__Wrap_b__2_0_Internal_IAndroidJavaObjectWrapper_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAndroidJavaObjectWrapper>(intPtr3) : null;
				}
			}

			// Token: 0x06000898 RID: 2200 RVA: 0x00028540 File Offset: 0x00026740
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique()
			{
				Il2CppClassPointerStore<AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique>.NativeClassPtr);
				AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique>.NativeClassPtr, "<>9");
				AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique>.NativeClassPtr, "<>9__2_0");
				AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique>.NativeClassPtr, 100664133);
				AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeMethodInfoPtr__Wrap_b__2_0_Internal_IAndroidJavaObjectWrapper_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique>.NativeClassPtr, 100664134);
			}

			// Token: 0x06000899 RID: 2201 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000213 RID: 531
			// (get) Token: 0x0600089A RID: 2202 RVA: 0x000285BC File Offset: 0x000267BC
			// (set) Token: 0x0600089B RID: 2203 RVA: 0x000285E7 File Offset: 0x000267E7
			public unsafe static AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000214 RID: 532
			// (get) Token: 0x0600089C RID: 2204 RVA: 0x000285FC File Offset: 0x000267FC
			// (set) Token: 0x0600089D RID: 2205 RVA: 0x00028627 File Offset: 0x00026827
			public unsafe static Func<AndroidJavaObject, IAndroidJavaObjectWrapper> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<AndroidJavaObject, IAndroidJavaObjectWrapper>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AndroidJavaObjectExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2AnIAUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000586 RID: 1414
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000587 RID: 1415
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x04000588 RID: 1416
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000589 RID: 1417
			private static readonly IntPtr NativeMethodInfoPtr__Wrap_b__2_0_Internal_IAndroidJavaObjectWrapper_AndroidJavaObject_0;
		}

		// Token: 0x020000EF RID: 239
		private sealed class MethodInfoStoreGeneric_Enumerate_Internal_Static_IEnumerable_1_T_AndroidJavaObject_0<T>
		{
			// Token: 0x0400058A RID: 1418
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObjectExtensions.NativeMethodInfoPtr_Enumerate_Internal_Static_IEnumerable_1_T_AndroidJavaObject_0, Il2CppClassPointerStore<AndroidJavaObjectExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
