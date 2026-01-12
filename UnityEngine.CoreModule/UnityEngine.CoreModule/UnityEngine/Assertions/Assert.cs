using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Assertions
{
	// Token: 0x020009DC RID: 2524
	public static class Assert : Object
	{
		// Token: 0x06003546 RID: 13638 RVA: 0x000AD2D8 File Offset: 0x000AB4D8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 846983, RefRangeEnd = 846996, XrefRangeStart = 846970, XrefRangeEnd = 846983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Fail(string message, string userMessage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(userMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_Fail_Private_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x000AD33C File Offset: 0x000AB53C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 847012, RefRangeEnd = 847017, XrefRangeStart = 846996, XrefRangeEnd = 847012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsTrue(bool condition)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_IsTrue_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x000AD384 File Offset: 0x000AB584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847017, XrefRangeEnd = 847030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsTrue(bool condition, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_IsTrue_Public_Static_Void_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x000AD3E4 File Offset: 0x000AB5E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847043, RefRangeEnd = 847044, XrefRangeStart = 847030, XrefRangeEnd = 847043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsFalse(bool condition, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_IsFalse_Public_Static_Void_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x000AD444 File Offset: 0x000AB644
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847050, RefRangeEnd = 847051, XrefRangeStart = 847044, XrefRangeEnd = 847050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreEqual<T>(T expected, T actual)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = expected;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref expected;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = actual;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref actual;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_AreEqual_Public_Static_Void_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x000AD524 File Offset: 0x000AB724
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847054, RefRangeEnd = 847055, XrefRangeStart = 847051, XrefRangeEnd = 847054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreEqual<T>(T expected, T actual, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = expected;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref expected;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = actual;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref actual;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_AreEqual_Public_Static_Void_T_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x000AD61C File Offset: 0x000AB81C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847055, XrefRangeEnd = 847074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreEqual<T>(T expected, T actual, string message, IEqualityComparer<T> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = expected;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref expected;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = actual;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref actual;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_AreEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x000AD72C File Offset: 0x000AB92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847074, XrefRangeEnd = 847083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreEqual(Object expected, Object actual, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x000AD7A8 File Offset: 0x000AB9A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 847104, RefRangeEnd = 847106, XrefRangeStart = 847083, XrefRangeEnd = 847104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreNotEqual<T>(T expected, T actual)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = expected;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref expected;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = actual;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref actual;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_AreNotEqual_Public_Static_Void_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x000AD888 File Offset: 0x000ABA88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847106, XrefRangeEnd = 847109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreNotEqual<T>(T expected, T actual, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = expected;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref expected;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = actual;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref actual;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_AreNotEqual_Public_Static_Void_T_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x000AD980 File Offset: 0x000ABB80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847109, XrefRangeEnd = 847128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreNotEqual<T>(T expected, T actual, string message, IEqualityComparer<T> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = expected;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref expected;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = actual;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref actual;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_AreNotEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x000ADA90 File Offset: 0x000ABC90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847128, XrefRangeEnd = 847137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreNotEqual(Object expected, Object actual, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x000ADB0C File Offset: 0x000ABD0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 847140, RefRangeEnd = 847142, XrefRangeStart = 847137, XrefRangeEnd = 847140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsNull<T>(T value) where T : class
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_IsNull_Public_Static_Void_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x000ADB94 File Offset: 0x000ABD94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847142, XrefRangeEnd = 847155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsNull<T>(T value, string message) where T : class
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
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_IsNull_Public_Static_Void_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x000ADC34 File Offset: 0x000ABE34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847155, XrefRangeEnd = 847164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsNull(Object value, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_IsNull_Public_Static_Void_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x000ADC98 File Offset: 0x000ABE98
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 847167, RefRangeEnd = 847171, XrefRangeStart = 847164, XrefRangeEnd = 847167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsNotNull<T>(T value) where T : class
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_IsNotNull_Public_Static_Void_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x000ADD20 File Offset: 0x000ABF20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847184, RefRangeEnd = 847185, XrefRangeStart = 847171, XrefRangeEnd = 847184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsNotNull<T>(T value, string message) where T : class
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
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Assert.MethodInfoStoreGeneric_IsNotNull_Public_Static_Void_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x000ADDC0 File Offset: 0x000ABFC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847185, XrefRangeEnd = 847194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsNotNull(Object value, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_IsNotNull_Public_Static_Void_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x000ADE24 File Offset: 0x000AC024
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 847200, RefRangeEnd = 847202, XrefRangeStart = 847194, XrefRangeEnd = 847200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AreEqual(int expected, int actual)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actual;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x000ADE7C File Offset: 0x000AC07C
		// Note: this type is marked as 'beforefieldinit'.
		static Assert()
		{
			Il2CppClassPointerStore<Assert>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Assertions", "Assert");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Assert>.NativeClassPtr);
			Assert.NativeFieldInfoPtr_raiseExceptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Assert>.NativeClassPtr, "raiseExceptions");
			Assert.NativeMethodInfoPtr_Fail_Private_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667273);
			Assert.NativeMethodInfoPtr_IsTrue_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667274);
			Assert.NativeMethodInfoPtr_IsTrue_Public_Static_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667275);
			Assert.NativeMethodInfoPtr_IsFalse_Public_Static_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667276);
			Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667277);
			Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667278);
			Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667279);
			Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667280);
			Assert.NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667281);
			Assert.NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667282);
			Assert.NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667283);
			Assert.NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667284);
			Assert.NativeMethodInfoPtr_IsNull_Public_Static_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667285);
			Assert.NativeMethodInfoPtr_IsNull_Public_Static_Void_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667286);
			Assert.NativeMethodInfoPtr_IsNull_Public_Static_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667287);
			Assert.NativeMethodInfoPtr_IsNotNull_Public_Static_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667288);
			Assert.NativeMethodInfoPtr_IsNotNull_Public_Static_Void_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667289);
			Assert.NativeMethodInfoPtr_IsNotNull_Public_Static_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667290);
			Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Assert>.NativeClassPtr, 100667291);
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Assert(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600355B RID: 13659 RVA: 0x000AE03C File Offset: 0x000AC23C
		// (set) Token: 0x0600355C RID: 13660 RVA: 0x000AE05A File Offset: 0x000AC25A
		public unsafe static bool raiseExceptions
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Assert.NativeFieldInfoPtr_raiseExceptions, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Assert.NativeFieldInfoPtr_raiseExceptions, (void*)(&value));
			}
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x000AE06C File Offset: 0x000AC26C
		public static void IsFalse(bool condition)
		{
			if (condition)
			{
				Assert.IsFalse(condition, null);
			}
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreApproximatelyEqual(float expected, float actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreApproximatelyEqual(float expected, float actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x000AE087 File Offset: 0x000AC287
		public static void AreApproximatelyEqual(float expected, float actual, float tolerance)
		{
			Assert.AreApproximatelyEqual(expected, actual, tolerance, null);
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreApproximatelyEqual(float expected, float actual, float tolerance, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotApproximatelyEqual(float expected, float actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003563 RID: 13667 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotApproximatelyEqual(float expected, float actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x000AE094 File Offset: 0x000AC294
		public static void AreNotApproximatelyEqual(float expected, float actual, float tolerance)
		{
			Assert.AreNotApproximatelyEqual(expected, actual, tolerance, null);
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotApproximatelyEqual(float expected, float actual, float tolerance, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003566 RID: 13670 RVA: 0x000AE0A1 File Offset: 0x000AC2A1
		public new static bool Equals(Object obj1, Object obj2)
		{
			throw new InvalidOperationException("Assert.Equals should not be used for Assertions");
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x000AE0AE File Offset: 0x000AC2AE
		public new static bool ReferenceEquals(Object obj1, Object obj2)
		{
			throw new InvalidOperationException("Assert.ReferenceEquals should not be used for Assertions");
		}

		// Token: 0x06003568 RID: 13672 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(sbyte expected, sbyte actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003569 RID: 13673 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(sbyte expected, sbyte actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(sbyte expected, sbyte actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(sbyte expected, sbyte actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(byte expected, byte actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600356D RID: 13677 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(byte expected, byte actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(byte expected, byte actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600356F RID: 13679 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(byte expected, byte actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003570 RID: 13680 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(char expected, char actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(char expected, char actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003572 RID: 13682 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(char expected, char actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(char expected, char actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(short expected, short actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003575 RID: 13685 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(short expected, short actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(short expected, short actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(short expected, short actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003578 RID: 13688 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(ushort expected, ushort actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003579 RID: 13689 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(ushort expected, ushort actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600357A RID: 13690 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(ushort expected, ushort actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600357B RID: 13691 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(ushort expected, ushort actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(int expected, int actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(int expected, int actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(int expected, int actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(uint expected, uint actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(uint expected, uint actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003581 RID: 13697 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(uint expected, uint actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(uint expected, uint actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(long expected, long actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(long expected, long actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(long expected, long actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(long expected, long actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(ulong expected, ulong actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreEqual(ulong expected, ulong actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(ulong expected, ulong actual)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AreNotEqual(ulong expected, ulong actual, string message)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04002312 RID: 8978
		private static readonly IntPtr NativeFieldInfoPtr_raiseExceptions;

		// Token: 0x04002313 RID: 8979
		private static readonly IntPtr NativeMethodInfoPtr_Fail_Private_Static_Void_String_String_0;

		// Token: 0x04002314 RID: 8980
		private static readonly IntPtr NativeMethodInfoPtr_IsTrue_Public_Static_Void_Boolean_0;

		// Token: 0x04002315 RID: 8981
		private static readonly IntPtr NativeMethodInfoPtr_IsTrue_Public_Static_Void_Boolean_String_0;

		// Token: 0x04002316 RID: 8982
		private static readonly IntPtr NativeMethodInfoPtr_IsFalse_Public_Static_Void_Boolean_String_0;

		// Token: 0x04002317 RID: 8983
		private static readonly IntPtr NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_0;

		// Token: 0x04002318 RID: 8984
		private static readonly IntPtr NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_String_0;

		// Token: 0x04002319 RID: 8985
		private static readonly IntPtr NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0;

		// Token: 0x0400231A RID: 8986
		private static readonly IntPtr NativeMethodInfoPtr_AreEqual_Public_Static_Void_Object_Object_String_0;

		// Token: 0x0400231B RID: 8987
		private static readonly IntPtr NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_0;

		// Token: 0x0400231C RID: 8988
		private static readonly IntPtr NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_String_0;

		// Token: 0x0400231D RID: 8989
		private static readonly IntPtr NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0;

		// Token: 0x0400231E RID: 8990
		private static readonly IntPtr NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_Object_Object_String_0;

		// Token: 0x0400231F RID: 8991
		private static readonly IntPtr NativeMethodInfoPtr_IsNull_Public_Static_Void_T_0;

		// Token: 0x04002320 RID: 8992
		private static readonly IntPtr NativeMethodInfoPtr_IsNull_Public_Static_Void_T_String_0;

		// Token: 0x04002321 RID: 8993
		private static readonly IntPtr NativeMethodInfoPtr_IsNull_Public_Static_Void_Object_String_0;

		// Token: 0x04002322 RID: 8994
		private static readonly IntPtr NativeMethodInfoPtr_IsNotNull_Public_Static_Void_T_0;

		// Token: 0x04002323 RID: 8995
		private static readonly IntPtr NativeMethodInfoPtr_IsNotNull_Public_Static_Void_T_String_0;

		// Token: 0x04002324 RID: 8996
		private static readonly IntPtr NativeMethodInfoPtr_IsNotNull_Public_Static_Void_Object_String_0;

		// Token: 0x04002325 RID: 8997
		private static readonly IntPtr NativeMethodInfoPtr_AreEqual_Public_Static_Void_Int32_Int32_0;

		// Token: 0x020009DD RID: 2525
		private sealed class MethodInfoStoreGeneric_AreEqual_Public_Static_Void_T_T_0<T>
		{
			// Token: 0x04002326 RID: 8998
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009DE RID: 2526
		private sealed class MethodInfoStoreGeneric_AreEqual_Public_Static_Void_T_T_String_0<T>
		{
			// Token: 0x04002327 RID: 8999
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_String_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009DF RID: 2527
		private sealed class MethodInfoStoreGeneric_AreEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0<T>
		{
			// Token: 0x04002328 RID: 9000
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_AreEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009E0 RID: 2528
		private sealed class MethodInfoStoreGeneric_AreNotEqual_Public_Static_Void_T_T_0<T>
		{
			// Token: 0x04002329 RID: 9001
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009E1 RID: 2529
		private sealed class MethodInfoStoreGeneric_AreNotEqual_Public_Static_Void_T_T_String_0<T>
		{
			// Token: 0x0400232A RID: 9002
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_String_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009E2 RID: 2530
		private sealed class MethodInfoStoreGeneric_AreNotEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0<T>
		{
			// Token: 0x0400232B RID: 9003
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_AreNotEqual_Public_Static_Void_T_T_String_IEqualityComparer_1_T_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009E3 RID: 2531
		private sealed class MethodInfoStoreGeneric_IsNull_Public_Static_Void_T_0<T>
		{
			// Token: 0x0400232C RID: 9004
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_IsNull_Public_Static_Void_T_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009E4 RID: 2532
		private sealed class MethodInfoStoreGeneric_IsNull_Public_Static_Void_T_String_0<T>
		{
			// Token: 0x0400232D RID: 9005
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_IsNull_Public_Static_Void_T_String_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009E5 RID: 2533
		private sealed class MethodInfoStoreGeneric_IsNotNull_Public_Static_Void_T_0<T>
		{
			// Token: 0x0400232E RID: 9006
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_IsNotNull_Public_Static_Void_T_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020009E6 RID: 2534
		private sealed class MethodInfoStoreGeneric_IsNotNull_Public_Static_Void_T_String_0<T>
		{
			// Token: 0x0400232F RID: 9007
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Assert.NativeMethodInfoPtr_IsNotNull_Public_Static_Void_T_String_0, Il2CppClassPointerStore<Assert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
