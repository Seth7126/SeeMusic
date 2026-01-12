using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x0200017E RID: 382
	public static class ThrowHelper : Object
	{
		// Token: 0x0600141A RID: 5146 RVA: 0x0007B3DC File Offset: 0x000795DC
		[CallerCount(86)]
		[CachedScanResults(RefRangeStart = 1255931, RefRangeEnd = 1256017, XrefRangeStart = 1255928, XrefRangeEnd = 1255931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentNullException(ExceptionArgument argument)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentNullException_Internal_Static_Void_ExceptionArgument_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0007B424 File Offset: 0x00079624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256024, RefRangeEnd = 1256025, XrefRangeStart = 1256017, XrefRangeEnd = 1256024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateArgumentNullException(ExceptionArgument argument)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_CreateArgumentNullException_Private_Static_Exception_ExceptionArgument_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0007B480 File Offset: 0x00079680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256025, XrefRangeEnd = 1256028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArrayTypeMismatchException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArrayTypeMismatchException_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x0007B4B4 File Offset: 0x000796B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256032, RefRangeEnd = 1256033, XrefRangeStart = 1256028, XrefRangeEnd = 1256032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateArrayTypeMismatchException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_CreateArrayTypeMismatchException_Private_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x0007B4FC File Offset: 0x000796FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256036, RefRangeEnd = 1256038, XrefRangeStart = 1256033, XrefRangeEnd = 1256036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentException_DestinationTooShort()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentException_DestinationTooShort_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0007B530 File Offset: 0x00079730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256044, RefRangeEnd = 1256045, XrefRangeStart = 1256038, XrefRangeEnd = 1256044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateArgumentException_DestinationTooShort()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_CreateArgumentException_DestinationTooShort_Private_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x0007B578 File Offset: 0x00079778
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1256048, RefRangeEnd = 1256065, XrefRangeStart = 1256045, XrefRangeEnd = 1256048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowIndexOutOfRangeException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowIndexOutOfRangeException_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x0007B5AC File Offset: 0x000797AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256069, RefRangeEnd = 1256070, XrefRangeStart = 1256065, XrefRangeEnd = 1256069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateIndexOutOfRangeException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_CreateIndexOutOfRangeException_Private_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x0007B5F4 File Offset: 0x000797F4
		[CallerCount(225)]
		[CachedScanResults(RefRangeStart = 1256073, RefRangeEnd = 1256298, XrefRangeStart = 1256070, XrefRangeEnd = 1256073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentOutOfRangeException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x0007B628 File Offset: 0x00079828
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256302, RefRangeEnd = 1256303, XrefRangeStart = 1256298, XrefRangeEnd = 1256302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateArgumentOutOfRangeException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Private_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x0007B670 File Offset: 0x00079870
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 1256306, RefRangeEnd = 1256337, XrefRangeStart = 1256303, XrefRangeEnd = 1256306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_ExceptionArgument_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x0007B6B8 File Offset: 0x000798B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256344, RefRangeEnd = 1256345, XrefRangeStart = 1256337, XrefRangeEnd = 1256344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateArgumentOutOfRangeException(ExceptionArgument argument)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Private_Static_Exception_ExceptionArgument_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0007B714 File Offset: 0x00079914
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1256348, RefRangeEnd = 1256353, XrefRangeStart = 1256345, XrefRangeEnd = 1256348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowNotSupportedException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowNotSupportedException_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0007B748 File Offset: 0x00079948
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256357, RefRangeEnd = 1256358, XrefRangeStart = 1256353, XrefRangeEnd = 1256357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateThrowNotSupportedException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_CreateThrowNotSupportedException_Private_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x0007B790 File Offset: 0x00079990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256375, RefRangeEnd = 1256377, XrefRangeStart = 1256358, XrefRangeEnd = 1256375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowWrongKeyTypeArgumentException(Object key, Type targetType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowWrongKeyTypeArgumentException_Internal_Static_Void_Object_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x0007B7F4 File Offset: 0x000799F4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1256394, RefRangeEnd = 1256402, XrefRangeStart = 1256377, XrefRangeEnd = 1256394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowWrongValueTypeArgumentException(Object value, Type targetType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowWrongValueTypeArgumentException_Internal_Static_Void_Object_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x0007B858 File Offset: 0x00079A58
		[CallerCount(41)]
		[CachedScanResults(RefRangeStart = 1256410, RefRangeEnd = 1256451, XrefRangeStart = 1256402, XrefRangeEnd = 1256410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentException(ExceptionResource resource)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentException_Internal_Static_Void_ExceptionResource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x0007B8A0 File Offset: 0x00079AA0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1256460, RefRangeEnd = 1256471, XrefRangeStart = 1256451, XrefRangeEnd = 1256460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentException(ExceptionResource resource, ExceptionArgument argument)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argument;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentException_Internal_Static_Void_ExceptionResource_ExceptionArgument_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0007B8F8 File Offset: 0x00079AF8
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1256490, RefRangeEnd = 1256509, XrefRangeStart = 1256471, XrefRangeEnd = 1256490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resource;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_ExceptionArgument_ExceptionResource_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x0007B950 File Offset: 0x00079B50
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1256517, RefRangeEnd = 1256528, XrefRangeStart = 1256509, XrefRangeEnd = 1256517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInvalidOperationException(ExceptionResource resource)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_Internal_Static_Void_ExceptionResource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x0007B998 File Offset: 0x00079B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256528, XrefRangeEnd = 1256536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowSerializationException(ExceptionResource resource)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowSerializationException_Internal_Static_Void_ExceptionResource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x0007B9E0 File Offset: 0x00079BE0
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 1256544, RefRangeEnd = 1256571, XrefRangeStart = 1256536, XrefRangeEnd = 1256544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowNotSupportedException(ExceptionResource resource)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowNotSupportedException_Internal_Static_Void_ExceptionResource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x0007BA28 File Offset: 0x00079C28
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1256578, RefRangeEnd = 1256595, XrefRangeStart = 1256571, XrefRangeEnd = 1256578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x0007BA5C File Offset: 0x00079C5C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1256602, RefRangeEnd = 1256613, XrefRangeStart = 1256595, XrefRangeEnd = 1256602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInvalidOperationException_InvalidOperation_EnumOpCantHappen()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumOpCantHappen_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x0007BA90 File Offset: 0x00079C90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256620, RefRangeEnd = 1256622, XrefRangeStart = 1256613, XrefRangeEnd = 1256620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInvalidOperationException_InvalidOperation_EnumNotStarted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumNotStarted_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x0007BAC4 File Offset: 0x00079CC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256629, RefRangeEnd = 1256631, XrefRangeStart = 1256622, XrefRangeEnd = 1256629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInvalidOperationException_InvalidOperation_EnumEnded()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumEnded_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x0007BAF8 File Offset: 0x00079CF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256638, RefRangeEnd = 1256639, XrefRangeStart = 1256631, XrefRangeEnd = 1256638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInvalidOperationException_InvalidOperation_NoValue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_NoValue_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0007BB2C File Offset: 0x00079D2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256644, RefRangeEnd = 1256646, XrefRangeStart = 1256639, XrefRangeEnd = 1256644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException GetArgumentOutOfRangeException(ExceptionArgument argument, string resource)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(resource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetArgumentOutOfRangeException_Private_Static_ArgumentOutOfRangeException_ExceptionArgument_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0007BBA0 File Offset: 0x00079DA0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1256650, RefRangeEnd = 1256660, XrefRangeStart = 1256646, XrefRangeEnd = 1256650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentOutOfRange_IndexException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentOutOfRange_IndexException_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0007BBD4 File Offset: 0x00079DD4
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 1256664, RefRangeEnd = 1256687, XrefRangeStart = 1256660, XrefRangeEnd = 1256664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowIndexArgumentOutOfRange_NeedNonNegNumException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowIndexArgumentOutOfRange_NeedNonNegNumException_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x0007BC08 File Offset: 0x00079E08
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1256694, RefRangeEnd = 1256711, XrefRangeStart = 1256687, XrefRangeEnd = 1256694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArgumentException_Argument_InvalidArrayType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArgumentException_Argument_InvalidArrayType_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x0007BC3C File Offset: 0x00079E3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256718, RefRangeEnd = 1256719, XrefRangeStart = 1256711, XrefRangeEnd = 1256718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentException GetAddingDuplicateWithKeyArgumentException(Object key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetAddingDuplicateWithKeyArgumentException_Private_Static_ArgumentException_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentException>(intPtr3) : null;
			}
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x0007BC9C File Offset: 0x00079E9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256722, RefRangeEnd = 1256723, XrefRangeStart = 1256719, XrefRangeEnd = 1256722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowAddingDuplicateWithKeyArgumentException(Object key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowAddingDuplicateWithKeyArgumentException_Internal_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x0007BCE8 File Offset: 0x00079EE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256733, RefRangeEnd = 1256734, XrefRangeStart = 1256723, XrefRangeEnd = 1256733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static KeyNotFoundException GetKeyNotFoundException(Object key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetKeyNotFoundException_Private_Static_KeyNotFoundException_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<KeyNotFoundException>(intPtr3) : null;
			}
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x0007BD48 File Offset: 0x00079F48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256735, RefRangeEnd = 1256736, XrefRangeStart = 1256734, XrefRangeEnd = 1256735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowKeyNotFoundException(Object key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowKeyNotFoundException_Internal_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x0007BD94 File Offset: 0x00079F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256736, XrefRangeEnd = 1256744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInvalidTypeWithPointersNotSupported(Type targetType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowInvalidTypeWithPointersNotSupported_Internal_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x0007BDE0 File Offset: 0x00079FE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1256748, RefRangeEnd = 1256752, XrefRangeStart = 1256744, XrefRangeEnd = 1256748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInvalidOperationException_ConcurrentOperationsNotSupported()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_ConcurrentOperationsNotSupported_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x0007BE14 File Offset: 0x0007A014
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256756, RefRangeEnd = 1256757, XrefRangeStart = 1256752, XrefRangeEnd = 1256756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvalidOperationException GetInvalidOperationException(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetInvalidOperationException_Internal_Static_InvalidOperationException_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvalidOperationException>(intPtr3) : null;
			}
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x0007BE74 File Offset: 0x0007A074
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256760, RefRangeEnd = 1256761, XrefRangeStart = 1256757, XrefRangeEnd = 1256760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowArraySegmentCtorValidationFailedExceptions(Array array, int offset, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowArraySegmentCtorValidationFailedExceptions_Internal_Static_Void_Array_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x0007BEE4 File Offset: 0x0007A0E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256768, RefRangeEnd = 1256769, XrefRangeStart = 1256761, XrefRangeEnd = 1256768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetArraySegmentCtorValidationFailedException(Array array, int offset, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetArraySegmentCtorValidationFailedException_Private_Static_Exception_Array_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0007BF68 File Offset: 0x0007A168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256769, XrefRangeEnd = 1256776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentException GetArgumentException(ExceptionResource resource)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetArgumentException_Private_Static_ArgumentException_ExceptionResource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentException>(intPtr3) : null;
			}
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0007BFC4 File Offset: 0x0007A1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256776, XrefRangeEnd = 1256781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentNullException GetArgumentNullException(ExceptionArgument argument)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetArgumentNullException_Private_Static_ArgumentNullException_ExceptionArgument_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentNullException>(intPtr3) : null;
			}
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x0007C020 File Offset: 0x0007A220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256781, XrefRangeEnd = 1256782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IfNullAndNullsAreIllegalThenThrow<T>(Object value, ExceptionArgument argName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argName;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.MethodInfoStoreGeneric_IfNullAndNullsAreIllegalThenThrow_Internal_Static_Void_Object_ExceptionArgument_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0007C080 File Offset: 0x0007A280
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1256808, RefRangeEnd = 1256814, XrefRangeStart = 1256782, XrefRangeEnd = 1256808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetArgumentName(ExceptionArgument argument)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetArgumentName_Internal_Static_String_ExceptionArgument_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0007C0D0 File Offset: 0x0007A2D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256822, RefRangeEnd = 1256824, XrefRangeStart = 1256814, XrefRangeEnd = 1256822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException GetArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argument;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resource;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetArgumentOutOfRangeException_Private_Static_ArgumentOutOfRangeException_ExceptionArgument_ExceptionResource_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x0007C13C File Offset: 0x0007A33C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256827, RefRangeEnd = 1256829, XrefRangeStart = 1256824, XrefRangeEnd = 1256827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowStartIndexArgumentOutOfRange_ArgumentOutOfRange_Index()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowStartIndexArgumentOutOfRange_ArgumentOutOfRange_Index_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0007C170 File Offset: 0x0007A370
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256832, RefRangeEnd = 1256834, XrefRangeStart = 1256829, XrefRangeEnd = 1256832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowCountArgumentOutOfRange_ArgumentOutOfRange_Count()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_ThrowCountArgumentOutOfRange_ArgumentOutOfRange_Count_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0007C1A4 File Offset: 0x0007A3A4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1256882, RefRangeEnd = 1256888, XrefRangeStart = 1256834, XrefRangeEnd = 1256882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetResourceName(ExceptionResource resource)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowHelper.NativeMethodInfoPtr_GetResourceName_Internal_Static_String_ExceptionResource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0007C1F4 File Offset: 0x0007A3F4
		// Note: this type is marked as 'beforefieldinit'.
		static ThrowHelper()
		{
			Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ThrowHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentNullException_Internal_Static_Void_ExceptionArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666471);
			ThrowHelper.NativeMethodInfoPtr_CreateArgumentNullException_Private_Static_Exception_ExceptionArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666472);
			ThrowHelper.NativeMethodInfoPtr_ThrowArrayTypeMismatchException_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666473);
			ThrowHelper.NativeMethodInfoPtr_CreateArrayTypeMismatchException_Private_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666474);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentException_DestinationTooShort_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666475);
			ThrowHelper.NativeMethodInfoPtr_CreateArgumentException_DestinationTooShort_Private_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666476);
			ThrowHelper.NativeMethodInfoPtr_ThrowIndexOutOfRangeException_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666477);
			ThrowHelper.NativeMethodInfoPtr_CreateIndexOutOfRangeException_Private_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666478);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666479);
			ThrowHelper.NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Private_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666480);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_ExceptionArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666481);
			ThrowHelper.NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Private_Static_Exception_ExceptionArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666482);
			ThrowHelper.NativeMethodInfoPtr_ThrowNotSupportedException_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666483);
			ThrowHelper.NativeMethodInfoPtr_CreateThrowNotSupportedException_Private_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666484);
			ThrowHelper.NativeMethodInfoPtr_ThrowWrongKeyTypeArgumentException_Internal_Static_Void_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666485);
			ThrowHelper.NativeMethodInfoPtr_ThrowWrongValueTypeArgumentException_Internal_Static_Void_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666486);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentException_Internal_Static_Void_ExceptionResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666487);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentException_Internal_Static_Void_ExceptionResource_ExceptionArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666488);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_ExceptionArgument_ExceptionResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666489);
			ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_Internal_Static_Void_ExceptionResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666490);
			ThrowHelper.NativeMethodInfoPtr_ThrowSerializationException_Internal_Static_Void_ExceptionResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666491);
			ThrowHelper.NativeMethodInfoPtr_ThrowNotSupportedException_Internal_Static_Void_ExceptionResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666492);
			ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666493);
			ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumOpCantHappen_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666494);
			ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumNotStarted_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666495);
			ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumEnded_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666496);
			ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_NoValue_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666497);
			ThrowHelper.NativeMethodInfoPtr_GetArgumentOutOfRangeException_Private_Static_ArgumentOutOfRangeException_ExceptionArgument_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666498);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentOutOfRange_IndexException_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666499);
			ThrowHelper.NativeMethodInfoPtr_ThrowIndexArgumentOutOfRange_NeedNonNegNumException_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666500);
			ThrowHelper.NativeMethodInfoPtr_ThrowArgumentException_Argument_InvalidArrayType_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666501);
			ThrowHelper.NativeMethodInfoPtr_GetAddingDuplicateWithKeyArgumentException_Private_Static_ArgumentException_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666502);
			ThrowHelper.NativeMethodInfoPtr_ThrowAddingDuplicateWithKeyArgumentException_Internal_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666503);
			ThrowHelper.NativeMethodInfoPtr_GetKeyNotFoundException_Private_Static_KeyNotFoundException_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666504);
			ThrowHelper.NativeMethodInfoPtr_ThrowKeyNotFoundException_Internal_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666505);
			ThrowHelper.NativeMethodInfoPtr_ThrowInvalidTypeWithPointersNotSupported_Internal_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666506);
			ThrowHelper.NativeMethodInfoPtr_ThrowInvalidOperationException_ConcurrentOperationsNotSupported_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666507);
			ThrowHelper.NativeMethodInfoPtr_GetInvalidOperationException_Internal_Static_InvalidOperationException_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666508);
			ThrowHelper.NativeMethodInfoPtr_ThrowArraySegmentCtorValidationFailedExceptions_Internal_Static_Void_Array_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666509);
			ThrowHelper.NativeMethodInfoPtr_GetArraySegmentCtorValidationFailedException_Private_Static_Exception_Array_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666510);
			ThrowHelper.NativeMethodInfoPtr_GetArgumentException_Private_Static_ArgumentException_ExceptionResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666511);
			ThrowHelper.NativeMethodInfoPtr_GetArgumentNullException_Private_Static_ArgumentNullException_ExceptionArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666512);
			ThrowHelper.NativeMethodInfoPtr_IfNullAndNullsAreIllegalThenThrow_Internal_Static_Void_Object_ExceptionArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666513);
			ThrowHelper.NativeMethodInfoPtr_GetArgumentName_Internal_Static_String_ExceptionArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666514);
			ThrowHelper.NativeMethodInfoPtr_GetArgumentOutOfRangeException_Private_Static_ArgumentOutOfRangeException_ExceptionArgument_ExceptionResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666515);
			ThrowHelper.NativeMethodInfoPtr_ThrowStartIndexArgumentOutOfRange_ArgumentOutOfRange_Index_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666516);
			ThrowHelper.NativeMethodInfoPtr_ThrowCountArgumentOutOfRange_ArgumentOutOfRange_Count_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666517);
			ThrowHelper.NativeMethodInfoPtr_GetResourceName_Internal_Static_String_ExceptionResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr, 100666518);
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0000215C File Offset: 0x0000035C
		public ThrowHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012B4 RID: 4788
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentNullException_Internal_Static_Void_ExceptionArgument_0;

		// Token: 0x040012B5 RID: 4789
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentNullException_Private_Static_Exception_ExceptionArgument_0;

		// Token: 0x040012B6 RID: 4790
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArrayTypeMismatchException_Internal_Static_Void_0;

		// Token: 0x040012B7 RID: 4791
		private static readonly IntPtr NativeMethodInfoPtr_CreateArrayTypeMismatchException_Private_Static_Exception_0;

		// Token: 0x040012B8 RID: 4792
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentException_DestinationTooShort_Internal_Static_Void_0;

		// Token: 0x040012B9 RID: 4793
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentException_DestinationTooShort_Private_Static_Exception_0;

		// Token: 0x040012BA RID: 4794
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIndexOutOfRangeException_Internal_Static_Void_0;

		// Token: 0x040012BB RID: 4795
		private static readonly IntPtr NativeMethodInfoPtr_CreateIndexOutOfRangeException_Private_Static_Exception_0;

		// Token: 0x040012BC RID: 4796
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_0;

		// Token: 0x040012BD RID: 4797
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Private_Static_Exception_0;

		// Token: 0x040012BE RID: 4798
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_ExceptionArgument_0;

		// Token: 0x040012BF RID: 4799
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Private_Static_Exception_ExceptionArgument_0;

		// Token: 0x040012C0 RID: 4800
		private static readonly IntPtr NativeMethodInfoPtr_ThrowNotSupportedException_Internal_Static_Void_0;

		// Token: 0x040012C1 RID: 4801
		private static readonly IntPtr NativeMethodInfoPtr_CreateThrowNotSupportedException_Private_Static_Exception_0;

		// Token: 0x040012C2 RID: 4802
		private static readonly IntPtr NativeMethodInfoPtr_ThrowWrongKeyTypeArgumentException_Internal_Static_Void_Object_Type_0;

		// Token: 0x040012C3 RID: 4803
		private static readonly IntPtr NativeMethodInfoPtr_ThrowWrongValueTypeArgumentException_Internal_Static_Void_Object_Type_0;

		// Token: 0x040012C4 RID: 4804
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentException_Internal_Static_Void_ExceptionResource_0;

		// Token: 0x040012C5 RID: 4805
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentException_Internal_Static_Void_ExceptionResource_ExceptionArgument_0;

		// Token: 0x040012C6 RID: 4806
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentOutOfRangeException_Internal_Static_Void_ExceptionArgument_ExceptionResource_0;

		// Token: 0x040012C7 RID: 4807
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidOperationException_Internal_Static_Void_ExceptionResource_0;

		// Token: 0x040012C8 RID: 4808
		private static readonly IntPtr NativeMethodInfoPtr_ThrowSerializationException_Internal_Static_Void_ExceptionResource_0;

		// Token: 0x040012C9 RID: 4809
		private static readonly IntPtr NativeMethodInfoPtr_ThrowNotSupportedException_Internal_Static_Void_ExceptionResource_0;

		// Token: 0x040012CA RID: 4810
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion_Internal_Static_Void_0;

		// Token: 0x040012CB RID: 4811
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumOpCantHappen_Internal_Static_Void_0;

		// Token: 0x040012CC RID: 4812
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumNotStarted_Internal_Static_Void_0;

		// Token: 0x040012CD RID: 4813
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_EnumEnded_Internal_Static_Void_0;

		// Token: 0x040012CE RID: 4814
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidOperationException_InvalidOperation_NoValue_Internal_Static_Void_0;

		// Token: 0x040012CF RID: 4815
		private static readonly IntPtr NativeMethodInfoPtr_GetArgumentOutOfRangeException_Private_Static_ArgumentOutOfRangeException_ExceptionArgument_String_0;

		// Token: 0x040012D0 RID: 4816
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentOutOfRange_IndexException_Internal_Static_Void_0;

		// Token: 0x040012D1 RID: 4817
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIndexArgumentOutOfRange_NeedNonNegNumException_Internal_Static_Void_0;

		// Token: 0x040012D2 RID: 4818
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArgumentException_Argument_InvalidArrayType_Internal_Static_Void_0;

		// Token: 0x040012D3 RID: 4819
		private static readonly IntPtr NativeMethodInfoPtr_GetAddingDuplicateWithKeyArgumentException_Private_Static_ArgumentException_Object_0;

		// Token: 0x040012D4 RID: 4820
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAddingDuplicateWithKeyArgumentException_Internal_Static_Void_Object_0;

		// Token: 0x040012D5 RID: 4821
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyNotFoundException_Private_Static_KeyNotFoundException_Object_0;

		// Token: 0x040012D6 RID: 4822
		private static readonly IntPtr NativeMethodInfoPtr_ThrowKeyNotFoundException_Internal_Static_Void_Object_0;

		// Token: 0x040012D7 RID: 4823
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidTypeWithPointersNotSupported_Internal_Static_Void_Type_0;

		// Token: 0x040012D8 RID: 4824
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidOperationException_ConcurrentOperationsNotSupported_Internal_Static_Void_0;

		// Token: 0x040012D9 RID: 4825
		private static readonly IntPtr NativeMethodInfoPtr_GetInvalidOperationException_Internal_Static_InvalidOperationException_String_0;

		// Token: 0x040012DA RID: 4826
		private static readonly IntPtr NativeMethodInfoPtr_ThrowArraySegmentCtorValidationFailedExceptions_Internal_Static_Void_Array_Int32_Int32_0;

		// Token: 0x040012DB RID: 4827
		private static readonly IntPtr NativeMethodInfoPtr_GetArraySegmentCtorValidationFailedException_Private_Static_Exception_Array_Int32_Int32_0;

		// Token: 0x040012DC RID: 4828
		private static readonly IntPtr NativeMethodInfoPtr_GetArgumentException_Private_Static_ArgumentException_ExceptionResource_0;

		// Token: 0x040012DD RID: 4829
		private static readonly IntPtr NativeMethodInfoPtr_GetArgumentNullException_Private_Static_ArgumentNullException_ExceptionArgument_0;

		// Token: 0x040012DE RID: 4830
		private static readonly IntPtr NativeMethodInfoPtr_IfNullAndNullsAreIllegalThenThrow_Internal_Static_Void_Object_ExceptionArgument_0;

		// Token: 0x040012DF RID: 4831
		private static readonly IntPtr NativeMethodInfoPtr_GetArgumentName_Internal_Static_String_ExceptionArgument_0;

		// Token: 0x040012E0 RID: 4832
		private static readonly IntPtr NativeMethodInfoPtr_GetArgumentOutOfRangeException_Private_Static_ArgumentOutOfRangeException_ExceptionArgument_ExceptionResource_0;

		// Token: 0x040012E1 RID: 4833
		private static readonly IntPtr NativeMethodInfoPtr_ThrowStartIndexArgumentOutOfRange_ArgumentOutOfRange_Index_Internal_Static_Void_0;

		// Token: 0x040012E2 RID: 4834
		private static readonly IntPtr NativeMethodInfoPtr_ThrowCountArgumentOutOfRange_ArgumentOutOfRange_Count_Internal_Static_Void_0;

		// Token: 0x040012E3 RID: 4835
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceName_Internal_Static_String_ExceptionResource_0;

		// Token: 0x0200017F RID: 383
		private sealed class MethodInfoStoreGeneric_IfNullAndNullsAreIllegalThenThrow_Internal_Static_Void_Object_ExceptionArgument_0<T>
		{
			// Token: 0x040012E4 RID: 4836
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ThrowHelper.NativeMethodInfoPtr_IfNullAndNullsAreIllegalThenThrow_Internal_Static_Void_Object_ExceptionArgument_0, Il2CppClassPointerStore<ThrowHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
