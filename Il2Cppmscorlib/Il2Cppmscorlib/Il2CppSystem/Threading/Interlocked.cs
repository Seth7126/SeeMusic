using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002A6 RID: 678
	public static class Interlocked : Object
	{
		// Token: 0x06002134 RID: 8500 RVA: 0x000C168C File Offset: 0x000BF88C
		[CallerCount(60)]
		[CachedScanResults(RefRangeStart = 1296114, RefRangeEnd = 1296174, XrefRangeStart = 1296113, XrefRangeEnd = 1296114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareExchange(ref int location1, int value, int comparand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparand;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Int32_byref_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x000C1708 File Offset: 0x000BF908
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1296175, RefRangeEnd = 1296181, XrefRangeStart = 1296174, XrefRangeEnd = 1296175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareExchange(ref int location1, int value, int comparand, ref bool succeeded)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparand;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &succeeded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_CompareExchange_Internal_Static_Int32_byref_Int32_Int32_Int32_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x000C1798 File Offset: 0x000BF998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296181, XrefRangeEnd = 1296182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CompareExchange(ref Object location1, ref Object value, ref Object comparand, ref Object result)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(location1);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr(comparand);
			ptr4 = &intPtr3;
			ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(result);
			ptr5 = &intPtr4;
			IntPtr intPtr6;
			IntPtr intPtr5 = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_CompareExchange_Private_Static_Void_byref_Object_byref_Object_byref_Object_byref_Object_0, 0, (void**)ptr, ref intPtr6);
			Il2CppException.RaiseExceptionIfNecessary(intPtr6);
			IntPtr intPtr7 = intPtr;
			location1 = ((intPtr7 == 0) ? null : new Object(intPtr7));
			IntPtr intPtr8 = intPtr2;
			value = ((intPtr8 == 0) ? null : new Object(intPtr8));
			IntPtr intPtr9 = intPtr3;
			comparand = ((intPtr9 == 0) ? null : new Object(intPtr9));
			IntPtr intPtr10 = intPtr4;
			result = ((intPtr10 == 0) ? null : new Object(intPtr10));
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x000C18AC File Offset: 0x000BFAAC
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1296183, RefRangeEnd = 1296209, XrefRangeStart = 1296182, XrefRangeEnd = 1296183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CompareExchange(ref Object location1, Object value, Object comparand)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(location1);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparand);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Object_byref_Object_Object_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			location1 = ((intPtr4 == 0) ? null : new Object(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x000C195C File Offset: 0x000BFB5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296210, RefRangeEnd = 1296211, XrefRangeStart = 1296209, XrefRangeEnd = 1296210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float CompareExchange(ref float location1, float value, float comparand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparand;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Single_byref_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x000C19D8 File Offset: 0x000BFBD8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1296212, RefRangeEnd = 1296220, XrefRangeStart = 1296211, XrefRangeEnd = 1296212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Decrement(ref int location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Decrement_Public_Static_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x000C1A2C File Offset: 0x000BFC2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296221, RefRangeEnd = 1296222, XrefRangeStart = 1296220, XrefRangeEnd = 1296221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Decrement(ref long location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Decrement_Public_Static_Int64_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x000C1A80 File Offset: 0x000BFC80
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 1296223, RefRangeEnd = 1296258, XrefRangeStart = 1296222, XrefRangeEnd = 1296223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Increment(ref int location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Increment_Public_Static_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x000C1AD4 File Offset: 0x000BFCD4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1296259, RefRangeEnd = 1296266, XrefRangeStart = 1296258, XrefRangeEnd = 1296259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Increment(ref long location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Increment_Public_Static_Int64_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x000C1B28 File Offset: 0x000BFD28
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 1296267, RefRangeEnd = 1296297, XrefRangeStart = 1296266, XrefRangeEnd = 1296267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Exchange(ref int location1, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Int32_byref_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x000C1B90 File Offset: 0x000BFD90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296297, XrefRangeEnd = 1296298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Exchange(ref Object location1, ref Object value, ref Object result)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(location1);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr(result);
			ptr4 = &intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Exchange_Private_Static_Void_byref_Object_byref_Object_byref_Object_0, 0, (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			IntPtr intPtr6 = intPtr;
			location1 = ((intPtr6 == 0) ? null : new Object(intPtr6));
			IntPtr intPtr7 = intPtr2;
			value = ((intPtr7 == 0) ? null : new Object(intPtr7));
			IntPtr intPtr8 = intPtr3;
			result = ((intPtr8 == 0) ? null : new Object(intPtr8));
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x000C1C6C File Offset: 0x000BFE6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296298, XrefRangeEnd = 1296299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Exchange(ref Object location1, Object value)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(location1);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Object_byref_Object_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			location1 = ((intPtr4 == 0) ? null : new Object(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x000C1D04 File Offset: 0x000BFF04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296299, XrefRangeEnd = 1296300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Exchange(ref float location1, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Single_byref_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x000C1D6C File Offset: 0x000BFF6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1296301, RefRangeEnd = 1296305, XrefRangeStart = 1296300, XrefRangeEnd = 1296301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long CompareExchange(ref long location1, long value, long comparand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparand;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Int64_byref_Int64_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x000C1DE8 File Offset: 0x000BFFE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1296301, RefRangeEnd = 1296305, XrefRangeStart = 1296301, XrefRangeEnd = 1296305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CompareExchange(ref IntPtr location1, IntPtr value, IntPtr comparand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparand;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_IntPtr_byref_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x000C1E64 File Offset: 0x000C0064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296305, XrefRangeEnd = 1296306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double CompareExchange(ref double location1, double value, double comparand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparand;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Double_byref_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x000C1EE0 File Offset: 0x000C00E0
		[CallerCount(0)]
		public unsafe static T CompareExchange<T>(ref T location1, T value, T comparand) where T : class
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(location1);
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
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3;
			if (!typeof(T).IsValueType)
			{
				T t2 = comparand;
				intPtr3 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr3 = ref comparand;
			}
			ptr4 = intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(Interlocked.MethodInfoStoreGeneric_CompareExchange_Public_Static_T_byref_T_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			IntPtr intPtr6 = intPtr;
			location1 = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
			return IL2CPP.PointerToValueGeneric<T>(intPtr4, false, true);
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x000C2004 File Offset: 0x000C0204
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1296307, RefRangeEnd = 1296321, XrefRangeStart = 1296306, XrefRangeEnd = 1296307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Exchange(ref long location1, long value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Int64_byref_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x000C206C File Offset: 0x000C026C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1296307, RefRangeEnd = 1296321, XrefRangeStart = 1296307, XrefRangeEnd = 1296321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Exchange(ref IntPtr location1, IntPtr value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_IntPtr_byref_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x000C20D4 File Offset: 0x000C02D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296321, XrefRangeEnd = 1296322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double Exchange(ref double location1, double value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Double_byref_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x000C213C File Offset: 0x000C033C
		[CallerCount(0)]
		public unsafe static T Exchange<T>(ref T location1, T value) where T : class
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(location1);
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
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Interlocked.MethodInfoStoreGeneric_Exchange_Public_Static_T_byref_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			location1 = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x06002149 RID: 8521 RVA: 0x000C220C File Offset: 0x000C040C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1296323, RefRangeEnd = 1296339, XrefRangeStart = 1296322, XrefRangeEnd = 1296323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Read(ref long location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Read_Public_Static_Int64_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x000C2260 File Offset: 0x000C0460
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1296340, RefRangeEnd = 1296343, XrefRangeStart = 1296339, XrefRangeEnd = 1296340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Add(ref int location1, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Add_Public_Static_Int32_byref_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x000C22C8 File Offset: 0x000C04C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296344, RefRangeEnd = 1296345, XrefRangeStart = 1296343, XrefRangeEnd = 1296344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Add(ref long location1, long value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &location1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_Add_Public_Static_Int64_byref_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x000C2330 File Offset: 0x000C0530
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1294917, RefRangeEnd = 1294931, XrefRangeStart = 1294917, XrefRangeEnd = 1294931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MemoryBarrier()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interlocked.NativeMethodInfoPtr_MemoryBarrier_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x000C2364 File Offset: 0x000C0564
		// Note: this type is marked as 'beforefieldinit'.
		static Interlocked()
		{
			Il2CppClassPointerStore<Interlocked>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "Interlocked");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interlocked>.NativeClassPtr);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Int32_byref_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668278);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Internal_Static_Int32_byref_Int32_Int32_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668279);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Private_Static_Void_byref_Object_byref_Object_byref_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668280);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Object_byref_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668281);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Single_byref_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668282);
			Interlocked.NativeMethodInfoPtr_Decrement_Public_Static_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668283);
			Interlocked.NativeMethodInfoPtr_Decrement_Public_Static_Int64_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668284);
			Interlocked.NativeMethodInfoPtr_Increment_Public_Static_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668285);
			Interlocked.NativeMethodInfoPtr_Increment_Public_Static_Int64_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668286);
			Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Int32_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668287);
			Interlocked.NativeMethodInfoPtr_Exchange_Private_Static_Void_byref_Object_byref_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668288);
			Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Object_byref_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668289);
			Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Single_byref_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668290);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Int64_byref_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668291);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_IntPtr_byref_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668292);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_Double_byref_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668293);
			Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_T_byref_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668294);
			Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Int64_byref_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668295);
			Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_IntPtr_byref_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668296);
			Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_Double_byref_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668297);
			Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_T_byref_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668298);
			Interlocked.NativeMethodInfoPtr_Read_Public_Static_Int64_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668299);
			Interlocked.NativeMethodInfoPtr_Add_Public_Static_Int32_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668300);
			Interlocked.NativeMethodInfoPtr_Add_Public_Static_Int64_byref_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668301);
			Interlocked.NativeMethodInfoPtr_MemoryBarrier_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interlocked>.NativeClassPtr, 100668302);
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x0000215C File Offset: 0x0000035C
		public Interlocked(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001F69 RID: 8041
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Public_Static_Int32_byref_Int32_Int32_Int32_0;

		// Token: 0x04001F6A RID: 8042
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Internal_Static_Int32_byref_Int32_Int32_Int32_byref_Boolean_0;

		// Token: 0x04001F6B RID: 8043
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Private_Static_Void_byref_Object_byref_Object_byref_Object_byref_Object_0;

		// Token: 0x04001F6C RID: 8044
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Public_Static_Object_byref_Object_Object_Object_0;

		// Token: 0x04001F6D RID: 8045
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Public_Static_Single_byref_Single_Single_Single_0;

		// Token: 0x04001F6E RID: 8046
		private static readonly IntPtr NativeMethodInfoPtr_Decrement_Public_Static_Int32_byref_Int32_0;

		// Token: 0x04001F6F RID: 8047
		private static readonly IntPtr NativeMethodInfoPtr_Decrement_Public_Static_Int64_byref_Int64_0;

		// Token: 0x04001F70 RID: 8048
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Public_Static_Int32_byref_Int32_0;

		// Token: 0x04001F71 RID: 8049
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Public_Static_Int64_byref_Int64_0;

		// Token: 0x04001F72 RID: 8050
		private static readonly IntPtr NativeMethodInfoPtr_Exchange_Public_Static_Int32_byref_Int32_Int32_0;

		// Token: 0x04001F73 RID: 8051
		private static readonly IntPtr NativeMethodInfoPtr_Exchange_Private_Static_Void_byref_Object_byref_Object_byref_Object_0;

		// Token: 0x04001F74 RID: 8052
		private static readonly IntPtr NativeMethodInfoPtr_Exchange_Public_Static_Object_byref_Object_Object_0;

		// Token: 0x04001F75 RID: 8053
		private static readonly IntPtr NativeMethodInfoPtr_Exchange_Public_Static_Single_byref_Single_Single_0;

		// Token: 0x04001F76 RID: 8054
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Public_Static_Int64_byref_Int64_Int64_Int64_0;

		// Token: 0x04001F77 RID: 8055
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Public_Static_IntPtr_byref_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x04001F78 RID: 8056
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Public_Static_Double_byref_Double_Double_Double_0;

		// Token: 0x04001F79 RID: 8057
		private static readonly IntPtr NativeMethodInfoPtr_CompareExchange_Public_Static_T_byref_T_T_T_0;

		// Token: 0x04001F7A RID: 8058
		private static readonly IntPtr NativeMethodInfoPtr_Exchange_Public_Static_Int64_byref_Int64_Int64_0;

		// Token: 0x04001F7B RID: 8059
		private static readonly IntPtr NativeMethodInfoPtr_Exchange_Public_Static_IntPtr_byref_IntPtr_IntPtr_0;

		// Token: 0x04001F7C RID: 8060
		private static readonly IntPtr NativeMethodInfoPtr_Exchange_Public_Static_Double_byref_Double_Double_0;

		// Token: 0x04001F7D RID: 8061
		private static readonly IntPtr NativeMethodInfoPtr_Exchange_Public_Static_T_byref_T_T_0;

		// Token: 0x04001F7E RID: 8062
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_Int64_byref_Int64_0;

		// Token: 0x04001F7F RID: 8063
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Int32_byref_Int32_Int32_0;

		// Token: 0x04001F80 RID: 8064
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Int64_byref_Int64_Int64_0;

		// Token: 0x04001F81 RID: 8065
		private static readonly IntPtr NativeMethodInfoPtr_MemoryBarrier_Public_Static_Void_0;

		// Token: 0x020002A7 RID: 679
		private sealed class MethodInfoStoreGeneric_CompareExchange_Public_Static_T_byref_T_T_T_0<T>
		{
			// Token: 0x04001F82 RID: 8066
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Interlocked.NativeMethodInfoPtr_CompareExchange_Public_Static_T_byref_T_T_T_0, Il2CppClassPointerStore<Interlocked>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020002A8 RID: 680
		private sealed class MethodInfoStoreGeneric_Exchange_Public_Static_T_byref_T_T_0<T>
		{
			// Token: 0x04001F83 RID: 8067
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Interlocked.NativeMethodInfoPtr_Exchange_Public_Static_T_byref_T_T_0, Il2CppClassPointerStore<Interlocked>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
