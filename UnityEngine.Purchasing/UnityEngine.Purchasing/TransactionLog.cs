using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200002E RID: 46
	public class TransactionLog : Object
	{
		// Token: 0x06000180 RID: 384 RVA: 0x000094C8 File Offset: 0x000076C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158879, XrefRangeEnd = 1158892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransactionLog(ILogger logger, string persistentDataPath)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(persistentDataPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransactionLog.NativeMethodInfoPtr__ctor_Public_Void_ILogger_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00009544 File Offset: 0x00007744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158892, XrefRangeEnd = 1158896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasRecordOf(string transactionID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(transactionID);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransactionLog.NativeMethodInfoPtr_HasRecordOf_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000095AC File Offset: 0x000077AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158903, RefRangeEnd = 1158904, XrefRangeStart = 1158896, XrefRangeEnd = 1158903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Record(string transactionID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(transactionID);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransactionLog.NativeMethodInfoPtr_Record_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00009608 File Offset: 0x00007808
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1158927, RefRangeEnd = 1158930, XrefRangeStart = 1158904, XrefRangeEnd = 1158927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetRecordPath(string transactionID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(transactionID);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransactionLog.NativeMethodInfoPtr_GetRecordPath_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000966C File Offset: 0x0000786C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158930, XrefRangeEnd = 1158949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ComputeHash(string transactionID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(transactionID);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransactionLog.NativeMethodInfoPtr_ComputeHash_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000096C0 File Offset: 0x000078C0
		// Note: this type is marked as 'beforefieldinit'.
		static TransactionLog()
		{
			Il2CppClassPointerStore<TransactionLog>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "TransactionLog");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr);
			TransactionLog.NativeFieldInfoPtr_logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr, "logger");
			TransactionLog.NativeFieldInfoPtr_persistentDataPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr, "persistentDataPath");
			TransactionLog.NativeMethodInfoPtr__ctor_Public_Void_ILogger_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr, 100663471);
			TransactionLog.NativeMethodInfoPtr_HasRecordOf_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr, 100663472);
			TransactionLog.NativeMethodInfoPtr_Record_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr, 100663473);
			TransactionLog.NativeMethodInfoPtr_GetRecordPath_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr, 100663474);
			TransactionLog.NativeMethodInfoPtr_ComputeHash_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransactionLog>.NativeClassPtr, 100663475);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000027B0 File Offset: 0x000009B0
		public TransactionLog(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000977C File Offset: 0x0000797C
		// (set) Token: 0x06000188 RID: 392 RVA: 0x000097B0 File Offset: 0x000079B0
		public unsafe ILogger logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransactionLog.NativeFieldInfoPtr_logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransactionLog.NativeFieldInfoPtr_logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000097D8 File Offset: 0x000079D8
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00009801 File Offset: 0x00007A01
		public unsafe string persistentDataPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransactionLog.NativeFieldInfoPtr_persistentDataPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransactionLog.NativeFieldInfoPtr_persistentDataPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeFieldInfoPtr_logger;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeFieldInfoPtr_persistentDataPath;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ILogger_String_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_HasRecordOf_Public_Boolean_String_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_Record_Public_Void_String_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_GetRecordPath_Private_String_String_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHash_Internal_Static_String_String_0;
	}
}
