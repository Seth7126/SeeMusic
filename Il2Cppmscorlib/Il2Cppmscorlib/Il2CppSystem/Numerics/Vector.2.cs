using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Numerics
{
	// Token: 0x02000657 RID: 1623
	public static class Vector : Object
	{
		// Token: 0x06004C31 RID: 19505 RVA: 0x0019DE64 File Offset: 0x0019C064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347541, XrefRangeEnd = 1347543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector<T> Equals<T>(Vector<T> left, Vector<T> right) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector.MethodInfoStoreGeneric_Equals_Public_Static_Vector_1_T_Vector_1_T_Vector_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Vector<T>(intPtr);
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x06004C32 RID: 19506 RVA: 0x0019DEDC File Offset: 0x0019C0DC
		public unsafe static bool IsHardwareAccelerated
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector.NativeMethodInfoPtr_get_IsHardwareAccelerated_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C33 RID: 19507 RVA: 0x0019DF20 File Offset: 0x0019C120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347543, XrefRangeEnd = 1347545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector<ulong> AsVectorUInt64<T>(Vector<T> value) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector.MethodInfoStoreGeneric_AsVectorUInt64_Public_Static_Vector_1_UInt64_Vector_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Vector<ulong>(intPtr);
			}
		}

		// Token: 0x06004C34 RID: 19508 RVA: 0x0019DF78 File Offset: 0x0019C178
		// Note: this type is marked as 'beforefieldinit'.
		static Vector()
		{
			Il2CppClassPointerStore<Vector>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Numerics", "Vector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Vector>.NativeClassPtr);
			Vector.NativeMethodInfoPtr_Equals_Public_Static_Vector_1_T_Vector_1_T_Vector_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector>.NativeClassPtr, 100673561);
			Vector.NativeMethodInfoPtr_get_IsHardwareAccelerated_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector>.NativeClassPtr, 100673562);
			Vector.NativeMethodInfoPtr_AsVectorUInt64_Public_Static_Vector_1_UInt64_Vector_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector>.NativeClassPtr, 100673563);
		}

		// Token: 0x06004C35 RID: 19509 RVA: 0x0000215C File Offset: 0x0000035C
		public Vector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004070 RID: 16496
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Static_Vector_1_T_Vector_1_T_Vector_1_T_0;

		// Token: 0x04004071 RID: 16497
		private static readonly IntPtr NativeMethodInfoPtr_get_IsHardwareAccelerated_Public_Static_get_Boolean_0;

		// Token: 0x04004072 RID: 16498
		private static readonly IntPtr NativeMethodInfoPtr_AsVectorUInt64_Public_Static_Vector_1_UInt64_Vector_1_T_0;

		// Token: 0x02000658 RID: 1624
		private sealed class MethodInfoStoreGeneric_Equals_Public_Static_Vector_1_T_Vector_1_T_Vector_1_T_0<T>
		{
			// Token: 0x04004073 RID: 16499
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Vector.NativeMethodInfoPtr_Equals_Public_Static_Vector_1_T_Vector_1_T_Vector_1_T_0, Il2CppClassPointerStore<Vector>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000659 RID: 1625
		private sealed class MethodInfoStoreGeneric_AsVectorUInt64_Public_Static_Vector_1_UInt64_Vector_1_T_0<T>
		{
			// Token: 0x04004074 RID: 16500
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Vector.NativeMethodInfoPtr_AsVectorUInt64_Public_Static_Vector_1_UInt64_Vector_1_T_0, Il2CppClassPointerStore<Vector>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
