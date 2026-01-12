using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x0200002A RID: 42
	public class BuildHashes : Object
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00019300 File Offset: 0x00017500
		public unsafe string BuildPath
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.NativeMethodInfoPtr_get_BuildPath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0001934C File Offset: 0x0001754C
		public unsafe Il2CppReferenceArray<FileHash> FileHashes
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.NativeMethodInfoPtr_get_FileHashes_Public_get_Il2CppReferenceArray_1_FileHash_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FileHash>>(intPtr3) : null;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000193A4 File Offset: 0x000175A4
		public unsafe string SummaryHash
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.NativeMethodInfoPtr_get_SummaryHash_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000193F0 File Offset: 0x000175F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097918, XrefRangeEnd = 1097945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BuildHashes(string buildPath, List<FileHash> fileHashes, SHA1Wrapper sha1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(buildPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fileHashes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sha1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.NativeMethodInfoPtr__ctor_Internal_Void_String_List_1_FileHash_SHA1Wrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00019484 File Offset: 0x00017684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097945, XrefRangeEnd = 1097949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BuildHashes(string buildPath, Il2CppReferenceArray<FileHash> fileHashes, string summaryHash)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(buildPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fileHashes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(summaryHash);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_FileHash_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00019518 File Offset: 0x00017718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097949, XrefRangeEnd = 1097951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasFileHash(string hash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hash);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.NativeMethodInfoPtr_HasFileHash_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00019580 File Offset: 0x00017780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097951, XrefRangeEnd = 1098020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrintToConsole()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.NativeMethodInfoPtr_PrintToConsole_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000195C4 File Offset: 0x000177C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1098043, RefRangeEnd = 1098045, XrefRangeStart = 1098020, XrefRangeEnd = 1098043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CalculateSummaryCodeHash(List<FileHash> fileHashes, SHA1Wrapper sha1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileHashes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sha1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.NativeMethodInfoPtr_CalculateSummaryCodeHash_Private_String_List_1_FileHash_SHA1Wrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00019640 File Offset: 0x00017840
		// Note: this type is marked as 'beforefieldinit'.
		static BuildHashes()
		{
			Il2CppClassPointerStore<BuildHashes>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "BuildHashes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr);
			BuildHashes.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, "<BuildPath>k__BackingField");
			BuildHashes.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_FileHash_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, "<FileHashes>k__BackingField");
			BuildHashes.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, "<SummaryHash>k__BackingField");
			BuildHashes.NativeMethodInfoPtr_get_BuildPath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, 100664116);
			BuildHashes.NativeMethodInfoPtr_get_FileHashes_Public_get_Il2CppReferenceArray_1_FileHash_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, 100664117);
			BuildHashes.NativeMethodInfoPtr_get_SummaryHash_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, 100664118);
			BuildHashes.NativeMethodInfoPtr__ctor_Internal_Void_String_List_1_FileHash_SHA1Wrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, 100664119);
			BuildHashes.NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_FileHash_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, 100664120);
			BuildHashes.NativeMethodInfoPtr_HasFileHash_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, 100664121);
			BuildHashes.NativeMethodInfoPtr_PrintToConsole_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, 100664122);
			BuildHashes.NativeMethodInfoPtr_CalculateSummaryCodeHash_Private_String_List_1_FileHash_SHA1Wrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, 100664123);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000222C File Offset: 0x0000042C
		public BuildHashes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0001974C File Offset: 0x0001794C
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00019775 File Offset: 0x00017975
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuildHashes.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuildHashes.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0001979C File Offset: 0x0001799C
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x000197D0 File Offset: 0x000179D0
		public unsafe Il2CppReferenceArray<FileHash> field_Private_Il2CppReferenceArray_1_FileHash_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuildHashes.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_FileHash_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FileHash>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuildHashes.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_FileHash_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x000197F8 File Offset: 0x000179F8
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00019821 File Offset: 0x00017A21
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuildHashes.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuildHashes.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_FileHash_0;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeMethodInfoPtr_get_BuildPath_Public_get_String_0;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeMethodInfoPtr_get_FileHashes_Public_get_Il2CppReferenceArray_1_FileHash_0;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeMethodInfoPtr_get_SummaryHash_Public_get_String_0;

		// Token: 0x0400046D RID: 1133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_List_1_FileHash_SHA1Wrapper_0;

		// Token: 0x0400046E RID: 1134
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_FileHash_String_0;

		// Token: 0x0400046F RID: 1135
		private static readonly IntPtr NativeMethodInfoPtr_HasFileHash_Public_Boolean_String_0;

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeMethodInfoPtr_PrintToConsole_Public_Void_0;

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeMethodInfoPtr_CalculateSummaryCodeHash_Private_String_List_1_FileHash_SHA1Wrapper_0;

		// Token: 0x0200002B RID: 43
		[ObfuscatedName("CodeStage.AntiCheat.Genuine.CodeHash.BuildHashes/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique : Object
		{
			// Token: 0x060003FE RID: 1022 RVA: 0x00019848 File Offset: 0x00017A48
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003FF RID: 1023 RVA: 0x00019894 File Offset: 0x00017A94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097908, XrefRangeEnd = 1097918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int __ctor_b__9_0(FileHash x, FileHash y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeMethodInfoPtr___ctor_b__9_0_Internal_Int32_FileHash_FileHash_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000400 RID: 1024 RVA: 0x00019914 File Offset: 0x00017B14
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique()
			{
				Il2CppClassPointerStore<BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BuildHashes>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique>.NativeClassPtr);
				BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique>.NativeClassPtr, "<>9");
				BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique>.NativeClassPtr, "<>9__9_0");
				BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique>.NativeClassPtr, 100664125);
				BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeMethodInfoPtr___ctor_b__9_0_Internal_Int32_FileHash_FileHash_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique>.NativeClassPtr, 100664126);
			}

			// Token: 0x06000401 RID: 1025 RVA: 0x0000222C File Offset: 0x0000042C
			public ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000402 RID: 1026 RVA: 0x00019990 File Offset: 0x00017B90
			// (set) Token: 0x06000403 RID: 1027 RVA: 0x000199BB File Offset: 0x00017BBB
			public unsafe static BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x06000404 RID: 1028 RVA: 0x000199D0 File Offset: 0x00017BD0
			// (set) Token: 0x06000405 RID: 1029 RVA: 0x000199FB File Offset: 0x00017BFB
			public unsafe static Comparison<FileHash> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<FileHash>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BuildHashes.ObjectCompilerGeneratedNPrivateSealedObCo1FiUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000472 RID: 1138
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000473 RID: 1139
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04000474 RID: 1140
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000475 RID: 1141
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__9_0_Internal_Int32_FileHash_FileHash_0;
		}
	}
}
