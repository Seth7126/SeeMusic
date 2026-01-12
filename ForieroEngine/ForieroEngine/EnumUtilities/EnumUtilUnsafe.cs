using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Reflection;

namespace ForieroEngine.EnumUtilities
{
	// Token: 0x0200005D RID: 93
	public class EnumUtilUnsafe<E> : Object
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x00011504 File Offset: 0x0000F704
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnumUtilUnsafe()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<E>.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00011550 File Offset: 0x0000F750
		[CallerCount(0)]
		public unsafe static Type GetUnderlyingType<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetUnderlyingType_Public_Static_Type_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00011598 File Offset: 0x0000F798
		[CallerCount(0)]
		public unsafe static string GetName<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetName_Public_Static_String_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0001162C File Offset: 0x0000F82C
		[CallerCount(0)]
		public unsafe static T Parse<T>(string value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_Parse_Public_Static_T_String_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00011684 File Offset: 0x0000F884
		[CallerCount(0)]
		public unsafe static T Parse<T>(string value, bool ignoreCase) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_Parse_Public_Static_T_String_Boolean_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000116EC File Offset: 0x0000F8EC
		[CallerCount(0)]
		public unsafe static Il2CppArrayBase<T> GetValues<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetValues_Public_Static_Il2CppArrayBase_1_T_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00011728 File Offset: 0x0000F928
		[CallerCount(0)]
		public unsafe static Il2CppStringArray GetNames<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetNames_Public_Static_Il2CppStringArray_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00011770 File Offset: 0x0000F970
		[CallerCount(0)]
		public unsafe static bool TryParse<T>(string value, out T result) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref result;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_TryParse_Public_Static_Boolean_String_byref_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				result = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0001182C File Offset: 0x0000FA2C
		[CallerCount(0)]
		public unsafe static bool TryParse<T>(string value, bool ignoreCase, out T result) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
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
				intPtr2 = ref result;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_TryParse_Public_Static_Boolean_String_Boolean_byref_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				result = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x000118FC File Offset: 0x0000FAFC
		[CallerCount(0)]
		public unsafe static T BitwiseOr<T>(T left, T right) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = left;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref left;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = right;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref right;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_BitwiseOr_Public_Static_T_T_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x000119E8 File Offset: 0x0000FBE8
		[CallerCount(0)]
		public unsafe static T BitwiseAnd<T>(T left, T right) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = left;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref left;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = right;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref right;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_BitwiseAnd_Public_Static_T_T_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00011AD4 File Offset: 0x0000FCD4
		[CallerCount(0)]
		public unsafe static T BitwiseExclusiveOr<T>(T left, T right) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = left;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref left;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = right;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref right;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_BitwiseExclusiveOr_Public_Static_T_T_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00011BC0 File Offset: 0x0000FDC0
		[CallerCount(0)]
		public unsafe static T BitwiseNot<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_BitwiseNot_Public_Static_T_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00011C54 File Offset: 0x0000FE54
		[CallerCount(0)]
		public unsafe static bool HasFlag<T>(T value, T flag) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = flag;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref flag;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_HasFlag_Public_Static_Boolean_T_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00011D40 File Offset: 0x0000FF40
		[CallerCount(0)]
		public unsafe static T SetFlag<T>(T value, T flag) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = flag;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref flag;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_SetFlag_Public_Static_T_T_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00011E2C File Offset: 0x0001002C
		[CallerCount(0)]
		public unsafe static T UnsetFlag<T>(T value, T flag) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = flag;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref flag;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_UnsetFlag_Public_Static_T_T_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00011F18 File Offset: 0x00010118
		[CallerCount(0)]
		public unsafe static T ToggleFlag<T>(T value, T flag) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = flag;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref flag;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToggleFlag_Public_Static_T_T_T_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00012004 File Offset: 0x00010204
		[CallerCount(0)]
		public unsafe static T ToggleFlag<T>(T value, T flag, bool flagSet) where T : E, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = flag;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref flag;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flagSet;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToggleFlag_Public_Static_T_T_T_Boolean_0.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00012100 File Offset: 0x00010300
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00012198 File Offset: 0x00010398
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(string name) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_String_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000121F0 File Offset: 0x000103F0
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(sbyte value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_SByte_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00012244 File Offset: 0x00010444
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(byte value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Byte_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00012298 File Offset: 0x00010498
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(ushort value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_UInt16_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x000122EC File Offset: 0x000104EC
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(short value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Int16_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00012340 File Offset: 0x00010540
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(int value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Int32_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00012394 File Offset: 0x00010594
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(uint value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_UInt32_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000123E8 File Offset: 0x000105E8
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(long value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Int64_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001243C File Offset: 0x0001063C
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(ulong value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_UInt64_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00012490 File Offset: 0x00010690
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(float value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Single_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x000124E4 File Offset: 0x000106E4
		[CallerCount(0)]
		public unsafe static bool IsDefined<T>(double value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Double_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00012538 File Offset: 0x00010738
		[CallerCount(0)]
		public unsafe static T FromByte<T>(byte value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromByte_Public_Static_T_Byte_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00012588 File Offset: 0x00010788
		[CallerCount(0)]
		public unsafe static T FromSByte<T>(sbyte value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromSByte_Public_Static_T_SByte_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000125D8 File Offset: 0x000107D8
		[CallerCount(0)]
		public unsafe static T FromInt16<T>(short value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromInt16_Public_Static_T_Int16_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00012628 File Offset: 0x00010828
		[CallerCount(0)]
		public unsafe static T FromUInt16<T>(ushort value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromUInt16_Public_Static_T_UInt16_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00012678 File Offset: 0x00010878
		[CallerCount(0)]
		public unsafe static T FromInt32<T>(int value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromInt32_Public_Static_T_Int32_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000126C8 File Offset: 0x000108C8
		[CallerCount(0)]
		public unsafe static T FromUInt32<T>(uint value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromUInt32_Public_Static_T_UInt32_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00012718 File Offset: 0x00010918
		[CallerCount(0)]
		public unsafe static T FromInt64<T>(long value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromInt64_Public_Static_T_Int64_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00012768 File Offset: 0x00010968
		[CallerCount(0)]
		public unsafe static T FromUInt64<T>(ulong value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromUInt64_Public_Static_T_UInt64_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000127B8 File Offset: 0x000109B8
		[CallerCount(0)]
		public unsafe static T FromSingle<T>(float value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromSingle_Public_Static_T_Single_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00012808 File Offset: 0x00010A08
		[CallerCount(0)]
		public unsafe static T FromDouble<T>(double value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_FromDouble_Public_Static_T_Double_0.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00012858 File Offset: 0x00010A58
		[CallerCount(0)]
		public unsafe static byte ToByte<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToByte_Public_Static_Byte_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000128F0 File Offset: 0x00010AF0
		[CallerCount(0)]
		public unsafe static sbyte ToSByte<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToSByte_Public_Static_SByte_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00012988 File Offset: 0x00010B88
		[CallerCount(0)]
		public unsafe static short ToInt16<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToInt16_Public_Static_Int16_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00012A20 File Offset: 0x00010C20
		[CallerCount(0)]
		public unsafe static ushort ToUInt16<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToUInt16_Public_Static_UInt16_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00012AB8 File Offset: 0x00010CB8
		[CallerCount(0)]
		public unsafe static int ToInt32<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToInt32_Public_Static_Int32_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012B50 File Offset: 0x00010D50
		[CallerCount(0)]
		public unsafe static uint ToUInt32<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToUInt32_Public_Static_UInt32_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00012BE8 File Offset: 0x00010DE8
		[CallerCount(0)]
		public unsafe static long ToInt64<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToInt64_Public_Static_Int64_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00012C80 File Offset: 0x00010E80
		[CallerCount(0)]
		public unsafe static ulong ToUInt64<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToUInt64_Public_Static_UInt64_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012D18 File Offset: 0x00010F18
		[CallerCount(0)]
		public unsafe static float ToSingle<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToSingle_Public_Static_Single_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00012DB0 File Offset: 0x00010FB0
		[CallerCount(0)]
		public unsafe static double ToDouble<T>(T value) where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_ToDouble_Public_Static_Double_T_0.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00012E48 File Offset: 0x00011048
		[CallerCount(0)]
		public unsafe static Y GetAttribute<Y, T>() where Y : Attribute where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<Y>.MethodInfoStoreGeneric_GetAttribute_Public_Static_Y_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<Y>(intPtr, false, true);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00012E88 File Offset: 0x00011088
		[CallerCount(0)]
		public unsafe static IEnumerable<Y> GetAttributes<Y, T>() where Y : Attribute where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<Y>.MethodInfoStoreGeneric_GetAttributes_Public_Static_IEnumerable_1_Y_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Y>>(intPtr3) : null;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00012ED0 File Offset: 0x000110D0
		[CallerCount(0)]
		public unsafe static Y GetAttribute<Y, T>(T value) where Y : Attribute where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<Y>.MethodInfoStoreGeneric_GetAttribute_Public_Static_Y_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<Y>(intPtr2, false, true);
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00012F64 File Offset: 0x00011164
		[CallerCount(0)]
		public unsafe static IEnumerable<Y> GetAttributes<Y, T>(T value) where Y : Attribute where T : E, new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<Y>.MethodInfoStoreGeneric_GetAttributes_Public_Static_IEnumerable_1_Y_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<IEnumerable<Y>>(intPtr4) : null;
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00013000 File Offset: 0x00011200
		[CallerCount(0)]
		public unsafe static bool HasAttribute<Y, T>() where Y : Attribute where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<Y>.MethodInfoStoreGeneric_HasAttribute_Public_Static_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00013044 File Offset: 0x00011244
		[CallerCount(0)]
		public unsafe static bool HasFlagsAttribute<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_HasFlagsAttribute_Public_Static_Boolean_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00013088 File Offset: 0x00011288
		[CallerCount(0)]
		public unsafe static Il2CppReferenceArray<FieldInfo> GetEnumFields<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetEnumFields_Public_Static_Il2CppReferenceArray_1_FieldInfo_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FieldInfo>>(intPtr3) : null;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000130D0 File Offset: 0x000112D0
		[CallerCount(0)]
		public unsafe static IReadOnlyDictionary<T, DescriptionAttribute> GetValueDescription<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetValueDescription_Public_Static_IReadOnlyDictionary_2_T_DescriptionAttribute_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<T, DescriptionAttribute>>(intPtr3) : null;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00013118 File Offset: 0x00011318
		[CallerCount(0)]
		public unsafe static IReadOnlyDictionary<T, NameAttribute<DescriptionAttribute>> GetValueNameDescription<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetValueNameDescription_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_DescriptionAttribute_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<T, NameAttribute<DescriptionAttribute>>>(intPtr3) : null;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00013160 File Offset: 0x00011360
		[CallerCount(0)]
		public unsafe static IReadOnlyDictionary<T, Tuple<string, IEnumerable<Attribute>>> GetValueNameAttributes<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetValueNameAttributes_Public_Static_IReadOnlyDictionary_2_T_Tuple_2_String_IEnumerable_1_Attribute_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<T, Tuple<string, IEnumerable<Attribute>>>>(intPtr3) : null;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000131A8 File Offset: 0x000113A8
		[CallerCount(0)]
		public unsafe static IReadOnlyDictionary<string, ValueAttribute<T, Y>> GetNameValueAttribute<T, Y>() where T : E, new() where Y : Attribute
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetNameValueAttribute_Public_Static_IReadOnlyDictionary_2_String_ValueAttribute_2_T_Y_0<Y>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, ValueAttribute<T, Y>>>(intPtr3) : null;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000131F0 File Offset: 0x000113F0
		[CallerCount(0)]
		public unsafe static IReadOnlyDictionary<T, NameAttribute<Y>> GetValueNameAttribute<T, Y>() where T : E, new() where Y : Attribute
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetValueNameAttribute_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_Y_0<Y>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<T, NameAttribute<Y>>>(intPtr3) : null;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00013238 File Offset: 0x00011438
		[CallerCount(0)]
		public unsafe static IReadOnlyDictionary<T, Y> GetValueAttribute<T, Y>() where T : E, new() where Y : Attribute
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetValueAttribute_Public_Static_IReadOnlyDictionary_2_T_Y_0<Y>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<T, Y>>(intPtr3) : null;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00013280 File Offset: 0x00011480
		[CallerCount(0)]
		public unsafe static IReadOnlyDictionary<string, T> GetNameValue<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetNameValue_Public_Static_IReadOnlyDictionary_2_String_T_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, T>>(intPtr3) : null;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000132C8 File Offset: 0x000114C8
		[CallerCount(0)]
		public unsafe static IReadOnlyDictionary<T, string> GetValueName<T>() where T : E, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilUnsafe<T>.MethodInfoStoreGeneric_GetValueName_Public_Static_IReadOnlyDictionary_2_T_String_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<T, string>>(intPtr3) : null;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00013310 File Offset: 0x00011510
		// Note: this type is marked as 'beforefieldinit'.
		static EnumUtilUnsafe()
		{
			Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.EnumUtilities", "EnumUtilUnsafe`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<E>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663642);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetUnderlyingType_Public_Static_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663643);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetName_Public_Static_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663644);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_Parse_Public_Static_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663645);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_Parse_Public_Static_T_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663646);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetValues_Public_Static_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663647);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetNames_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663648);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663649);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663650);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_BitwiseOr_Public_Static_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663651);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_BitwiseAnd_Public_Static_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663652);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_BitwiseExclusiveOr_Public_Static_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663653);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_BitwiseNot_Public_Static_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663654);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_HasFlag_Public_Static_Boolean_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663655);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_SetFlag_Public_Static_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663656);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_UnsetFlag_Public_Static_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663657);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToggleFlag_Public_Static_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663658);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToggleFlag_Public_Static_T_T_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663659);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663660);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663661);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663662);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663663);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663664);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663665);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663666);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663667);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663668);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663669);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663670);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663671);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromByte_Public_Static_T_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663672);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromSByte_Public_Static_T_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663673);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromInt16_Public_Static_T_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663674);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromUInt16_Public_Static_T_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663675);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromInt32_Public_Static_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663676);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromUInt32_Public_Static_T_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663677);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromInt64_Public_Static_T_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663678);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromUInt64_Public_Static_T_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663679);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromSingle_Public_Static_T_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663680);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_FromDouble_Public_Static_T_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663681);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToByte_Public_Static_Byte_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663682);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663683);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663684);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663685);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663686);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663687);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663688);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663689);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToSingle_Public_Static_Single_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663690);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_ToDouble_Public_Static_Double_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663691);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetAttribute_Public_Static_Y_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663692);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetAttributes_Public_Static_IEnumerable_1_Y_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663693);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetAttribute_Public_Static_Y_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663694);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetAttributes_Public_Static_IEnumerable_1_Y_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663695);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_HasAttribute_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663696);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_HasFlagsAttribute_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663697);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetEnumFields_Public_Static_Il2CppReferenceArray_1_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663698);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetValueDescription_Public_Static_IReadOnlyDictionary_2_T_DescriptionAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663699);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetValueNameDescription_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_DescriptionAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663700);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetValueNameAttributes_Public_Static_IReadOnlyDictionary_2_T_Tuple_2_String_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663701);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetNameValueAttribute_Public_Static_IReadOnlyDictionary_2_String_ValueAttribute_2_T_Y_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663702);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetValueNameAttribute_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_Y_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663703);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetValueAttribute_Public_Static_IReadOnlyDictionary_2_T_Y_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663704);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetNameValue_Public_Static_IReadOnlyDictionary_2_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663705);
			EnumUtilUnsafe<E>.NativeMethodInfoPtr_GetValueName_Public_Static_IReadOnlyDictionary_2_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilUnsafe<E>>.NativeClassPtr, 100663706);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00004557 File Offset: 0x00002757
		public EnumUtilUnsafe(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_GetUnderlyingType_Public_Static_Type_0;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Static_String_T_0;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_T_String_0;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_T_String_Boolean_0;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Static_Il2CppArrayBase_1_T_0;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeMethodInfoPtr_GetNames_Public_Static_Il2CppStringArray_0;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_T_0;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Boolean_byref_T_0;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeMethodInfoPtr_BitwiseOr_Public_Static_T_T_T_0;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeMethodInfoPtr_BitwiseAnd_Public_Static_T_T_T_0;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeMethodInfoPtr_BitwiseExclusiveOr_Public_Static_T_T_T_0;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr_BitwiseNot_Public_Static_T_T_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_HasFlag_Public_Static_Boolean_T_T_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_SetFlag_Public_Static_T_T_T_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr_UnsetFlag_Public_Static_T_T_T_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr_ToggleFlag_Public_Static_T_T_T_0;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeMethodInfoPtr_ToggleFlag_Public_Static_T_T_T_Boolean_0;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_T_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_String_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_SByte_0;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Byte_0;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt16_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int16_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int32_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt32_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int64_0;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt64_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Single_0;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Double_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_FromByte_Public_Static_T_Byte_0;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeMethodInfoPtr_FromSByte_Public_Static_T_SByte_0;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr_FromInt16_Public_Static_T_Int16_0;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeMethodInfoPtr_FromUInt16_Public_Static_T_UInt16_0;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeMethodInfoPtr_FromInt32_Public_Static_T_Int32_0;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeMethodInfoPtr_FromUInt32_Public_Static_T_UInt32_0;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeMethodInfoPtr_FromInt64_Public_Static_T_Int64_0;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeMethodInfoPtr_FromUInt64_Public_Static_T_UInt64_0;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeMethodInfoPtr_FromSingle_Public_Static_T_Single_0;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr_FromDouble_Public_Static_T_Double_0;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_T_0;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_T_0;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_T_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_T_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_T_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_T_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_T_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_T_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_T_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_T_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Static_Y_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_IEnumerable_1_Y_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Static_Y_T_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_IEnumerable_1_Y_T_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_HasAttribute_Public_Static_Boolean_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_HasFlagsAttribute_Public_Static_Boolean_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumFields_Public_Static_Il2CppReferenceArray_1_FieldInfo_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_GetValueDescription_Public_Static_IReadOnlyDictionary_2_T_DescriptionAttribute_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_GetValueNameDescription_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_DescriptionAttribute_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_GetValueNameAttributes_Public_Static_IReadOnlyDictionary_2_T_Tuple_2_String_IEnumerable_1_Attribute_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_GetNameValueAttribute_Public_Static_IReadOnlyDictionary_2_String_ValueAttribute_2_T_Y_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_GetValueNameAttribute_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_Y_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_GetValueAttribute_Public_Static_IReadOnlyDictionary_2_T_Y_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_GetNameValue_Public_Static_IReadOnlyDictionary_2_String_T_0;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeMethodInfoPtr_GetValueName_Public_Static_IReadOnlyDictionary_2_T_String_0;

		// Token: 0x0200005E RID: 94
		private sealed class MethodInfoStoreGeneric_GetUnderlyingType_Public_Static_Type_0
		{
			// Token: 0x040002B7 RID: 695
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetUnderlyingType_Public_Static_Type_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005F RID: 95
		private sealed class MethodInfoStoreGeneric_GetName_Public_Static_String_T_0
		{
			// Token: 0x040002B8 RID: 696
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetName_Public_Static_String_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000060 RID: 96
		private sealed class MethodInfoStoreGeneric_Parse_Public_Static_T_String_0
		{
			// Token: 0x040002B9 RID: 697
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_Parse_Public_Static_T_String_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000061 RID: 97
		private sealed class MethodInfoStoreGeneric_Parse_Public_Static_T_String_Boolean_0
		{
			// Token: 0x040002BA RID: 698
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_Parse_Public_Static_T_String_Boolean_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000062 RID: 98
		private sealed class MethodInfoStoreGeneric_GetValues_Public_Static_Il2CppArrayBase_1_T_0
		{
			// Token: 0x040002BB RID: 699
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetValues_Public_Static_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000063 RID: 99
		private sealed class MethodInfoStoreGeneric_GetNames_Public_Static_Il2CppStringArray_0
		{
			// Token: 0x040002BC RID: 700
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetNames_Public_Static_Il2CppStringArray_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000064 RID: 100
		private sealed class MethodInfoStoreGeneric_TryParse_Public_Static_Boolean_String_byref_T_0
		{
			// Token: 0x040002BD RID: 701
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000065 RID: 101
		private sealed class MethodInfoStoreGeneric_TryParse_Public_Static_Boolean_String_Boolean_byref_T_0
		{
			// Token: 0x040002BE RID: 702
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Boolean_byref_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000066 RID: 102
		private sealed class MethodInfoStoreGeneric_BitwiseOr_Public_Static_T_T_T_0
		{
			// Token: 0x040002BF RID: 703
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_BitwiseOr_Public_Static_T_T_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000067 RID: 103
		private sealed class MethodInfoStoreGeneric_BitwiseAnd_Public_Static_T_T_T_0
		{
			// Token: 0x040002C0 RID: 704
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_BitwiseAnd_Public_Static_T_T_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000068 RID: 104
		private sealed class MethodInfoStoreGeneric_BitwiseExclusiveOr_Public_Static_T_T_T_0
		{
			// Token: 0x040002C1 RID: 705
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_BitwiseExclusiveOr_Public_Static_T_T_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000069 RID: 105
		private sealed class MethodInfoStoreGeneric_BitwiseNot_Public_Static_T_T_0
		{
			// Token: 0x040002C2 RID: 706
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_BitwiseNot_Public_Static_T_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006A RID: 106
		private sealed class MethodInfoStoreGeneric_HasFlag_Public_Static_Boolean_T_T_0
		{
			// Token: 0x040002C3 RID: 707
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_HasFlag_Public_Static_Boolean_T_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006B RID: 107
		private sealed class MethodInfoStoreGeneric_SetFlag_Public_Static_T_T_T_0
		{
			// Token: 0x040002C4 RID: 708
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_SetFlag_Public_Static_T_T_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006C RID: 108
		private sealed class MethodInfoStoreGeneric_UnsetFlag_Public_Static_T_T_T_0
		{
			// Token: 0x040002C5 RID: 709
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_UnsetFlag_Public_Static_T_T_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006D RID: 109
		private sealed class MethodInfoStoreGeneric_ToggleFlag_Public_Static_T_T_T_0
		{
			// Token: 0x040002C6 RID: 710
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToggleFlag_Public_Static_T_T_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006E RID: 110
		private sealed class MethodInfoStoreGeneric_ToggleFlag_Public_Static_T_T_T_Boolean_0
		{
			// Token: 0x040002C7 RID: 711
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToggleFlag_Public_Static_T_T_T_Boolean_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006F RID: 111
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_T_0
		{
			// Token: 0x040002C8 RID: 712
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000070 RID: 112
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_String_0
		{
			// Token: 0x040002C9 RID: 713
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_String_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000071 RID: 113
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_SByte_0
		{
			// Token: 0x040002CA RID: 714
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_SByte_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000072 RID: 114
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Byte_0
		{
			// Token: 0x040002CB RID: 715
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Byte_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000073 RID: 115
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_UInt16_0
		{
			// Token: 0x040002CC RID: 716
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt16_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000074 RID: 116
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Int16_0
		{
			// Token: 0x040002CD RID: 717
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int16_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000075 RID: 117
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Int32_0
		{
			// Token: 0x040002CE RID: 718
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int32_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000076 RID: 118
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_UInt32_0
		{
			// Token: 0x040002CF RID: 719
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt32_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000077 RID: 119
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Int64_0
		{
			// Token: 0x040002D0 RID: 720
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Int64_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000078 RID: 120
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_UInt64_0
		{
			// Token: 0x040002D1 RID: 721
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_UInt64_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000079 RID: 121
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Single_0
		{
			// Token: 0x040002D2 RID: 722
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Single_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007A RID: 122
		private sealed class MethodInfoStoreGeneric_IsDefined_Public_Static_Boolean_Double_0
		{
			// Token: 0x040002D3 RID: 723
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_Double_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007B RID: 123
		private sealed class MethodInfoStoreGeneric_FromByte_Public_Static_T_Byte_0
		{
			// Token: 0x040002D4 RID: 724
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromByte_Public_Static_T_Byte_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007C RID: 124
		private sealed class MethodInfoStoreGeneric_FromSByte_Public_Static_T_SByte_0
		{
			// Token: 0x040002D5 RID: 725
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromSByte_Public_Static_T_SByte_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007D RID: 125
		private sealed class MethodInfoStoreGeneric_FromInt16_Public_Static_T_Int16_0
		{
			// Token: 0x040002D6 RID: 726
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromInt16_Public_Static_T_Int16_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007E RID: 126
		private sealed class MethodInfoStoreGeneric_FromUInt16_Public_Static_T_UInt16_0
		{
			// Token: 0x040002D7 RID: 727
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromUInt16_Public_Static_T_UInt16_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007F RID: 127
		private sealed class MethodInfoStoreGeneric_FromInt32_Public_Static_T_Int32_0
		{
			// Token: 0x040002D8 RID: 728
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromInt32_Public_Static_T_Int32_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000080 RID: 128
		private sealed class MethodInfoStoreGeneric_FromUInt32_Public_Static_T_UInt32_0
		{
			// Token: 0x040002D9 RID: 729
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromUInt32_Public_Static_T_UInt32_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000081 RID: 129
		private sealed class MethodInfoStoreGeneric_FromInt64_Public_Static_T_Int64_0
		{
			// Token: 0x040002DA RID: 730
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromInt64_Public_Static_T_Int64_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000082 RID: 130
		private sealed class MethodInfoStoreGeneric_FromUInt64_Public_Static_T_UInt64_0
		{
			// Token: 0x040002DB RID: 731
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromUInt64_Public_Static_T_UInt64_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000083 RID: 131
		private sealed class MethodInfoStoreGeneric_FromSingle_Public_Static_T_Single_0
		{
			// Token: 0x040002DC RID: 732
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromSingle_Public_Static_T_Single_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000084 RID: 132
		private sealed class MethodInfoStoreGeneric_FromDouble_Public_Static_T_Double_0
		{
			// Token: 0x040002DD RID: 733
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_FromDouble_Public_Static_T_Double_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000085 RID: 133
		private sealed class MethodInfoStoreGeneric_ToByte_Public_Static_Byte_T_0
		{
			// Token: 0x040002DE RID: 734
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToByte_Public_Static_Byte_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000086 RID: 134
		private sealed class MethodInfoStoreGeneric_ToSByte_Public_Static_SByte_T_0
		{
			// Token: 0x040002DF RID: 735
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000087 RID: 135
		private sealed class MethodInfoStoreGeneric_ToInt16_Public_Static_Int16_T_0
		{
			// Token: 0x040002E0 RID: 736
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000088 RID: 136
		private sealed class MethodInfoStoreGeneric_ToUInt16_Public_Static_UInt16_T_0
		{
			// Token: 0x040002E1 RID: 737
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000089 RID: 137
		private sealed class MethodInfoStoreGeneric_ToInt32_Public_Static_Int32_T_0
		{
			// Token: 0x040002E2 RID: 738
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008A RID: 138
		private sealed class MethodInfoStoreGeneric_ToUInt32_Public_Static_UInt32_T_0
		{
			// Token: 0x040002E3 RID: 739
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008B RID: 139
		private sealed class MethodInfoStoreGeneric_ToInt64_Public_Static_Int64_T_0
		{
			// Token: 0x040002E4 RID: 740
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008C RID: 140
		private sealed class MethodInfoStoreGeneric_ToUInt64_Public_Static_UInt64_T_0
		{
			// Token: 0x040002E5 RID: 741
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008D RID: 141
		private sealed class MethodInfoStoreGeneric_ToSingle_Public_Static_Single_T_0
		{
			// Token: 0x040002E6 RID: 742
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToSingle_Public_Static_Single_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008E RID: 142
		private sealed class MethodInfoStoreGeneric_ToDouble_Public_Static_Double_T_0
		{
			// Token: 0x040002E7 RID: 743
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_ToDouble_Public_Static_Double_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008F RID: 143
		private sealed class MethodInfoStoreGeneric_GetAttribute_Public_Static_Y_0<T>
		{
			// Token: 0x040002E8 RID: 744
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<Y>.NativeMethodInfoPtr_GetAttribute_Public_Static_Y_0, Il2CppClassPointerStore<EnumUtilUnsafe<Y>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000090 RID: 144
		private sealed class MethodInfoStoreGeneric_GetAttributes_Public_Static_IEnumerable_1_Y_0<T>
		{
			// Token: 0x040002E9 RID: 745
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<Y>.NativeMethodInfoPtr_GetAttributes_Public_Static_IEnumerable_1_Y_0, Il2CppClassPointerStore<EnumUtilUnsafe<Y>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000091 RID: 145
		private sealed class MethodInfoStoreGeneric_GetAttribute_Public_Static_Y_T_0<T>
		{
			// Token: 0x040002EA RID: 746
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<Y>.NativeMethodInfoPtr_GetAttribute_Public_Static_Y_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<Y>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000092 RID: 146
		private sealed class MethodInfoStoreGeneric_GetAttributes_Public_Static_IEnumerable_1_Y_T_0<T>
		{
			// Token: 0x040002EB RID: 747
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<Y>.NativeMethodInfoPtr_GetAttributes_Public_Static_IEnumerable_1_Y_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<Y>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000093 RID: 147
		private sealed class MethodInfoStoreGeneric_HasAttribute_Public_Static_Boolean_0<T>
		{
			// Token: 0x040002EC RID: 748
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<Y>.NativeMethodInfoPtr_HasAttribute_Public_Static_Boolean_0, Il2CppClassPointerStore<EnumUtilUnsafe<Y>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000094 RID: 148
		private sealed class MethodInfoStoreGeneric_HasFlagsAttribute_Public_Static_Boolean_0
		{
			// Token: 0x040002ED RID: 749
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_HasFlagsAttribute_Public_Static_Boolean_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000095 RID: 149
		private sealed class MethodInfoStoreGeneric_GetEnumFields_Public_Static_Il2CppReferenceArray_1_FieldInfo_0
		{
			// Token: 0x040002EE RID: 750
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetEnumFields_Public_Static_Il2CppReferenceArray_1_FieldInfo_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000096 RID: 150
		private sealed class MethodInfoStoreGeneric_GetValueDescription_Public_Static_IReadOnlyDictionary_2_T_DescriptionAttribute_0
		{
			// Token: 0x040002EF RID: 751
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetValueDescription_Public_Static_IReadOnlyDictionary_2_T_DescriptionAttribute_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000097 RID: 151
		private sealed class MethodInfoStoreGeneric_GetValueNameDescription_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_DescriptionAttribute_0
		{
			// Token: 0x040002F0 RID: 752
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetValueNameDescription_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_DescriptionAttribute_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000098 RID: 152
		private sealed class MethodInfoStoreGeneric_GetValueNameAttributes_Public_Static_IReadOnlyDictionary_2_T_Tuple_2_String_IEnumerable_1_Attribute_0
		{
			// Token: 0x040002F1 RID: 753
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetValueNameAttributes_Public_Static_IReadOnlyDictionary_2_T_Tuple_2_String_IEnumerable_1_Attribute_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_GetNameValueAttribute_Public_Static_IReadOnlyDictionary_2_String_ValueAttribute_2_T_Y_0<Y>
		{
			// Token: 0x040002F2 RID: 754
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetNameValueAttribute_Public_Static_IReadOnlyDictionary_2_String_ValueAttribute_2_T_Y_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200009A RID: 154
		private sealed class MethodInfoStoreGeneric_GetValueNameAttribute_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_Y_0<Y>
		{
			// Token: 0x040002F3 RID: 755
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetValueNameAttribute_Public_Static_IReadOnlyDictionary_2_T_NameAttribute_1_Y_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200009B RID: 155
		private sealed class MethodInfoStoreGeneric_GetValueAttribute_Public_Static_IReadOnlyDictionary_2_T_Y_0<Y>
		{
			// Token: 0x040002F4 RID: 756
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetValueAttribute_Public_Static_IReadOnlyDictionary_2_T_Y_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200009C RID: 156
		private sealed class MethodInfoStoreGeneric_GetNameValue_Public_Static_IReadOnlyDictionary_2_String_T_0
		{
			// Token: 0x040002F5 RID: 757
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetNameValue_Public_Static_IReadOnlyDictionary_2_String_T_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009D RID: 157
		private sealed class MethodInfoStoreGeneric_GetValueName_Public_Static_IReadOnlyDictionary_2_T_String_0
		{
			// Token: 0x040002F6 RID: 758
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumUtilUnsafe<T>.NativeMethodInfoPtr_GetValueName_Public_Static_IReadOnlyDictionary_2_T_String_0, Il2CppClassPointerStore<EnumUtilUnsafe<T>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
