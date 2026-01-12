using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000030 RID: 48
	public class HashGeneratorResult : Object
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0001ACA4 File Offset: 0x00018EA4
		public unsafe string CodeHash
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 504645, RefRangeEnd = 504651, XrefRangeStart = 504645, XrefRangeEnd = 504651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_get_CodeHash_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0001ACF0 File Offset: 0x00018EF0
		public unsafe string SummaryHash
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 504645, RefRangeEnd = 504651, XrefRangeStart = 504645, XrefRangeEnd = 504651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_get_SummaryHash_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0001AD3C File Offset: 0x00018F3C
		public unsafe Il2CppReferenceArray<FileHash> FileHashes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_get_FileHashes_Public_get_Il2CppReferenceArray_1_FileHash_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FileHash>>(intPtr3) : null;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0001AD94 File Offset: 0x00018F94
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x0001ADE0 File Offset: 0x00018FE0
		public unsafe string ErrorMessage
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_get_ErrorMessage_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_set_ErrorMessage_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0001AE3C File Offset: 0x0001903C
		public unsafe bool Success
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 576727, RefRangeEnd = 576730, XrefRangeStart = 576727, XrefRangeEnd = 576730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_get_Success_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001AE8C File Offset: 0x0001908C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1098373, RefRangeEnd = 1098375, XrefRangeStart = 1098368, XrefRangeEnd = 1098373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HashGeneratorResult FromError(string errorMessage)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(errorMessage);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_FromError_Internal_Static_HashGeneratorResult_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashGeneratorResult>(intPtr3) : null;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001AEEC File Offset: 0x000190EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098375, XrefRangeEnd = 1098380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HashGeneratorResult FromBuildHashes(BuildHashes buildHashes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buildHashes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_FromBuildHashes_Internal_Static_HashGeneratorResult_BuildHashes_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashGeneratorResult>(intPtr3) : null;
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001AF4C File Offset: 0x0001914C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098382, RefRangeEnd = 1098383, XrefRangeStart = 1098380, XrefRangeEnd = 1098382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasFileHash(string hash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hash);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr_HasFileHash_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001AFB4 File Offset: 0x000191B4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HashGeneratorResult()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResult.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001B000 File Offset: 0x00019200
		// Note: this type is marked as 'beforefieldinit'.
		static HashGeneratorResult()
		{
			Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "HashGeneratorResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr);
			HashGeneratorResult.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, "<ErrorMessage>k__BackingField");
			HashGeneratorResult.NativeFieldInfoPtr_summaryCodeHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, "summaryCodeHash");
			HashGeneratorResult.NativeFieldInfoPtr_buildHashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, "buildHashes");
			HashGeneratorResult.NativeMethodInfoPtr_get_CodeHash_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664155);
			HashGeneratorResult.NativeMethodInfoPtr_get_SummaryHash_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664156);
			HashGeneratorResult.NativeMethodInfoPtr_get_FileHashes_Public_get_Il2CppReferenceArray_1_FileHash_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664157);
			HashGeneratorResult.NativeMethodInfoPtr_get_ErrorMessage_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664158);
			HashGeneratorResult.NativeMethodInfoPtr_set_ErrorMessage_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664159);
			HashGeneratorResult.NativeMethodInfoPtr_get_Success_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664160);
			HashGeneratorResult.NativeMethodInfoPtr_FromError_Internal_Static_HashGeneratorResult_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664161);
			HashGeneratorResult.NativeMethodInfoPtr_FromBuildHashes_Internal_Static_HashGeneratorResult_BuildHashes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664162);
			HashGeneratorResult.NativeMethodInfoPtr_HasFileHash_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664163);
			HashGeneratorResult.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResult>.NativeClassPtr, 100664164);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0000222C File Offset: 0x0000042C
		public HashGeneratorResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0001B134 File Offset: 0x00019334
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0001B15D File Offset: 0x0001935D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HashGeneratorResult.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HashGeneratorResult.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0001B184 File Offset: 0x00019384
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0001B1AD File Offset: 0x000193AD
		public unsafe string summaryCodeHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HashGeneratorResult.NativeFieldInfoPtr_summaryCodeHash);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HashGeneratorResult.NativeFieldInfoPtr_summaryCodeHash), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0001B1D4 File Offset: 0x000193D4
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x0001B208 File Offset: 0x00019408
		public unsafe BuildHashes buildHashes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HashGeneratorResult.NativeFieldInfoPtr_buildHashes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BuildHashes>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HashGeneratorResult.NativeFieldInfoPtr_buildHashes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeFieldInfoPtr_summaryCodeHash;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeFieldInfoPtr_buildHashes;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeMethodInfoPtr_get_CodeHash_Public_get_String_0;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeMethodInfoPtr_get_SummaryHash_Public_get_String_0;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeMethodInfoPtr_get_FileHashes_Public_get_Il2CppReferenceArray_1_FileHash_0;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr_get_ErrorMessage_Public_get_String_0;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr_set_ErrorMessage_Private_set_Void_String_0;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeMethodInfoPtr_get_Success_Public_get_Boolean_0;

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeMethodInfoPtr_FromError_Internal_Static_HashGeneratorResult_String_0;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeMethodInfoPtr_FromBuildHashes_Internal_Static_HashGeneratorResult_BuildHashes_0;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeMethodInfoPtr_HasFileHash_Public_Boolean_String_0;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
