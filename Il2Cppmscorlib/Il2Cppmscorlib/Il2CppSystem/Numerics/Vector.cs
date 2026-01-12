using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Numerics
{
	// Token: 0x02000655 RID: 1621
	public sealed class Vector<T> : ValueType where T : new()
	{
		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06004C09 RID: 19465 RVA: 0x0019D0AC File Offset: 0x0019B2AC
		public unsafe static int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1345437, XrefRangeEnd = 1345441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_get_Count_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06004C0A RID: 19466 RVA: 0x0019D0F0 File Offset: 0x0019B2F0
		public unsafe static Vector<T> Zero
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1345441, XrefRangeEnd = 1345446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_get_Zero_Public_Static_get_Vector_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Vector<T>(intPtr);
			}
		}

		// Token: 0x06004C0B RID: 19467 RVA: 0x0019D12C File Offset: 0x0019B32C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1345446, XrefRangeEnd = 1345527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InitializeCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_InitializeCount_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C0C RID: 19468 RVA: 0x0019D170 File Offset: 0x0019B370
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1346133, RefRangeEnd = 1346135, XrefRangeStart = 1345527, XrefRangeEnd = 1346133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector(T value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr))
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr__ctor_Public_Void_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06004C0D RID: 19469 RVA: 0x0019D218 File Offset: 0x0019B418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1346135, XrefRangeEnd = 1346140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector(void* dataPointer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataPointer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr__ctor_Internal_Void_ptr_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C0E RID: 19470 RVA: 0x0019D280 File Offset: 0x0019B480
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1346281, RefRangeEnd = 1346283, XrefRangeStart = 1346140, XrefRangeEnd = 1346281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector(void* dataPointer, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataPointer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr__ctor_Internal_Void_ptr_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C0F RID: 19471 RVA: 0x0019D2FC File Offset: 0x0019B4FC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 722967, RefRangeEnd = 722978, XrefRangeStart = 722967, XrefRangeEnd = 722978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector(ref Register existingRegister)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &existingRegister;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr__ctor_Private_Void_byref_Register_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700124A RID: 4682
		public unsafe T this[int index]
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 1346429, RefRangeEnd = 1346451, XrefRangeStart = 1346283, XrefRangeEnd = 1346429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}
		}

		// Token: 0x06004C11 RID: 19473 RVA: 0x0019D3C4 File Offset: 0x0019B5C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1346451, XrefRangeEnd = 1346461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C12 RID: 19474 RVA: 0x0019D430 File Offset: 0x0019B630
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1346543, RefRangeEnd = 1346547, XrefRangeStart = 1346461, XrefRangeEnd = 1346543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Vector<T> other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Vector_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C13 RID: 19475 RVA: 0x0019D4A4 File Offset: 0x0019B6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1346547, XrefRangeEnd = 1346646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C14 RID: 19476 RVA: 0x0019D4FC File Offset: 0x0019B6FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1346646, XrefRangeEnd = 1346657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004C15 RID: 19477 RVA: 0x0019D54C File Offset: 0x0019B74C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1346698, RefRangeEnd = 1346699, XrefRangeStart = 1346657, XrefRangeEnd = 1346698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider formatProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004C16 RID: 19478 RVA: 0x0019D5CC File Offset: 0x0019B7CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1346699, XrefRangeEnd = 1346704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Vector<T> left, Vector<T> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector_1_T_Vector_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C17 RID: 19479 RVA: 0x0019D648 File Offset: 0x0019B848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1346704, XrefRangeEnd = 1346709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Vector<T> left, Vector<T> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector_1_T_Vector_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C18 RID: 19480 RVA: 0x0019D6C4 File Offset: 0x0019B8C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1346709, XrefRangeEnd = 1346712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Vector<ulong>(Vector<T> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_op_Explicit_Public_Static_Vector_1_UInt64_Vector_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Vector<ulong>(intPtr);
			}
		}

		// Token: 0x06004C19 RID: 19481 RVA: 0x0019D71C File Offset: 0x0019B91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1346712, XrefRangeEnd = 1347125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector<T> Equals(Vector<T> left, Vector<T> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_Equals_Internal_Static_Vector_1_T_Vector_1_T_Vector_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Vector<T>(intPtr);
		}

		// Token: 0x06004C1A RID: 19482 RVA: 0x0019D794 File Offset: 0x0019B994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347125, XrefRangeEnd = 1347259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ScalarEquals(T left, T right)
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
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_ScalarEquals_Private_Static_Boolean_T_T_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06004C1B RID: 19483 RVA: 0x0019D880 File Offset: 0x0019BA80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347259, XrefRangeEnd = 1347400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetOneValue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_GetOneValue_Private_Static_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06004C1C RID: 19484 RVA: 0x0019D8C0 File Offset: 0x0019BAC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347400, XrefRangeEnd = 1347541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetAllBitsSetValue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector<T>.NativeMethodInfoPtr_GetAllBitsSetValue_Private_Static_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06004C1D RID: 19485 RVA: 0x0019D900 File Offset: 0x0019BB00
		// Note: this type is marked as 'beforefieldinit'.
		static Vector()
		{
			Il2CppClassPointerStore<Vector<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Numerics", "Vector`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr);
			Vector<T>.NativeFieldInfoPtr_register = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, "register");
			Vector<T>.NativeFieldInfoPtr_s_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, "s_count");
			Vector<T>.NativeFieldInfoPtr_s_zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, "s_zero");
			Vector<T>.NativeFieldInfoPtr_s_one = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, "s_one");
			Vector<T>.NativeFieldInfoPtr_s_allOnes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, "s_allOnes");
			Vector<T>.NativeMethodInfoPtr_get_Count_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673540);
			Vector<T>.NativeMethodInfoPtr_get_Zero_Public_Static_get_Vector_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673541);
			Vector<T>.NativeMethodInfoPtr_InitializeCount_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673542);
			Vector<T>.NativeMethodInfoPtr__ctor_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673543);
			Vector<T>.NativeMethodInfoPtr__ctor_Internal_Void_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673544);
			Vector<T>.NativeMethodInfoPtr__ctor_Internal_Void_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673545);
			Vector<T>.NativeMethodInfoPtr__ctor_Private_Void_byref_Register_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673546);
			Vector<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673547);
			Vector<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673548);
			Vector<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Vector_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673549);
			Vector<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673550);
			Vector<T>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673551);
			Vector<T>.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673552);
			Vector<T>.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector_1_T_Vector_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673553);
			Vector<T>.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector_1_T_Vector_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673554);
			Vector<T>.NativeMethodInfoPtr_op_Explicit_Public_Static_Vector_1_UInt64_Vector_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673555);
			Vector<T>.NativeMethodInfoPtr_Equals_Internal_Static_Vector_1_T_Vector_1_T_Vector_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673556);
			Vector<T>.NativeMethodInfoPtr_ScalarEquals_Private_Static_Boolean_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673557);
			Vector<T>.NativeMethodInfoPtr_GetOneValue_Private_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673558);
			Vector<T>.NativeMethodInfoPtr_GetAllBitsSetValue_Private_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, 100673559);
		}

		// Token: 0x06004C1E RID: 19486 RVA: 0x00007B0B File Offset: 0x00005D0B
		public Vector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004C1F RID: 19487 RVA: 0x0019DB5F File Offset: 0x0019BD5F
		public Vector()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x06004C20 RID: 19488 RVA: 0x0019DB74 File Offset: 0x0019BD74
		// (set) Token: 0x06004C21 RID: 19489 RVA: 0x0019DB9C File Offset: 0x0019BD9C
		public unsafe Register register
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Vector<T>.NativeFieldInfoPtr_register);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Vector<T>.NativeFieldInfoPtr_register)) = value;
			}
		}

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06004C22 RID: 19490 RVA: 0x0019DBC0 File Offset: 0x0019BDC0
		// (set) Token: 0x06004C23 RID: 19491 RVA: 0x0019DBDE File Offset: 0x0019BDDE
		public unsafe static int s_count
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Vector<T>.NativeFieldInfoPtr_s_count, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector<T>.NativeFieldInfoPtr_s_count, (void*)(&value));
			}
		}

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x06004C24 RID: 19492 RVA: 0x0019DBF0 File Offset: 0x0019BDF0
		// (set) Token: 0x06004C25 RID: 19493 RVA: 0x0019DC33 File Offset: 0x0019BE33
		public unsafe static Vector<T> s_zero
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Vector<T>.NativeFieldInfoPtr_s_zero, intPtr);
				return new Vector<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector<T>.NativeFieldInfoPtr_s_zero, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x06004C26 RID: 19494 RVA: 0x0019DC50 File Offset: 0x0019BE50
		// (set) Token: 0x06004C27 RID: 19495 RVA: 0x0019DC93 File Offset: 0x0019BE93
		public unsafe static Vector<T> s_one
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Vector<T>.NativeFieldInfoPtr_s_one, intPtr);
				return new Vector<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector<T>.NativeFieldInfoPtr_s_one, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06004C28 RID: 19496 RVA: 0x0019DCB0 File Offset: 0x0019BEB0
		// (set) Token: 0x06004C29 RID: 19497 RVA: 0x0019DCF3 File Offset: 0x0019BEF3
		public unsafe static Vector<T> s_allOnes
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Vector<T>.NativeFieldInfoPtr_s_allOnes, intPtr);
				return new Vector<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector<T>.NativeFieldInfoPtr_s_allOnes, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x04004055 RID: 16469
		private static readonly IntPtr NativeFieldInfoPtr_register;

		// Token: 0x04004056 RID: 16470
		private static readonly IntPtr NativeFieldInfoPtr_s_count;

		// Token: 0x04004057 RID: 16471
		private static readonly IntPtr NativeFieldInfoPtr_s_zero;

		// Token: 0x04004058 RID: 16472
		private static readonly IntPtr NativeFieldInfoPtr_s_one;

		// Token: 0x04004059 RID: 16473
		private static readonly IntPtr NativeFieldInfoPtr_s_allOnes;

		// Token: 0x0400405A RID: 16474
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Static_get_Int32_0;

		// Token: 0x0400405B RID: 16475
		private static readonly IntPtr NativeMethodInfoPtr_get_Zero_Public_Static_get_Vector_1_T_0;

		// Token: 0x0400405C RID: 16476
		private static readonly IntPtr NativeMethodInfoPtr_InitializeCount_Private_Static_Int32_0;

		// Token: 0x0400405D RID: 16477
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_T_0;

		// Token: 0x0400405E RID: 16478
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ptr_Void_0;

		// Token: 0x0400405F RID: 16479
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ptr_Void_Int32_0;

		// Token: 0x04004060 RID: 16480
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_byref_Register_0;

		// Token: 0x04004061 RID: 16481
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0;

		// Token: 0x04004062 RID: 16482
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04004063 RID: 16483
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Vector_1_T_0;

		// Token: 0x04004064 RID: 16484
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04004065 RID: 16485
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04004066 RID: 16486
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x04004067 RID: 16487
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector_1_T_Vector_1_T_0;

		// Token: 0x04004068 RID: 16488
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector_1_T_Vector_1_T_0;

		// Token: 0x04004069 RID: 16489
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Vector_1_UInt64_Vector_1_T_0;

		// Token: 0x0400406A RID: 16490
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Internal_Static_Vector_1_T_Vector_1_T_Vector_1_T_0;

		// Token: 0x0400406B RID: 16491
		private static readonly IntPtr NativeMethodInfoPtr_ScalarEquals_Private_Static_Boolean_T_T_0;

		// Token: 0x0400406C RID: 16492
		private static readonly IntPtr NativeMethodInfoPtr_GetOneValue_Private_Static_T_0;

		// Token: 0x0400406D RID: 16493
		private static readonly IntPtr NativeMethodInfoPtr_GetAllBitsSetValue_Private_Static_T_0;

		// Token: 0x02000656 RID: 1622
		public sealed class VectorSizeHelper : ValueType
		{
			// Token: 0x06004C2A RID: 19498 RVA: 0x0019DD10 File Offset: 0x0019BF10
			// Note: this type is marked as 'beforefieldinit'.
			static VectorSizeHelper()
			{
				Il2CppClassPointerStore<Vector<T>.VectorSizeHelper>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, "VectorSizeHelper"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Vector<T>.VectorSizeHelper>.NativeClassPtr);
				Vector<T>.VectorSizeHelper.NativeFieldInfoPtr__placeholder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector<T>.VectorSizeHelper>.NativeClassPtr, "_placeholder");
				Vector<T>.VectorSizeHelper.NativeFieldInfoPtr__byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector<T>.VectorSizeHelper>.NativeClassPtr, "_byte");
			}

			// Token: 0x06004C2B RID: 19499 RVA: 0x00007B0B File Offset: 0x00005D0B
			public VectorSizeHelper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06004C2C RID: 19500 RVA: 0x0019DD9E File Offset: 0x0019BF9E
			public VectorSizeHelper()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Vector<T>.VectorSizeHelper>.NativeClassPtr))
			{
			}

			// Token: 0x1700124B RID: 4683
			// (get) Token: 0x06004C2D RID: 19501 RVA: 0x0019DDB0 File Offset: 0x0019BFB0
			// (set) Token: 0x06004C2E RID: 19502 RVA: 0x0019DDE2 File Offset: 0x0019BFE2
			public Vector<T> _placeholder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Vector<T>.VectorSizeHelper.NativeFieldInfoPtr__placeholder);
					return new Vector<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Vector<T>.VectorSizeHelper.NativeFieldInfoPtr__placeholder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Vector<T>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700124C RID: 4684
			// (get) Token: 0x06004C2F RID: 19503 RVA: 0x0019DE18 File Offset: 0x0019C018
			// (set) Token: 0x06004C30 RID: 19504 RVA: 0x0019DE40 File Offset: 0x0019C040
			public unsafe byte _byte
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Vector<T>.VectorSizeHelper.NativeFieldInfoPtr__byte);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Vector<T>.VectorSizeHelper.NativeFieldInfoPtr__byte)) = value;
				}
			}

			// Token: 0x0400406E RID: 16494
			private static readonly IntPtr NativeFieldInfoPtr__placeholder;

			// Token: 0x0400406F RID: 16495
			private static readonly IntPtr NativeFieldInfoPtr__byte;
		}
	}
}
