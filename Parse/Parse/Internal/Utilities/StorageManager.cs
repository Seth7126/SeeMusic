using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Internal.Utilities
{
	// Token: 0x020000B8 RID: 184
	public static class StorageManager : Object
	{
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00024044 File Offset: 0x00022244
		public unsafe static string PersistentStorageFilePath
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1019143, RefRangeEnd = 1019147, XrefRangeStart = 1019120, XrefRangeEnd = 1019143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.NativeMethodInfoPtr_get_PersistentStorageFilePath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00024080 File Offset: 0x00022280
		public unsafe static string FallbackPersistentStorageFilePath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019147, XrefRangeEnd = 1019151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.NativeMethodInfoPtr_get_FallbackPersistentStorageFilePath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x000240BC File Offset: 0x000222BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1019162, RefRangeEnd = 1019163, XrefRangeStart = 1019151, XrefRangeEnd = 1019162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task WriteToAsync(this FileInfo file, string content)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(file);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(content);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.NativeMethodInfoPtr_WriteToAsync_Public_Static_Task_FileInfo_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00024134 File Offset: 0x00022334
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1019177, RefRangeEnd = 1019179, XrefRangeStart = 1019163, XrefRangeEnd = 1019177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<string> ReadAllTextAsync(this FileInfo file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.NativeMethodInfoPtr_ReadAllTextAsync_Public_Static_Task_1_String_FileInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00024194 File Offset: 0x00022394
		public unsafe static FileInfo PersistentStorageFileWrapper
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1019203, RefRangeEnd = 1019204, XrefRangeStart = 1019179, XrefRangeEnd = 1019203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.NativeMethodInfoPtr_get_PersistentStorageFileWrapper_Public_Static_get_FileInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x000241DC File Offset: 0x000223DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1019218, RefRangeEnd = 1019220, XrefRangeStart = 1019204, XrefRangeEnd = 1019218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileInfo GetWrapperForRelativePersistentStorageFilePath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.NativeMethodInfoPtr_GetWrapperForRelativePersistentStorageFilePath_Public_Static_FileInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0002423C File Offset: 0x0002243C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019220, XrefRangeEnd = 1019231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task TransferAsync(string originFilePath, string targetFilePath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(originFilePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetFilePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.NativeMethodInfoPtr_TransferAsync_Public_Static_Task_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x000242B4 File Offset: 0x000224B4
		// Note: this type is marked as 'beforefieldinit'.
		static StorageManager()
		{
			Il2CppClassPointerStore<StorageManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Internal.Utilities", "StorageManager");
			StorageManager.NativeFieldInfoPtr_field_Private_Static_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, "<FallbackPersistentStorageFilePath>k__BackingField");
			StorageManager.NativeMethodInfoPtr_get_PersistentStorageFilePath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, 100664117);
			StorageManager.NativeMethodInfoPtr_get_FallbackPersistentStorageFilePath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, 100664118);
			StorageManager.NativeMethodInfoPtr_WriteToAsync_Public_Static_Task_FileInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, 100664119);
			StorageManager.NativeMethodInfoPtr_ReadAllTextAsync_Public_Static_Task_1_String_FileInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, 100664120);
			StorageManager.NativeMethodInfoPtr_get_PersistentStorageFileWrapper_Public_Static_get_FileInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, 100664121);
			StorageManager.NativeMethodInfoPtr_GetWrapperForRelativePersistentStorageFilePath_Public_Static_FileInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, 100664122);
			StorageManager.NativeMethodInfoPtr_TransferAsync_Public_Static_Task_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, 100664123);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00002409 File Offset: 0x00000609
		public StorageManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0002437C File Offset: 0x0002257C
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x0002439C File Offset: 0x0002259C
		public unsafe static string field_Private_Static_String_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StorageManager.NativeFieldInfoPtr_field_Private_Static_String_0, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StorageManager.NativeFieldInfoPtr_field_Private_Static_String_0, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_String_0;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr_get_PersistentStorageFilePath_Public_Static_get_String_0;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeMethodInfoPtr_get_FallbackPersistentStorageFilePath_Public_Static_get_String_0;

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeMethodInfoPtr_WriteToAsync_Public_Static_Task_FileInfo_String_0;

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllTextAsync_Public_Static_Task_1_String_FileInfo_0;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeMethodInfoPtr_get_PersistentStorageFileWrapper_Public_Static_get_FileInfo_0;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeMethodInfoPtr_GetWrapperForRelativePersistentStorageFilePath_Public_Static_FileInfo_String_0;

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeMethodInfoPtr_TransferAsync_Public_Static_Task_String_String_0;

		// Token: 0x020000B9 RID: 185
		[ObfuscatedName("Parse.Internal.Utilities.StorageManager/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06000690 RID: 1680 RVA: 0x000243B4 File Offset: 0x000225B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000691 RID: 1681 RVA: 0x00024400 File Offset: 0x00022600
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018943, XrefRangeEnd = 1018954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__0_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__0_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000692 RID: 1682 RVA: 0x00024444 File Offset: 0x00022644
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664125);
				StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__0_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664126);
			}

			// Token: 0x06000693 RID: 1683 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001AE RID: 430
			// (get) Token: 0x06000694 RID: 1684 RVA: 0x000244AC File Offset: 0x000226AC
			// (set) Token: 0x06000695 RID: 1685 RVA: 0x000244D7 File Offset: 0x000226D7
			public unsafe static StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StorageManager.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004B7 RID: 1207
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004B8 RID: 1208
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004B9 RID: 1209
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__0_0_Internal_Void_0;
		}

		// Token: 0x020000BA RID: 186
		[ObfuscatedName("Parse.Internal.Utilities.StorageManager/<WriteToAsync>d__6")]
		public sealed class _WriteToAsync_d__6 : ValueType
		{
			// Token: 0x06000696 RID: 1686 RVA: 0x000244EC File Offset: 0x000226EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018954, XrefRangeEnd = 1018989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager._WriteToAsync_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000697 RID: 1687 RVA: 0x00024534 File Offset: 0x00022734
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018989, XrefRangeEnd = 1019005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager._WriteToAsync_d__6.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000698 RID: 1688 RVA: 0x00024594 File Offset: 0x00022794
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteToAsync_d__6()
			{
				Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, "<WriteToAsync>d__6");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr);
				StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr, "<>1__state");
				StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr, "<>t__builder");
				StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_file = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr, "file");
				StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr, "content");
				StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr, "<stream>5__2");
				StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr, "<>u__1");
				StorageManager._WriteToAsync_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr, 100664127);
				StorageManager._WriteToAsync_d__6.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr, 100664128);
			}

			// Token: 0x06000699 RID: 1689 RVA: 0x00006FF3 File Offset: 0x000051F3
			public _WriteToAsync_d__6(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600069A RID: 1690 RVA: 0x0002465F File Offset: 0x0002285F
			public _WriteToAsync_d__6()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageManager._WriteToAsync_d__6>.NativeClassPtr))
			{
			}

			// Token: 0x170001AF RID: 431
			// (get) Token: 0x0600069B RID: 1691 RVA: 0x00024674 File Offset: 0x00022874
			// (set) Token: 0x0600069C RID: 1692 RVA: 0x0002469C File Offset: 0x0002289C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001B0 RID: 432
			// (get) Token: 0x0600069D RID: 1693 RVA: 0x000246C0 File Offset: 0x000228C0
			// (set) Token: 0x0600069E RID: 1694 RVA: 0x000246F2 File Offset: 0x000228F2
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170001B1 RID: 433
			// (get) Token: 0x0600069F RID: 1695 RVA: 0x00024728 File Offset: 0x00022928
			// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0002475C File Offset: 0x0002295C
			public unsafe FileInfo file
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_file);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_file), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B2 RID: 434
			// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00024784 File Offset: 0x00022984
			// (set) Token: 0x060006A2 RID: 1698 RVA: 0x000247AD File Offset: 0x000229AD
			public unsafe string content
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_content);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr_content), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001B3 RID: 435
			// (get) Token: 0x060006A3 RID: 1699 RVA: 0x000247D4 File Offset: 0x000229D4
			// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00024808 File Offset: 0x00022A08
			public unsafe FileStream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00024830 File Offset: 0x00022A30
			// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00024862 File Offset: 0x00022A62
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._WriteToAsync_d__6.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040004BA RID: 1210
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004BB RID: 1211
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004BC RID: 1212
			private static readonly IntPtr NativeFieldInfoPtr_file;

			// Token: 0x040004BD RID: 1213
			private static readonly IntPtr NativeFieldInfoPtr_content;

			// Token: 0x040004BE RID: 1214
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x040004BF RID: 1215
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004C0 RID: 1216
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004C1 RID: 1217
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x020000BB RID: 187
		[ObfuscatedName("Parse.Internal.Utilities.StorageManager/<ReadAllTextAsync>d__7")]
		public sealed class _ReadAllTextAsync_d__7 : ValueType
		{
			// Token: 0x060006A7 RID: 1703 RVA: 0x00024898 File Offset: 0x00022A98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019005, XrefRangeEnd = 1019032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager._ReadAllTextAsync_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006A8 RID: 1704 RVA: 0x000248E0 File Offset: 0x00022AE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019032, XrefRangeEnd = 1019038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager._ReadAllTextAsync_d__7.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006A9 RID: 1705 RVA: 0x00024940 File Offset: 0x00022B40
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAllTextAsync_d__7()
			{
				Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, "<ReadAllTextAsync>d__7");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr);
				StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr, "<>1__state");
				StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr, "<>t__builder");
				StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr_file = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr, "file");
				StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr__reader_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr, "<reader>5__2");
				StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr, "<>u__1");
				StorageManager._ReadAllTextAsync_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr, 100664129);
				StorageManager._ReadAllTextAsync_d__7.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr, 100664130);
			}

			// Token: 0x060006AA RID: 1706 RVA: 0x00006FF3 File Offset: 0x000051F3
			public _ReadAllTextAsync_d__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006AB RID: 1707 RVA: 0x000249F7 File Offset: 0x00022BF7
			public _ReadAllTextAsync_d__7()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageManager._ReadAllTextAsync_d__7>.NativeClassPtr))
			{
			}

			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x060006AC RID: 1708 RVA: 0x00024A0C File Offset: 0x00022C0C
			// (set) Token: 0x060006AD RID: 1709 RVA: 0x00024A34 File Offset: 0x00022C34
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x060006AE RID: 1710 RVA: 0x00024A58 File Offset: 0x00022C58
			// (set) Token: 0x060006AF RID: 1711 RVA: 0x00024A8C File Offset: 0x00022C8C
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00024AB4 File Offset: 0x00022CB4
			// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00024AE8 File Offset: 0x00022CE8
			public unsafe FileInfo file
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr_file);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr_file), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B8 RID: 440
			// (get) Token: 0x060006B2 RID: 1714 RVA: 0x00024B10 File Offset: 0x00022D10
			// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00024B44 File Offset: 0x00022D44
			public unsafe StreamReader _reader_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr__reader_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr__reader_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B9 RID: 441
			// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00024B6C File Offset: 0x00022D6C
			// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00024BA0 File Offset: 0x00022DA0
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._ReadAllTextAsync_d__7.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004C2 RID: 1218
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004C3 RID: 1219
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004C4 RID: 1220
			private static readonly IntPtr NativeFieldInfoPtr_file;

			// Token: 0x040004C5 RID: 1221
			private static readonly IntPtr NativeFieldInfoPtr__reader_5__2;

			// Token: 0x040004C6 RID: 1222
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004C7 RID: 1223
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004C8 RID: 1224
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x020000BC RID: 188
		[ObfuscatedName("Parse.Internal.Utilities.StorageManager/<TransferAsync>d__11")]
		public sealed class _TransferAsync_d__11 : ValueType
		{
			// Token: 0x060006B6 RID: 1718 RVA: 0x00024BC8 File Offset: 0x00022DC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019038, XrefRangeEnd = 1019116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager._TransferAsync_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006B7 RID: 1719 RVA: 0x00024C10 File Offset: 0x00022E10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019116, XrefRangeEnd = 1019120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageManager._TransferAsync_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006B8 RID: 1720 RVA: 0x00024C70 File Offset: 0x00022E70
			// Note: this type is marked as 'beforefieldinit'.
			static _TransferAsync_d__11()
			{
				Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageManager>.NativeClassPtr, "<TransferAsync>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr);
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "<>1__state");
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "<>t__builder");
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_originFilePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "originFilePath");
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_targetFilePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "targetFilePath");
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr__writer_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "<writer>5__2");
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr__reader_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "<reader>5__3");
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___7__wrap3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "<>7__wrap3");
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "<>u__1");
				StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, "<>u__2");
				StorageManager._TransferAsync_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, 100664131);
				StorageManager._TransferAsync_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr, 100664132);
			}

			// Token: 0x060006B9 RID: 1721 RVA: 0x00006FF3 File Offset: 0x000051F3
			public _TransferAsync_d__11(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006BA RID: 1722 RVA: 0x00024D77 File Offset: 0x00022F77
			public _TransferAsync_d__11()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageManager._TransferAsync_d__11>.NativeClassPtr))
			{
			}

			// Token: 0x170001BA RID: 442
			// (get) Token: 0x060006BB RID: 1723 RVA: 0x00024D8C File Offset: 0x00022F8C
			// (set) Token: 0x060006BC RID: 1724 RVA: 0x00024DB4 File Offset: 0x00022FB4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001BB RID: 443
			// (get) Token: 0x060006BD RID: 1725 RVA: 0x00024DD8 File Offset: 0x00022FD8
			// (set) Token: 0x060006BE RID: 1726 RVA: 0x00024E0A File Offset: 0x0002300A
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170001BC RID: 444
			// (get) Token: 0x060006BF RID: 1727 RVA: 0x00024E40 File Offset: 0x00023040
			// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00024E69 File Offset: 0x00023069
			public unsafe string originFilePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_originFilePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_originFilePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001BD RID: 445
			// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00024E90 File Offset: 0x00023090
			// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00024EB9 File Offset: 0x000230B9
			public unsafe string targetFilePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_targetFilePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr_targetFilePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001BE RID: 446
			// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00024EE0 File Offset: 0x000230E0
			// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00024F14 File Offset: 0x00023114
			public unsafe StreamWriter _writer_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr__writer_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr__writer_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001BF RID: 447
			// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00024F3C File Offset: 0x0002313C
			// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00024F70 File Offset: 0x00023170
			public unsafe StreamReader _reader_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr__reader_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr__reader_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00024F98 File Offset: 0x00023198
			// (set) Token: 0x060006C8 RID: 1736 RVA: 0x00024FCC File Offset: 0x000231CC
			public unsafe StreamWriter __7__wrap3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___7__wrap3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___7__wrap3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00024FF4 File Offset: 0x000231F4
			// (set) Token: 0x060006CA RID: 1738 RVA: 0x00025028 File Offset: 0x00023228
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x060006CB RID: 1739 RVA: 0x00025050 File Offset: 0x00023250
			// (set) Token: 0x060006CC RID: 1740 RVA: 0x00025082 File Offset: 0x00023282
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageManager._TransferAsync_d__11.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040004C9 RID: 1225
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004CA RID: 1226
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004CB RID: 1227
			private static readonly IntPtr NativeFieldInfoPtr_originFilePath;

			// Token: 0x040004CC RID: 1228
			private static readonly IntPtr NativeFieldInfoPtr_targetFilePath;

			// Token: 0x040004CD RID: 1229
			private static readonly IntPtr NativeFieldInfoPtr__writer_5__2;

			// Token: 0x040004CE RID: 1230
			private static readonly IntPtr NativeFieldInfoPtr__reader_5__3;

			// Token: 0x040004CF RID: 1231
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap3;

			// Token: 0x040004D0 RID: 1232
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004D1 RID: 1233
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040004D2 RID: 1234
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004D3 RID: 1235
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
