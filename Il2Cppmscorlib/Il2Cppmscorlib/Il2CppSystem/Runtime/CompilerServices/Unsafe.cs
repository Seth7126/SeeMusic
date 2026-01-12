using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005B4 RID: 1460
	public static class Unsafe : Object
	{
		// Token: 0x060044E0 RID: 17632 RVA: 0x00172B34 File Offset: 0x00170D34
		[CallerCount(0)]
		public unsafe static ref T Add<T>(ref T source, int elementOffset)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(source);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementOffset;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_Add_Public_Static_byref_T_byref_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			source = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr5) : null;
		}

		// Token: 0x060044E1 RID: 17633 RVA: 0x00172BC8 File Offset: 0x00170DC8
		[CallerCount(0)]
		public unsafe static ref T Add<T>(ref T source, IntPtr elementOffset)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(source);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementOffset;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_Add_Public_Static_byref_T_byref_T_IntPtr_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			source = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr5) : null;
		}

		// Token: 0x060044E2 RID: 17634 RVA: 0x00172C5C File Offset: 0x00170E5C
		[CallerCount(62)]
		[CachedScanResults(RefRangeStart = 1283847, RefRangeEnd = 1283909, XrefRangeStart = 1283847, XrefRangeEnd = 1283909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void* Add<T>(void* source, int elementOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_Add_Public_Static_ptr_Void_ptr_Void_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
		}

		// Token: 0x060044E3 RID: 17635 RVA: 0x00172CD0 File Offset: 0x00170ED0
		[CallerCount(0)]
		public unsafe static ref T AddByteOffset<T>(ref T source, IntPtr byteOffset)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(source);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteOffset;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_AddByteOffset_Public_Static_byref_T_byref_T_IntPtr_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			source = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr5) : null;
		}

		// Token: 0x060044E4 RID: 17636 RVA: 0x00172D64 File Offset: 0x00170F64
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreSame<T>(ref T left, ref T right)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(left);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_AreSame_Public_Static_Boolean_byref_T_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			left = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			right = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060044E5 RID: 17637 RVA: 0x00172E18 File Offset: 0x00171018
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T As<T>(Object o) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_As_Public_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060044E6 RID: 17638 RVA: 0x00172E70 File Offset: 0x00171070
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref TTo As<TFrom, TTo>(ref TFrom source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(source);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_As_Public_Static_byref_TTo_byref_TFrom_0<TFrom, TTo>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				source = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<TFrom>(intPtr4, false, false));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<ref TTo>(intPtr5) : null;
			}
		}

		// Token: 0x060044E7 RID: 17639 RVA: 0x00172EF0 File Offset: 0x001710F0
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void* AsPointer<T>(ref T value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(value);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_AsPointer_Public_Static_ptr_Void_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<void*>(intPtr5) : null;
			}
		}

		// Token: 0x060044E8 RID: 17640 RVA: 0x00172F70 File Offset: 0x00171170
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref T AsRef<T>(void* source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_AsRef_Public_Static_byref_T_ptr_Void_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
			}
		}

		// Token: 0x060044E9 RID: 17641 RVA: 0x00172FD0 File Offset: 0x001711D0
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref T AsRef<T>([In] ref T source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(source);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_AsRef_Public_Static_byref_T_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				source = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr5) : null;
			}
		}

		// Token: 0x060044EA RID: 17642 RVA: 0x00173050 File Offset: 0x00171250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339032, RefRangeEnd = 1339033, XrefRangeStart = 1339031, XrefRangeEnd = 1339032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitBlockUnaligned(ref byte startAddress, byte value, uint byteCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &startAddress;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Unsafe.NativeMethodInfoPtr_InitBlockUnaligned_Public_Static_Void_byref_Byte_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044EB RID: 17643 RVA: 0x001730BC File Offset: 0x001712BC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Read<T>(void* source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_Read_Public_Static_T_ptr_Void_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060044EC RID: 17644 RVA: 0x00173114 File Offset: 0x00171314
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T ReadUnaligned<T>(ref byte source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &source;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_ReadUnaligned_Public_Static_T_byref_Byte_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060044ED RID: 17645 RVA: 0x00173168 File Offset: 0x00171368
		[CallerCount(0)]
		public unsafe static int SizeOf<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_SizeOf_Public_Static_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060044EE RID: 17646 RVA: 0x001731AC File Offset: 0x001713AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteUnaligned<T>(ref byte destination, T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &destination;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_WriteUnaligned_Public_Static_Void_byref_Byte_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060044EF RID: 17647 RVA: 0x00173248 File Offset: 0x00171448
		[CallerCount(0)]
		public unsafe static bool IsAddressLessThan<T>(ref T left, ref T right)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(left);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_IsAddressLessThan_Public_Static_Boolean_byref_T_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			left = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			right = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060044F0 RID: 17648 RVA: 0x001732FC File Offset: 0x001714FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339033, XrefRangeEnd = 1339034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref T AddByteOffset<T>(ref T source, ulong byteOffset)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(source);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteOffset;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Unsafe.MethodInfoStoreGeneric_AddByteOffset_Internal_Static_byref_T_byref_T_UInt64_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			source = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr5) : null;
		}

		// Token: 0x060044F1 RID: 17649 RVA: 0x00173390 File Offset: 0x00171590
		// Note: this type is marked as 'beforefieldinit'.
		static Unsafe()
		{
			Il2CppClassPointerStore<Unsafe>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "Unsafe");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Unsafe>.NativeClassPtr);
			Unsafe.NativeMethodInfoPtr_Add_Public_Static_byref_T_byref_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672395);
			Unsafe.NativeMethodInfoPtr_Add_Public_Static_byref_T_byref_T_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672396);
			Unsafe.NativeMethodInfoPtr_Add_Public_Static_ptr_Void_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672397);
			Unsafe.NativeMethodInfoPtr_AddByteOffset_Public_Static_byref_T_byref_T_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672398);
			Unsafe.NativeMethodInfoPtr_AreSame_Public_Static_Boolean_byref_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672399);
			Unsafe.NativeMethodInfoPtr_As_Public_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672400);
			Unsafe.NativeMethodInfoPtr_As_Public_Static_byref_TTo_byref_TFrom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672401);
			Unsafe.NativeMethodInfoPtr_AsPointer_Public_Static_ptr_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672402);
			Unsafe.NativeMethodInfoPtr_AsRef_Public_Static_byref_T_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672403);
			Unsafe.NativeMethodInfoPtr_AsRef_Public_Static_byref_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672404);
			Unsafe.NativeMethodInfoPtr_InitBlockUnaligned_Public_Static_Void_byref_Byte_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672405);
			Unsafe.NativeMethodInfoPtr_Read_Public_Static_T_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672406);
			Unsafe.NativeMethodInfoPtr_ReadUnaligned_Public_Static_T_byref_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672407);
			Unsafe.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672408);
			Unsafe.NativeMethodInfoPtr_WriteUnaligned_Public_Static_Void_byref_Byte_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672409);
			Unsafe.NativeMethodInfoPtr_IsAddressLessThan_Public_Static_Boolean_byref_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672410);
			Unsafe.NativeMethodInfoPtr_AddByteOffset_Internal_Static_byref_T_byref_T_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Unsafe>.NativeClassPtr, 100672411);
		}

		// Token: 0x060044F2 RID: 17650 RVA: 0x0000215C File Offset: 0x0000035C
		public Unsafe(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003937 RID: 14647
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_byref_T_byref_T_Int32_0;

		// Token: 0x04003938 RID: 14648
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_byref_T_byref_T_IntPtr_0;

		// Token: 0x04003939 RID: 14649
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_ptr_Void_ptr_Void_Int32_0;

		// Token: 0x0400393A RID: 14650
		private static readonly IntPtr NativeMethodInfoPtr_AddByteOffset_Public_Static_byref_T_byref_T_IntPtr_0;

		// Token: 0x0400393B RID: 14651
		private static readonly IntPtr NativeMethodInfoPtr_AreSame_Public_Static_Boolean_byref_T_byref_T_0;

		// Token: 0x0400393C RID: 14652
		private static readonly IntPtr NativeMethodInfoPtr_As_Public_Static_T_Object_0;

		// Token: 0x0400393D RID: 14653
		private static readonly IntPtr NativeMethodInfoPtr_As_Public_Static_byref_TTo_byref_TFrom_0;

		// Token: 0x0400393E RID: 14654
		private static readonly IntPtr NativeMethodInfoPtr_AsPointer_Public_Static_ptr_Void_byref_T_0;

		// Token: 0x0400393F RID: 14655
		private static readonly IntPtr NativeMethodInfoPtr_AsRef_Public_Static_byref_T_ptr_Void_0;

		// Token: 0x04003940 RID: 14656
		private static readonly IntPtr NativeMethodInfoPtr_AsRef_Public_Static_byref_T_byref_T_0;

		// Token: 0x04003941 RID: 14657
		private static readonly IntPtr NativeMethodInfoPtr_InitBlockUnaligned_Public_Static_Void_byref_Byte_Byte_UInt32_0;

		// Token: 0x04003942 RID: 14658
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_T_ptr_Void_0;

		// Token: 0x04003943 RID: 14659
		private static readonly IntPtr NativeMethodInfoPtr_ReadUnaligned_Public_Static_T_byref_Byte_0;

		// Token: 0x04003944 RID: 14660
		private static readonly IntPtr NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0;

		// Token: 0x04003945 RID: 14661
		private static readonly IntPtr NativeMethodInfoPtr_WriteUnaligned_Public_Static_Void_byref_Byte_T_0;

		// Token: 0x04003946 RID: 14662
		private static readonly IntPtr NativeMethodInfoPtr_IsAddressLessThan_Public_Static_Boolean_byref_T_byref_T_0;

		// Token: 0x04003947 RID: 14663
		private static readonly IntPtr NativeMethodInfoPtr_AddByteOffset_Internal_Static_byref_T_byref_T_UInt64_0;

		// Token: 0x020005B5 RID: 1461
		private sealed class MethodInfoStoreGeneric_Add_Public_Static_byref_T_byref_T_Int32_0<T>
		{
			// Token: 0x04003948 RID: 14664
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_Add_Public_Static_byref_T_byref_T_Int32_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005B6 RID: 1462
		private sealed class MethodInfoStoreGeneric_Add_Public_Static_byref_T_byref_T_IntPtr_0<T>
		{
			// Token: 0x04003949 RID: 14665
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_Add_Public_Static_byref_T_byref_T_IntPtr_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005B7 RID: 1463
		private sealed class MethodInfoStoreGeneric_Add_Public_Static_ptr_Void_ptr_Void_Int32_0<T>
		{
			// Token: 0x0400394A RID: 14666
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_Add_Public_Static_ptr_Void_ptr_Void_Int32_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005B8 RID: 1464
		private sealed class MethodInfoStoreGeneric_AddByteOffset_Public_Static_byref_T_byref_T_IntPtr_0<T>
		{
			// Token: 0x0400394B RID: 14667
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_AddByteOffset_Public_Static_byref_T_byref_T_IntPtr_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005B9 RID: 1465
		private sealed class MethodInfoStoreGeneric_AreSame_Public_Static_Boolean_byref_T_byref_T_0<T>
		{
			// Token: 0x0400394C RID: 14668
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_AreSame_Public_Static_Boolean_byref_T_byref_T_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005BA RID: 1466
		private sealed class MethodInfoStoreGeneric_As_Public_Static_T_Object_0<T>
		{
			// Token: 0x0400394D RID: 14669
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_As_Public_Static_T_Object_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005BB RID: 1467
		private sealed class MethodInfoStoreGeneric_As_Public_Static_byref_TTo_byref_TFrom_0<TFrom, TTo>
		{
			// Token: 0x0400394E RID: 14670
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_As_Public_Static_byref_TTo_byref_TFrom_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TFrom>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TTo>.NativeClassPtr))
			}))));
		}

		// Token: 0x020005BC RID: 1468
		private sealed class MethodInfoStoreGeneric_AsPointer_Public_Static_ptr_Void_byref_T_0<T>
		{
			// Token: 0x0400394F RID: 14671
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_AsPointer_Public_Static_ptr_Void_byref_T_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005BD RID: 1469
		private sealed class MethodInfoStoreGeneric_AsRef_Public_Static_byref_T_ptr_Void_0<T>
		{
			// Token: 0x04003950 RID: 14672
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_AsRef_Public_Static_byref_T_ptr_Void_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005BE RID: 1470
		private sealed class MethodInfoStoreGeneric_AsRef_Public_Static_byref_T_byref_T_0<T>
		{
			// Token: 0x04003951 RID: 14673
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_AsRef_Public_Static_byref_T_byref_T_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005BF RID: 1471
		private sealed class MethodInfoStoreGeneric_Read_Public_Static_T_ptr_Void_0<T>
		{
			// Token: 0x04003952 RID: 14674
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_Read_Public_Static_T_ptr_Void_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005C0 RID: 1472
		private sealed class MethodInfoStoreGeneric_ReadUnaligned_Public_Static_T_byref_Byte_0<T>
		{
			// Token: 0x04003953 RID: 14675
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_ReadUnaligned_Public_Static_T_byref_Byte_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005C1 RID: 1473
		private sealed class MethodInfoStoreGeneric_SizeOf_Public_Static_Int32_0<T>
		{
			// Token: 0x04003954 RID: 14676
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005C2 RID: 1474
		private sealed class MethodInfoStoreGeneric_WriteUnaligned_Public_Static_Void_byref_Byte_T_0<T>
		{
			// Token: 0x04003955 RID: 14677
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_WriteUnaligned_Public_Static_Void_byref_Byte_T_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005C3 RID: 1475
		private sealed class MethodInfoStoreGeneric_IsAddressLessThan_Public_Static_Boolean_byref_T_byref_T_0<T>
		{
			// Token: 0x04003956 RID: 14678
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_IsAddressLessThan_Public_Static_Boolean_byref_T_byref_T_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020005C4 RID: 1476
		private sealed class MethodInfoStoreGeneric_AddByteOffset_Internal_Static_byref_T_byref_T_UInt64_0<T>
		{
			// Token: 0x04003957 RID: 14679
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Unsafe.NativeMethodInfoPtr_AddByteOffset_Internal_Static_byref_T_byref_T_UInt64_0, Il2CppClassPointerStore<Unsafe>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
