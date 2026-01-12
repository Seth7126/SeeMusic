using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data.Common
{
	// Token: 0x020000C1 RID: 193
	[ObfuscatedName("System.Data.Common.ADP")]
	public static class ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique : Object
	{
		// Token: 0x0600116A RID: 4458 RVA: 0x00062CE8 File Offset: 0x00060EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711115, XrefRangeEnd = 711122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceException(string trace, Exception e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(trace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_TraceException_Private_Static_Void_String_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x00062D4C File Offset: 0x00060F4C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 711134, RefRangeEnd = 711140, XrefRangeStart = 711122, XrefRangeEnd = 711134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceExceptionAsReturnValue(Exception e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_TraceExceptionAsReturnValue_Internal_Static_Void_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x00062D98 File Offset: 0x00060F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711140, XrefRangeEnd = 711152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceExceptionWithoutRethrow(Exception e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_TraceExceptionWithoutRethrow_Internal_Static_Void_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x00062DE4 File Offset: 0x00060FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711152, XrefRangeEnd = 711160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentException Argument(string error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_Argument_Internal_Static_ArgumentException_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentException>(intPtr3) : null;
			}
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00062E44 File Offset: 0x00061044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711160, XrefRangeEnd = 711168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException ArgumentOutOfRange(string parameterName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(parameterName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_ArgumentOutOfRange_Internal_Static_ArgumentOutOfRangeException_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
			}
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x00062EA4 File Offset: 0x000610A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 711176, RefRangeEnd = 711178, XrefRangeStart = 711168, XrefRangeEnd = 711176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException ArgumentOutOfRange(string message, string parameterName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parameterName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_ArgumentOutOfRange_Internal_Static_ArgumentOutOfRangeException_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00062F1C File Offset: 0x0006111C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711178, XrefRangeEnd = 711186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvalidOperationException InvalidOperation(string error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidOperation_Internal_Static_InvalidOperationException_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvalidOperationException>(intPtr3) : null;
			}
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x00062F7C File Offset: 0x0006117C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 711194, RefRangeEnd = 711195, XrefRangeStart = 711186, XrefRangeEnd = 711194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NotSupportedException NotSupported(string error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_NotSupported_Internal_Static_NotSupportedException_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NotSupportedException>(intPtr3) : null;
			}
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x00062FDC File Offset: 0x000611DC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 711231, RefRangeEnd = 711245, XrefRangeStart = 711195, XrefRangeEnd = 711231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsCatchableExceptionType(Exception e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_IsCatchableExceptionType_Internal_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x00063034 File Offset: 0x00061234
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 711278, RefRangeEnd = 711280, XrefRangeStart = 711245, XrefRangeEnd = 711278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsCatchableOrSecurityExceptionType(Exception e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_IsCatchableOrSecurityExceptionType_Internal_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0006308C File Offset: 0x0006128C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 711292, RefRangeEnd = 711295, XrefRangeStart = 711280, XrefRangeEnd = 711292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException InvalidEnumerationValue(Type type, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidEnumerationValue_Internal_Static_ArgumentOutOfRangeException_Type_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x00063100 File Offset: 0x00061300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711295, XrefRangeEnd = 711301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception InvalidSeekOrigin(string parameterName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(parameterName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidSeekOrigin_Internal_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x00063160 File Offset: 0x00061360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711301, XrefRangeEnd = 711311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException InvalidAcceptRejectRule(AcceptRejectRule value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidAcceptRejectRule_Internal_Static_ArgumentOutOfRangeException_AcceptRejectRule_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
			}
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x000631BC File Offset: 0x000613BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711311, XrefRangeEnd = 711321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException InvalidMissingSchemaAction(MissingSchemaAction value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidMissingSchemaAction_Internal_Static_ArgumentOutOfRangeException_MissingSchemaAction_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
			}
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x00063218 File Offset: 0x00061418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711321, XrefRangeEnd = 711331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException InvalidRule(Rule value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidRule_Internal_Static_ArgumentOutOfRangeException_Rule_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x00063274 File Offset: 0x00061474
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 711345, RefRangeEnd = 711352, XrefRangeStart = 711331, XrefRangeEnd = 711345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception WrongType(Type got, Type expected)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(got);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expected);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_WrongType_Internal_Static_Exception_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x000632EC File Offset: 0x000614EC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique()
		{
			Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.Common", "ADP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_stackOverflowType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "s_stackOverflowType");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_outOfMemoryType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "s_outOfMemoryType");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_threadAbortType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "s_threadAbortType");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_nullReferenceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "s_nullReferenceType");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_accessViolationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "s_accessViolationType");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_securityType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "s_securityType");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_StrEmpty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "StrEmpty");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_AzureSqlServerEndpoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "AzureSqlServerEndpoints");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_PtrZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "PtrZero");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_PtrSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, "PtrSize");
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_TraceException_Private_Static_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665933);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_TraceExceptionAsReturnValue_Internal_Static_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665934);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_TraceExceptionWithoutRethrow_Internal_Static_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665935);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_Argument_Internal_Static_ArgumentException_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665936);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_ArgumentOutOfRange_Internal_Static_ArgumentOutOfRangeException_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665937);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_ArgumentOutOfRange_Internal_Static_ArgumentOutOfRangeException_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665938);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidOperation_Internal_Static_InvalidOperationException_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665939);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_NotSupported_Internal_Static_NotSupportedException_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665940);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_IsCatchableExceptionType_Internal_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665941);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_IsCatchableOrSecurityExceptionType_Internal_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665942);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidEnumerationValue_Internal_Static_ArgumentOutOfRangeException_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665943);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidSeekOrigin_Internal_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665944);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidAcceptRejectRule_Internal_Static_ArgumentOutOfRangeException_AcceptRejectRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665945);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidMissingSchemaAction_Internal_Static_ArgumentOutOfRangeException_MissingSchemaAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665946);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_InvalidRule_Internal_Static_ArgumentOutOfRangeException_Rule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665947);
			ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeMethodInfoPtr_WrongType_Internal_Static_Exception_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique>.NativeClassPtr, 100665948);
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x000022B0 File Offset: 0x000004B0
		public ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x00063524 File Offset: 0x00061724
		// (set) Token: 0x0600117D RID: 4477 RVA: 0x0006354F File Offset: 0x0006174F
		public unsafe static Type s_stackOverflowType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_stackOverflowType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_stackOverflowType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x00063564 File Offset: 0x00061764
		// (set) Token: 0x0600117F RID: 4479 RVA: 0x0006358F File Offset: 0x0006178F
		public unsafe static Type s_outOfMemoryType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_outOfMemoryType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_outOfMemoryType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x000635A4 File Offset: 0x000617A4
		// (set) Token: 0x06001181 RID: 4481 RVA: 0x000635CF File Offset: 0x000617CF
		public unsafe static Type s_threadAbortType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_threadAbortType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_threadAbortType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x000635E4 File Offset: 0x000617E4
		// (set) Token: 0x06001183 RID: 4483 RVA: 0x0006360F File Offset: 0x0006180F
		public unsafe static Type s_nullReferenceType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_nullReferenceType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_nullReferenceType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x00063624 File Offset: 0x00061824
		// (set) Token: 0x06001185 RID: 4485 RVA: 0x0006364F File Offset: 0x0006184F
		public unsafe static Type s_accessViolationType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_accessViolationType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_accessViolationType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x00063664 File Offset: 0x00061864
		// (set) Token: 0x06001187 RID: 4487 RVA: 0x0006368F File Offset: 0x0006188F
		public unsafe static Type s_securityType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_securityType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_s_securityType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x000636A4 File Offset: 0x000618A4
		// (set) Token: 0x06001189 RID: 4489 RVA: 0x000636C4 File Offset: 0x000618C4
		public unsafe static string StrEmpty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_StrEmpty, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_StrEmpty, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x000636DC File Offset: 0x000618DC
		// (set) Token: 0x0600118B RID: 4491 RVA: 0x00063707 File Offset: 0x00061907
		public unsafe static Il2CppStringArray AzureSqlServerEndpoints
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_AzureSqlServerEndpoints, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_AzureSqlServerEndpoints, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x0006371C File Offset: 0x0006191C
		// (set) Token: 0x0600118D RID: 4493 RVA: 0x0006373A File Offset: 0x0006193A
		public unsafe static IntPtr PtrZero
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_PtrZero, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_PtrZero, (void*)(&value));
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x0006374C File Offset: 0x0006194C
		// (set) Token: 0x0600118F RID: 4495 RVA: 0x0006376A File Offset: 0x0006196A
		public unsafe static int PtrSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_PtrSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectPrivateAbstractSealedTys_StTys_AzStInTys_Unique.NativeFieldInfoPtr_PtrSize, (void*)(&value));
			}
		}

		// Token: 0x04000E63 RID: 3683
		private static readonly IntPtr NativeFieldInfoPtr_s_stackOverflowType;

		// Token: 0x04000E64 RID: 3684
		private static readonly IntPtr NativeFieldInfoPtr_s_outOfMemoryType;

		// Token: 0x04000E65 RID: 3685
		private static readonly IntPtr NativeFieldInfoPtr_s_threadAbortType;

		// Token: 0x04000E66 RID: 3686
		private static readonly IntPtr NativeFieldInfoPtr_s_nullReferenceType;

		// Token: 0x04000E67 RID: 3687
		private static readonly IntPtr NativeFieldInfoPtr_s_accessViolationType;

		// Token: 0x04000E68 RID: 3688
		private static readonly IntPtr NativeFieldInfoPtr_s_securityType;

		// Token: 0x04000E69 RID: 3689
		private static readonly IntPtr NativeFieldInfoPtr_StrEmpty;

		// Token: 0x04000E6A RID: 3690
		private static readonly IntPtr NativeFieldInfoPtr_AzureSqlServerEndpoints;

		// Token: 0x04000E6B RID: 3691
		private static readonly IntPtr NativeFieldInfoPtr_PtrZero;

		// Token: 0x04000E6C RID: 3692
		private static readonly IntPtr NativeFieldInfoPtr_PtrSize;

		// Token: 0x04000E6D RID: 3693
		private static readonly IntPtr NativeMethodInfoPtr_TraceException_Private_Static_Void_String_Exception_0;

		// Token: 0x04000E6E RID: 3694
		private static readonly IntPtr NativeMethodInfoPtr_TraceExceptionAsReturnValue_Internal_Static_Void_Exception_0;

		// Token: 0x04000E6F RID: 3695
		private static readonly IntPtr NativeMethodInfoPtr_TraceExceptionWithoutRethrow_Internal_Static_Void_Exception_0;

		// Token: 0x04000E70 RID: 3696
		private static readonly IntPtr NativeMethodInfoPtr_Argument_Internal_Static_ArgumentException_String_0;

		// Token: 0x04000E71 RID: 3697
		private static readonly IntPtr NativeMethodInfoPtr_ArgumentOutOfRange_Internal_Static_ArgumentOutOfRangeException_String_0;

		// Token: 0x04000E72 RID: 3698
		private static readonly IntPtr NativeMethodInfoPtr_ArgumentOutOfRange_Internal_Static_ArgumentOutOfRangeException_String_String_0;

		// Token: 0x04000E73 RID: 3699
		private static readonly IntPtr NativeMethodInfoPtr_InvalidOperation_Internal_Static_InvalidOperationException_String_0;

		// Token: 0x04000E74 RID: 3700
		private static readonly IntPtr NativeMethodInfoPtr_NotSupported_Internal_Static_NotSupportedException_String_0;

		// Token: 0x04000E75 RID: 3701
		private static readonly IntPtr NativeMethodInfoPtr_IsCatchableExceptionType_Internal_Static_Boolean_Exception_0;

		// Token: 0x04000E76 RID: 3702
		private static readonly IntPtr NativeMethodInfoPtr_IsCatchableOrSecurityExceptionType_Internal_Static_Boolean_Exception_0;

		// Token: 0x04000E77 RID: 3703
		private static readonly IntPtr NativeMethodInfoPtr_InvalidEnumerationValue_Internal_Static_ArgumentOutOfRangeException_Type_Int32_0;

		// Token: 0x04000E78 RID: 3704
		private static readonly IntPtr NativeMethodInfoPtr_InvalidSeekOrigin_Internal_Static_Exception_String_0;

		// Token: 0x04000E79 RID: 3705
		private static readonly IntPtr NativeMethodInfoPtr_InvalidAcceptRejectRule_Internal_Static_ArgumentOutOfRangeException_AcceptRejectRule_0;

		// Token: 0x04000E7A RID: 3706
		private static readonly IntPtr NativeMethodInfoPtr_InvalidMissingSchemaAction_Internal_Static_ArgumentOutOfRangeException_MissingSchemaAction_0;

		// Token: 0x04000E7B RID: 3707
		private static readonly IntPtr NativeMethodInfoPtr_InvalidRule_Internal_Static_ArgumentOutOfRangeException_Rule_0;

		// Token: 0x04000E7C RID: 3708
		private static readonly IntPtr NativeMethodInfoPtr_WrongType_Internal_Static_Exception_Type_Type_0;
	}
}
