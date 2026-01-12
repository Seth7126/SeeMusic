using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005A8 RID: 1448
	public static class JitHelpers : Object
	{
		// Token: 0x06004486 RID: 17542 RVA: 0x00171140 File Offset: 0x0016F340
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 894616, RefRangeEnd = 894627, XrefRangeStart = 894616, XrefRangeEnd = 894627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T UnsafeCast<T>(Object o) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JitHelpers.MethodInfoStoreGeneric_UnsafeCast_Internal_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06004487 RID: 17543 RVA: 0x00171198 File Offset: 0x0016F398
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 894616, RefRangeEnd = 894627, XrefRangeStart = 894616, XrefRangeEnd = 894627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int UnsafeEnumCast<T>(T val) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = val;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref val;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JitHelpers.MethodInfoStoreGeneric_UnsafeEnumCast_Internal_Static_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06004488 RID: 17544 RVA: 0x00171230 File Offset: 0x0016F430
		[CallerCount(0)]
		public unsafe static long UnsafeEnumCastLong<T>(T val) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = val;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref val;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JitHelpers.MethodInfoStoreGeneric_UnsafeEnumCastLong_Internal_Static_Int64_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06004489 RID: 17545 RVA: 0x001712C8 File Offset: 0x0016F4C8
		// Note: this type is marked as 'beforefieldinit'.
		static JitHelpers()
		{
			Il2CppClassPointerStore<JitHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "JitHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JitHelpers>.NativeClassPtr);
			JitHelpers.NativeMethodInfoPtr_UnsafeCast_Internal_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JitHelpers>.NativeClassPtr, 100672359);
			JitHelpers.NativeMethodInfoPtr_UnsafeEnumCast_Internal_Static_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JitHelpers>.NativeClassPtr, 100672360);
			JitHelpers.NativeMethodInfoPtr_UnsafeEnumCastLong_Internal_Static_Int64_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JitHelpers>.NativeClassPtr, 100672361);
		}

		// Token: 0x0600448A RID: 17546 RVA: 0x0000215C File Offset: 0x0000035C
		public JitHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003903 RID: 14595
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeCast_Internal_Static_T_Object_0;

		// Token: 0x04003904 RID: 14596
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeEnumCast_Internal_Static_Int32_T_0;

		// Token: 0x04003905 RID: 14597
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeEnumCastLong_Internal_Static_Int64_T_0;

		// Token: 0x020005A9 RID: 1449
		private sealed class MethodInfoStoreGeneric_UnsafeCast_Internal_Static_T_Object_0<T>
		{
			// Token: 0x04003906 RID: 14598
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JitHelpers.NativeMethodInfoPtr_UnsafeCast_Internal_Static_T_Object_0, Il2CppClassPointerStore<JitHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005AA RID: 1450
		private sealed class MethodInfoStoreGeneric_UnsafeEnumCast_Internal_Static_Int32_T_0<T>
		{
			// Token: 0x04003907 RID: 14599
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JitHelpers.NativeMethodInfoPtr_UnsafeEnumCast_Internal_Static_Int32_T_0, Il2CppClassPointerStore<JitHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005AB RID: 1451
		private sealed class MethodInfoStoreGeneric_UnsafeEnumCastLong_Internal_Static_Int64_T_0<T>
		{
			// Token: 0x04003908 RID: 14600
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JitHelpers.NativeMethodInfoPtr_UnsafeEnumCastLong_Internal_Static_Int64_T_0, Il2CppClassPointerStore<JitHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
