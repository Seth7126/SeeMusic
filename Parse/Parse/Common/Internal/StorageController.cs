using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Common.Internal
{
	// Token: 0x020000DC RID: 220
	public class StorageController : Object
	{
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0002B4A8 File Offset: 0x000296A8
		public unsafe FileInfo File
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr_get_File_Private_get_FileInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x0002B500 File Offset: 0x00029700
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x0002B558 File Offset: 0x00029758
		public unsafe StorageController.StorageDictionary Storage
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr_get_Storage_Private_get_StorageDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StorageController.StorageDictionary>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr_set_Storage_Private_set_Void_StorageDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x0002B5B4 File Offset: 0x000297B4
		public unsafe TaskQueue Queue
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr_get_Queue_Private_get_TaskQueue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskQueue>(intPtr3) : null;
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0002B60C File Offset: 0x0002980C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1020629, RefRangeEnd = 1020630, XrefRangeStart = 1020612, XrefRangeEnd = 1020629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StorageController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0002B658 File Offset: 0x00029858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020630, XrefRangeEnd = 1020638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StorageController(FileInfo file)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr__ctor_Public_Void_FileInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0002B6BC File Offset: 0x000298BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020638, XrefRangeEnd = 1020657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IStorageDictionary<string, Object>> LoadAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr_LoadAsync_Public_Virtual_Final_New_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IStorageDictionary<string, Object>>>(intPtr3) : null;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0002B714 File Offset: 0x00029914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020657, XrefRangeEnd = 1020673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IStorageDictionary<string, Object>> SaveAsync(IDictionary<string, Object> contents)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contents);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_IStorageDictionary_2_String_Object_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IStorageDictionary<string, Object>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0002B784 File Offset: 0x00029984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020673, XrefRangeEnd = 1020686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<IStorageDictionary<string, Object>> _LoadAsync_b__13_0(Task toAwait)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr__LoadAsync_b__13_0_Private_Task_1_IStorageDictionary_2_String_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IStorageDictionary<string, Object>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0002B7F4 File Offset: 0x000299F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020686, XrefRangeEnd = 1020709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<IStorageDictionary<string, Object>> _LoadAsync_b__13_1(Task _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr__LoadAsync_b__13_1_Private_Task_1_IStorageDictionary_2_String_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IStorageDictionary<string, Object>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0002B864 File Offset: 0x00029A64
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IStorageDictionary<string, Object> _LoadAsync_b__13_2(Task __)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(__);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.NativeMethodInfoPtr__LoadAsync_b__13_2_Private_IStorageDictionary_2_String_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStorageDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0002B8D4 File Offset: 0x00029AD4
		// Note: this type is marked as 'beforefieldinit'.
		static StorageController()
		{
			Il2CppClassPointerStore<StorageController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "StorageController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageController>.NativeClassPtr);
			StorageController.NativeFieldInfoPtr_field_Private_FileInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController>.NativeClassPtr, "<File>k__BackingField");
			StorageController.NativeFieldInfoPtr_field_Private_StorageDictionary_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController>.NativeClassPtr, "<Storage>k__BackingField");
			StorageController.NativeFieldInfoPtr_field_Private_TaskQueue_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController>.NativeClassPtr, "<Queue>k__BackingField");
			StorageController.NativeMethodInfoPtr_get_File_Private_get_FileInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664279);
			StorageController.NativeMethodInfoPtr_get_Storage_Private_get_StorageDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664280);
			StorageController.NativeMethodInfoPtr_set_Storage_Private_set_Void_StorageDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664281);
			StorageController.NativeMethodInfoPtr_get_Queue_Private_get_TaskQueue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664282);
			StorageController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664283);
			StorageController.NativeMethodInfoPtr__ctor_Public_Void_FileInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664284);
			StorageController.NativeMethodInfoPtr_LoadAsync_Public_Virtual_Final_New_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664285);
			StorageController.NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_IStorageDictionary_2_String_Object_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664286);
			StorageController.NativeMethodInfoPtr__LoadAsync_b__13_0_Private_Task_1_IStorageDictionary_2_String_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664287);
			StorageController.NativeMethodInfoPtr__LoadAsync_b__13_1_Private_Task_1_IStorageDictionary_2_String_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664288);
			StorageController.NativeMethodInfoPtr__LoadAsync_b__13_2_Private_IStorageDictionary_2_String_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController>.NativeClassPtr, 100664289);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00002409 File Offset: 0x00000609
		public StorageController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x0002BA1C File Offset: 0x00029C1C
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x0002BA50 File Offset: 0x00029C50
		public unsafe FileInfo field_Private_FileInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.NativeFieldInfoPtr_field_Private_FileInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.NativeFieldInfoPtr_field_Private_FileInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x0002BA78 File Offset: 0x00029C78
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x0002BAAC File Offset: 0x00029CAC
		public unsafe StorageController.StorageDictionary field_Private_StorageDictionary_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.NativeFieldInfoPtr_field_Private_StorageDictionary_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageController.StorageDictionary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.NativeFieldInfoPtr_field_Private_StorageDictionary_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x0002BAD4 File Offset: 0x00029CD4
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x0002BB08 File Offset: 0x00029D08
		public unsafe TaskQueue field_Private_TaskQueue_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.NativeFieldInfoPtr_field_Private_TaskQueue_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.NativeFieldInfoPtr_field_Private_TaskQueue_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005A4 RID: 1444
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FileInfo_0;

		// Token: 0x040005A5 RID: 1445
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StorageDictionary_0;

		// Token: 0x040005A6 RID: 1446
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TaskQueue_0;

		// Token: 0x040005A7 RID: 1447
		private static readonly IntPtr NativeMethodInfoPtr_get_File_Private_get_FileInfo_0;

		// Token: 0x040005A8 RID: 1448
		private static readonly IntPtr NativeMethodInfoPtr_get_Storage_Private_get_StorageDictionary_0;

		// Token: 0x040005A9 RID: 1449
		private static readonly IntPtr NativeMethodInfoPtr_set_Storage_Private_set_Void_StorageDictionary_0;

		// Token: 0x040005AA RID: 1450
		private static readonly IntPtr NativeMethodInfoPtr_get_Queue_Private_get_TaskQueue_0;

		// Token: 0x040005AB RID: 1451
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040005AC RID: 1452
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FileInfo_0;

		// Token: 0x040005AD RID: 1453
		private static readonly IntPtr NativeMethodInfoPtr_LoadAsync_Public_Virtual_Final_New_Task_1_IStorageDictionary_2_String_Object_0;

		// Token: 0x040005AE RID: 1454
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_IStorageDictionary_2_String_Object_IDictionary_2_String_Object_0;

		// Token: 0x040005AF RID: 1455
		private static readonly IntPtr NativeMethodInfoPtr__LoadAsync_b__13_0_Private_Task_1_IStorageDictionary_2_String_Object_Task_0;

		// Token: 0x040005B0 RID: 1456
		private static readonly IntPtr NativeMethodInfoPtr__LoadAsync_b__13_1_Private_Task_1_IStorageDictionary_2_String_Object_Task_0;

		// Token: 0x040005B1 RID: 1457
		private static readonly IntPtr NativeMethodInfoPtr__LoadAsync_b__13_2_Private_IStorageDictionary_2_String_Object_Task_0;

		// Token: 0x020000DD RID: 221
		public class StorageDictionary : Object
		{
			// Token: 0x06000833 RID: 2099 RVA: 0x0002BB30 File Offset: 0x00029D30
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1020410, RefRangeEnd = 1020413, XrefRangeStart = 1020395, XrefRangeEnd = 1020410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StorageDictionary(FileInfo file)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(file);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr__ctor_Public_Void_FileInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000834 RID: 2100 RVA: 0x0002BB94 File Offset: 0x00029D94
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1020425, RefRangeEnd = 1020428, XrefRangeStart = 1020413, XrefRangeEnd = 1020425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task SaveAsync()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_SaveAsync_Internal_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x06000835 RID: 2101 RVA: 0x0002BBEC File Offset: 0x00029DEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020428, XrefRangeEnd = 1020442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task LoadAsync()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_LoadAsync_Internal_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x0002BC44 File Offset: 0x00029E44
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1020479, RefRangeEnd = 1020480, XrefRangeStart = 1020442, XrefRangeEnd = 1020479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Update(IDictionary<string, Object> contents)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(contents);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_Update_Internal_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000837 RID: 2103 RVA: 0x0002BCA0 File Offset: 0x00029EA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020480, XrefRangeEnd = 1020488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Task AddAsync(string key, Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_AddAsync_Public_Virtual_Final_New_Task_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x06000838 RID: 2104 RVA: 0x0002BD28 File Offset: 0x00029F28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020488, XrefRangeEnd = 1020496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Task RemoveAsync(string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_RemoveAsync_Public_Virtual_Final_New_Task_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000839 RID: 2105 RVA: 0x0002BD98 File Offset: 0x00029F98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020496, XrefRangeEnd = 1020503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool ContainsKey(string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000240 RID: 576
			// (get) Token: 0x0600083A RID: 2106 RVA: 0x0002BE00 File Offset: 0x0002A000
			public unsafe virtual IEnumerable<string> Keys
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020503, XrefRangeEnd = 1020510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
				}
			}

			// Token: 0x0600083B RID: 2107 RVA: 0x0002BE58 File Offset: 0x0002A058
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020510, XrefRangeEnd = 1020517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool TryGetValue(string key, out Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : new Object(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x17000241 RID: 577
			// (get) Token: 0x0600083C RID: 2108 RVA: 0x0002BEF0 File Offset: 0x0002A0F0
			public unsafe virtual IEnumerable<Object> Values
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020517, XrefRangeEnd = 1020524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Object>>(intPtr3) : null;
				}
			}

			// Token: 0x17000242 RID: 578
			public unsafe virtual Object this[string key]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020524, XrefRangeEnd = 1020531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
			}

			// Token: 0x17000243 RID: 579
			// (get) Token: 0x0600083E RID: 2110 RVA: 0x0002BFB8 File Offset: 0x0002A1B8
			public unsafe virtual int Count
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020531, XrefRangeEnd = 1020538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600083F RID: 2111 RVA: 0x0002C008 File Offset: 0x0002A208
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020538, XrefRangeEnd = 1020548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator<KeyValuePair<string, Object>> GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, Object>>>(intPtr3) : null;
			}

			// Token: 0x06000840 RID: 2112 RVA: 0x0002C060 File Offset: 0x0002A260
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020548, XrefRangeEnd = 1020558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000841 RID: 2113 RVA: 0x0002C0B8 File Offset: 0x0002A2B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020558, XrefRangeEnd = 1020580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadAsync_b__5_0(Task<string> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.NativeMethodInfoPtr__LoadAsync_b__5_0_Private_Void_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000842 RID: 2114 RVA: 0x0002C114 File Offset: 0x0002A314
			// Note: this type is marked as 'beforefieldinit'.
			static StorageDictionary()
			{
				Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageController>.NativeClassPtr, "StorageDictionary");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr);
				StorageController.StorageDictionary.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, "mutex");
				StorageController.StorageDictionary.NativeFieldInfoPtr_dictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, "dictionary");
				StorageController.StorageDictionary.NativeFieldInfoPtr_file = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, "file");
				StorageController.StorageDictionary.NativeMethodInfoPtr__ctor_Public_Void_FileInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664290);
				StorageController.StorageDictionary.NativeMethodInfoPtr_SaveAsync_Internal_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664291);
				StorageController.StorageDictionary.NativeMethodInfoPtr_LoadAsync_Internal_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664292);
				StorageController.StorageDictionary.NativeMethodInfoPtr_Update_Internal_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664293);
				StorageController.StorageDictionary.NativeMethodInfoPtr_AddAsync_Public_Virtual_Final_New_Task_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664294);
				StorageController.StorageDictionary.NativeMethodInfoPtr_RemoveAsync_Public_Virtual_Final_New_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664295);
				StorageController.StorageDictionary.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664296);
				StorageController.StorageDictionary.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664297);
				StorageController.StorageDictionary.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664298);
				StorageController.StorageDictionary.NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664299);
				StorageController.StorageDictionary.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664300);
				StorageController.StorageDictionary.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664301);
				StorageController.StorageDictionary.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664302);
				StorageController.StorageDictionary.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664303);
				StorageController.StorageDictionary.NativeMethodInfoPtr__LoadAsync_b__5_0_Private_Void_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, 100664304);
			}

			// Token: 0x06000843 RID: 2115 RVA: 0x00002409 File Offset: 0x00000609
			public StorageDictionary(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700023D RID: 573
			// (get) Token: 0x06000844 RID: 2116 RVA: 0x0002C2A8 File Offset: 0x0002A4A8
			// (set) Token: 0x06000845 RID: 2117 RVA: 0x0002C2DC File Offset: 0x0002A4DC
			public unsafe Object mutex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.StorageDictionary.NativeFieldInfoPtr_mutex);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.StorageDictionary.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700023E RID: 574
			// (get) Token: 0x06000846 RID: 2118 RVA: 0x0002C304 File Offset: 0x0002A504
			// (set) Token: 0x06000847 RID: 2119 RVA: 0x0002C338 File Offset: 0x0002A538
			public unsafe Dictionary<string, Object> dictionary
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.StorageDictionary.NativeFieldInfoPtr_dictionary);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.StorageDictionary.NativeFieldInfoPtr_dictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700023F RID: 575
			// (get) Token: 0x06000848 RID: 2120 RVA: 0x0002C360 File Offset: 0x0002A560
			// (set) Token: 0x06000849 RID: 2121 RVA: 0x0002C394 File Offset: 0x0002A594
			public unsafe FileInfo file
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.StorageDictionary.NativeFieldInfoPtr_file);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.StorageDictionary.NativeFieldInfoPtr_file), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005B2 RID: 1458
			private static readonly IntPtr NativeFieldInfoPtr_mutex;

			// Token: 0x040005B3 RID: 1459
			private static readonly IntPtr NativeFieldInfoPtr_dictionary;

			// Token: 0x040005B4 RID: 1460
			private static readonly IntPtr NativeFieldInfoPtr_file;

			// Token: 0x040005B5 RID: 1461
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FileInfo_0;

			// Token: 0x040005B6 RID: 1462
			private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Internal_Task_0;

			// Token: 0x040005B7 RID: 1463
			private static readonly IntPtr NativeMethodInfoPtr_LoadAsync_Internal_Task_0;

			// Token: 0x040005B8 RID: 1464
			private static readonly IntPtr NativeMethodInfoPtr_Update_Internal_Void_IDictionary_2_String_Object_0;

			// Token: 0x040005B9 RID: 1465
			private static readonly IntPtr NativeMethodInfoPtr_AddAsync_Public_Virtual_Final_New_Task_String_Object_0;

			// Token: 0x040005BA RID: 1466
			private static readonly IntPtr NativeMethodInfoPtr_RemoveAsync_Public_Virtual_Final_New_Task_String_0;

			// Token: 0x040005BB RID: 1467
			private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0;

			// Token: 0x040005BC RID: 1468
			private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_IEnumerable_1_String_0;

			// Token: 0x040005BD RID: 1469
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_Object_0;

			// Token: 0x040005BE RID: 1470
			private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_IEnumerable_1_Object_0;

			// Token: 0x040005BF RID: 1471
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Object_String_0;

			// Token: 0x040005C0 RID: 1472
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x040005C1 RID: 1473
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0;

			// Token: 0x040005C2 RID: 1474
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x040005C3 RID: 1475
			private static readonly IntPtr NativeMethodInfoPtr__LoadAsync_b__5_0_Private_Void_Task_1_String_0;

			// Token: 0x020000DE RID: 222
			[ObfuscatedName("Parse.Common.Internal.StorageController/StorageDictionary/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique : Object
			{
				// Token: 0x0600084A RID: 2122 RVA: 0x0002C3BC File Offset: 0x0002A5BC
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600084B RID: 2123 RVA: 0x0002C408 File Offset: 0x0002A608
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020393, XrefRangeEnd = 1020394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe string _Update_b__6_0(KeyValuePair<string, Object> p)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(p));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__Update_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x0600084C RID: 2124 RVA: 0x0002C470 File Offset: 0x0002A670
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020394, XrefRangeEnd = 1020395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Object _Update_b__6_1(KeyValuePair<string, Object> p)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(p));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__Update_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x0600084D RID: 2125 RVA: 0x0002C4E4 File Offset: 0x0002A6E4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique()
				{
					Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageController.StorageDictionary>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr);
					StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9");
					StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9__6_0");
					StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9__6_1");
					StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664306);
					StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__Update_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664307);
					StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__Update_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664308);
				}

				// Token: 0x0600084E RID: 2126 RVA: 0x00002409 File Offset: 0x00000609
				public ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000244 RID: 580
				// (get) Token: 0x0600084F RID: 2127 RVA: 0x0002C588 File Offset: 0x0002A788
				// (set) Token: 0x06000850 RID: 2128 RVA: 0x0002C5B3 File Offset: 0x0002A7B3
				public unsafe static StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000245 RID: 581
				// (get) Token: 0x06000851 RID: 2129 RVA: 0x0002C5C8 File Offset: 0x0002A7C8
				// (set) Token: 0x06000852 RID: 2130 RVA: 0x0002C5F3 File Offset: 0x0002A7F3
				public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000246 RID: 582
				// (get) Token: 0x06000853 RID: 2131 RVA: 0x0002C608 File Offset: 0x0002A808
				// (set) Token: 0x06000854 RID: 2132 RVA: 0x0002C633 File Offset: 0x0002A833
				public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(StorageController.StorageDictionary.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005C4 RID: 1476
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040005C5 RID: 1477
				private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

				// Token: 0x040005C6 RID: 1478
				private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

				// Token: 0x040005C7 RID: 1479
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005C8 RID: 1480
				private static readonly IntPtr NativeMethodInfoPtr__Update_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

				// Token: 0x040005C9 RID: 1481
				private static readonly IntPtr NativeMethodInfoPtr__Update_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
			}
		}

		// Token: 0x020000DF RID: 223
		[ObfuscatedName("Parse.Common.Internal.StorageController/<>c__DisplayClass14_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique : Object
		{
			// Token: 0x06000855 RID: 2133 RVA: 0x0002C648 File Offset: 0x0002A848
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000856 RID: 2134 RVA: 0x0002C694 File Offset: 0x0002A894
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020580, XrefRangeEnd = 1020594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IStorageDictionary<string, Object>> _SaveAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_1_IStorageDictionary_2_String_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IStorageDictionary<string, Object>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000857 RID: 2135 RVA: 0x0002C704 File Offset: 0x0002A904
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020594, XrefRangeEnd = 1020612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IStorageDictionary<string, Object>> _SaveAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_IStorageDictionary_2_String_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IStorageDictionary<string, Object>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000858 RID: 2136 RVA: 0x0002C774 File Offset: 0x0002A974
			[CallerCount(0)]
			public unsafe IStorageDictionary<string, Object> _SaveAsync_b__2(Task __)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(__);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeMethodInfoPtr__SaveAsync_b__2_Internal_IStorageDictionary_2_String_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStorageDictionary<string, Object>>(intPtr3) : null;
				}
			}

			// Token: 0x06000859 RID: 2137 RVA: 0x0002C7E4 File Offset: 0x0002A9E4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique()
			{
				Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageController>.NativeClassPtr, "<>c__DisplayClass14_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr);
				StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr_field_Public_StorageController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr, "<>4__this");
				StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr_contents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr, "contents");
				StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr___9__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr, "<>9__2");
				StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr, "<>9__1");
				StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr, 100664309);
				StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_1_IStorageDictionary_2_String_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr, 100664310);
				StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_IStorageDictionary_2_String_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr, 100664311);
				StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeMethodInfoPtr__SaveAsync_b__2_Internal_IStorageDictionary_2_String_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique>.NativeClassPtr, 100664312);
			}

			// Token: 0x0600085A RID: 2138 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000247 RID: 583
			// (get) Token: 0x0600085B RID: 2139 RVA: 0x0002C8B0 File Offset: 0x0002AAB0
			// (set) Token: 0x0600085C RID: 2140 RVA: 0x0002C8E4 File Offset: 0x0002AAE4
			public unsafe StorageController field_Public_StorageController_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr_field_Public_StorageController_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr_field_Public_StorageController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000248 RID: 584
			// (get) Token: 0x0600085D RID: 2141 RVA: 0x0002C90C File Offset: 0x0002AB0C
			// (set) Token: 0x0600085E RID: 2142 RVA: 0x0002C940 File Offset: 0x0002AB40
			public unsafe IDictionary<string, Object> contents
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr_contents);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr_contents), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000249 RID: 585
			// (get) Token: 0x0600085F RID: 2143 RVA: 0x0002C968 File Offset: 0x0002AB68
			// (set) Token: 0x06000860 RID: 2144 RVA: 0x0002C99C File Offset: 0x0002AB9C
			public unsafe Func<Task, IStorageDictionary<string, Object>> __9__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr___9__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, IStorageDictionary<string, Object>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr___9__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700024A RID: 586
			// (get) Token: 0x06000861 RID: 2145 RVA: 0x0002C9C4 File Offset: 0x0002ABC4
			// (set) Token: 0x06000862 RID: 2146 RVA: 0x0002C9F8 File Offset: 0x0002ABF8
			public unsafe Func<Task, Task<IStorageDictionary<string, Object>>> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Task<IStorageDictionary<string, Object>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageController.ObjectCompilerGeneratedNPrivateSealedStID2ObStcoFuTa2ISUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005CA RID: 1482
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StorageController_0;

			// Token: 0x040005CB RID: 1483
			private static readonly IntPtr NativeFieldInfoPtr_contents;

			// Token: 0x040005CC RID: 1484
			private static readonly IntPtr NativeFieldInfoPtr___9__2;

			// Token: 0x040005CD RID: 1485
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x040005CE RID: 1486
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005CF RID: 1487
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_1_IStorageDictionary_2_String_Object_Task_0;

			// Token: 0x040005D0 RID: 1488
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_IStorageDictionary_2_String_Object_Task_0;

			// Token: 0x040005D1 RID: 1489
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__2_Internal_IStorageDictionary_2_String_Object_Task_0;
		}
	}
}
