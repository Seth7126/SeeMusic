using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002B3 RID: 691
	public static class Volatile : Object
	{
		// Token: 0x0600222F RID: 8751 RVA: 0x000C5D2C File Offset: 0x000C3F2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296929, XrefRangeEnd = 1296930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Read(ref bool location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.NativeMethodInfoPtr_Read_Public_Static_Boolean_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x000C5D80 File Offset: 0x000C3F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296930, XrefRangeEnd = 1296931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write(ref bool location, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.NativeMethodInfoPtr_Write_Public_Static_Void_byref_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x000C5DDC File Offset: 0x000C3FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296931, XrefRangeEnd = 1296932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Read(ref int location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.NativeMethodInfoPtr_Read_Public_Static_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x000C5E30 File Offset: 0x000C4030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296932, XrefRangeEnd = 1296933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write(ref int location, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.NativeMethodInfoPtr_Write_Public_Static_Void_byref_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x000C5E8C File Offset: 0x000C408C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296933, XrefRangeEnd = 1296934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Read(ref IntPtr location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.NativeMethodInfoPtr_Read_Public_Static_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x000C5EE0 File Offset: 0x000C40E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Read<T>(ref T location) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(location);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Volatile.MethodInfoStoreGeneric_Read_Public_Static_T_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				location = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x000C5F58 File Offset: 0x000C4158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296934, XrefRangeEnd = 1296936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write<T>(ref T location, T value) where T : class
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(location);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr2 = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref value;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Volatile.MethodInfoStoreGeneric_Write_Public_Static_Void_byref_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			location = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x000C601C File Offset: 0x000C421C
		// Note: this type is marked as 'beforefieldinit'.
		static Volatile()
		{
			Il2CppClassPointerStore<Volatile>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "Volatile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Volatile>.NativeClassPtr);
			Volatile.NativeMethodInfoPtr_Read_Public_Static_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile>.NativeClassPtr, 100668361);
			Volatile.NativeMethodInfoPtr_Write_Public_Static_Void_byref_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile>.NativeClassPtr, 100668362);
			Volatile.NativeMethodInfoPtr_Read_Public_Static_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile>.NativeClassPtr, 100668363);
			Volatile.NativeMethodInfoPtr_Write_Public_Static_Void_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile>.NativeClassPtr, 100668364);
			Volatile.NativeMethodInfoPtr_Read_Public_Static_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile>.NativeClassPtr, 100668365);
			Volatile.NativeMethodInfoPtr_Read_Public_Static_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile>.NativeClassPtr, 100668366);
			Volatile.NativeMethodInfoPtr_Write_Public_Static_Void_byref_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile>.NativeClassPtr, 100668367);
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x0000215C File Offset: 0x0000035C
		public Volatile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002004 RID: 8196
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_Boolean_byref_Boolean_0;

		// Token: 0x04002005 RID: 8197
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_byref_Boolean_Boolean_0;

		// Token: 0x04002006 RID: 8198
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_Int32_byref_Int32_0;

		// Token: 0x04002007 RID: 8199
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_byref_Int32_Int32_0;

		// Token: 0x04002008 RID: 8200
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_IntPtr_byref_IntPtr_0;

		// Token: 0x04002009 RID: 8201
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_T_byref_T_0;

		// Token: 0x0400200A RID: 8202
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_byref_T_T_0;

		// Token: 0x020002B4 RID: 692
		[StructLayout(2)]
		public struct VolatileBoolean
		{
			// Token: 0x06002238 RID: 8760 RVA: 0x000C60D8 File Offset: 0x000C42D8
			// Note: this type is marked as 'beforefieldinit'.
			static VolatileBoolean()
			{
				Il2CppClassPointerStore<Volatile.VolatileBoolean>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Volatile>.NativeClassPtr, "VolatileBoolean");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Volatile.VolatileBoolean>.NativeClassPtr);
				Volatile.VolatileBoolean.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volatile.VolatileBoolean>.NativeClassPtr, "Value");
			}

			// Token: 0x06002239 RID: 8761 RVA: 0x000C610C File Offset: 0x000C430C
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Volatile.VolatileBoolean>.NativeClassPtr, ref this));
			}

			// Token: 0x0400200B RID: 8203
			private static readonly IntPtr NativeFieldInfoPtr_Value;

			// Token: 0x0400200C RID: 8204
			[FieldOffset(0)]
			[MarshalAs(4)]
			public bool Value;
		}

		// Token: 0x020002B5 RID: 693
		[StructLayout(2)]
		public struct VolatileInt32
		{
			// Token: 0x0600223A RID: 8762 RVA: 0x000C611E File Offset: 0x000C431E
			// Note: this type is marked as 'beforefieldinit'.
			static VolatileInt32()
			{
				Il2CppClassPointerStore<Volatile.VolatileInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Volatile>.NativeClassPtr, "VolatileInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Volatile.VolatileInt32>.NativeClassPtr);
				Volatile.VolatileInt32.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volatile.VolatileInt32>.NativeClassPtr, "Value");
			}

			// Token: 0x0600223B RID: 8763 RVA: 0x000C6152 File Offset: 0x000C4352
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Volatile.VolatileInt32>.NativeClassPtr, ref this));
			}

			// Token: 0x0400200D RID: 8205
			private static readonly IntPtr NativeFieldInfoPtr_Value;

			// Token: 0x0400200E RID: 8206
			[FieldOffset(0)]
			public int Value;
		}

		// Token: 0x020002B6 RID: 694
		[StructLayout(2)]
		public struct VolatileIntPtr
		{
			// Token: 0x0600223C RID: 8764 RVA: 0x000C6164 File Offset: 0x000C4364
			// Note: this type is marked as 'beforefieldinit'.
			static VolatileIntPtr()
			{
				Il2CppClassPointerStore<Volatile.VolatileIntPtr>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Volatile>.NativeClassPtr, "VolatileIntPtr");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Volatile.VolatileIntPtr>.NativeClassPtr);
				Volatile.VolatileIntPtr.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volatile.VolatileIntPtr>.NativeClassPtr, "Value");
			}

			// Token: 0x0600223D RID: 8765 RVA: 0x000C6198 File Offset: 0x000C4398
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Volatile.VolatileIntPtr>.NativeClassPtr, ref this));
			}

			// Token: 0x0400200F RID: 8207
			private static readonly IntPtr NativeFieldInfoPtr_Value;

			// Token: 0x04002010 RID: 8208
			[FieldOffset(0)]
			public IntPtr Value;
		}

		// Token: 0x020002B7 RID: 695
		public sealed class VolatileObject : ValueType
		{
			// Token: 0x0600223E RID: 8766 RVA: 0x000C61AA File Offset: 0x000C43AA
			// Note: this type is marked as 'beforefieldinit'.
			static VolatileObject()
			{
				Il2CppClassPointerStore<Volatile.VolatileObject>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Volatile>.NativeClassPtr, "VolatileObject");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Volatile.VolatileObject>.NativeClassPtr);
				Volatile.VolatileObject.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volatile.VolatileObject>.NativeClassPtr, "Value");
			}

			// Token: 0x0600223F RID: 8767 RVA: 0x00007B0B File Offset: 0x00005D0B
			public VolatileObject(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002240 RID: 8768 RVA: 0x000C61DE File Offset: 0x000C43DE
			public VolatileObject()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Volatile.VolatileObject>.NativeClassPtr))
			{
			}

			// Token: 0x170006A0 RID: 1696
			// (get) Token: 0x06002241 RID: 8769 RVA: 0x000C61F0 File Offset: 0x000C43F0
			// (set) Token: 0x06002242 RID: 8770 RVA: 0x000C6224 File Offset: 0x000C4424
			public unsafe Object Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volatile.VolatileObject.NativeFieldInfoPtr_Value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volatile.VolatileObject.NativeFieldInfoPtr_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002011 RID: 8209
			private static readonly IntPtr NativeFieldInfoPtr_Value;
		}

		// Token: 0x020002B8 RID: 696
		private sealed class MethodInfoStoreGeneric_Read_Public_Static_T_byref_T_0<T>
		{
			// Token: 0x04002012 RID: 8210
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Volatile.NativeMethodInfoPtr_Read_Public_Static_T_byref_T_0, Il2CppClassPointerStore<Volatile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020002B9 RID: 697
		private sealed class MethodInfoStoreGeneric_Write_Public_Static_Void_byref_T_T_0<T>
		{
			// Token: 0x04002013 RID: 8211
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Volatile.NativeMethodInfoPtr_Write_Public_Static_Void_byref_T_T_0, Il2CppClassPointerStore<Volatile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
