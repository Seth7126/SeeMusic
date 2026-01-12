using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;

namespace Parse.Core.Internal
{
	// Token: 0x02000159 RID: 345
	public class ParseCurrentUserController : Object
	{
		// Token: 0x06000CF1 RID: 3313 RVA: 0x000447A0 File Offset: 0x000429A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028778, XrefRangeEnd = 1028791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCurrentUserController(IStorageController storageController)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storageController);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x00044804 File Offset: 0x00042A04
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0004485C File Offset: 0x00042A5C
		public unsafe ParseUser CurrentUser
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1028795, RefRangeEnd = 1028797, XrefRangeStart = 1028791, XrefRangeEnd = 1028795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_get_CurrentUser_Public_get_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr3) : null;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1028802, RefRangeEnd = 1028806, XrefRangeStart = 1028797, XrefRangeEnd = 1028802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_set_CurrentUser_Public_set_Void_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x000448B8 File Offset: 0x00042AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028806, XrefRangeEnd = 1028822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task SetAsync(ParseUser user, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(user);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_ParseUser_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00044944 File Offset: 0x00042B44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1028838, RefRangeEnd = 1028840, XrefRangeStart = 1028822, XrefRangeEnd = 1028838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<ParseUser> GetAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_ParseUser_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x000449B8 File Offset: 0x00042BB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028840, XrefRangeEnd = 1028845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsCurrent(ParseUser user)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(user);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_IsCurrent_Public_Virtual_Final_New_Boolean_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00044A20 File Offset: 0x00042C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028845, XrefRangeEnd = 1028846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClearFromMemory()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_ClearFromMemory_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00044A64 File Offset: 0x00042C64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1028864, RefRangeEnd = 1028865, XrefRangeStart = 1028846, XrefRangeEnd = 1028864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClearFromDisk()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_ClearFromDisk_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00044AA8 File Offset: 0x00042CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028865, XrefRangeEnd = 1028885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<string> GetCurrentSessionTokenAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Public_Virtual_Final_New_Task_1_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00044B1C File Offset: 0x00042D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028885, XrefRangeEnd = 1028901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task LogOutAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr_LogOutAsync_Public_Virtual_Final_New_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00044B90 File Offset: 0x00042D90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028901, XrefRangeEnd = 1028914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseUser> _GetAsync_b__9_0(Task toAwait)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr__GetAsync_b__9_0_Private_Task_1_ParseUser_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00044C00 File Offset: 0x00042E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028914, XrefRangeEnd = 1028927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseUser> _GetAsync_b__9_1(Task _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr__GetAsync_b__9_1_Private_Task_1_ParseUser_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00044C70 File Offset: 0x00042E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028927, XrefRangeEnd = 1028968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseUser _GetAsync_b__9_2(Task<IStorageDictionary<string, Object>> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr__GetAsync_b__9_2_Private_ParseUser_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr3) : null;
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00044CE0 File Offset: 0x00042EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028968, XrefRangeEnd = 1028982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task _ClearFromDisk_b__13_0(Task toAwait)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr__ClearFromDisk_b__13_0_Private_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00044D50 File Offset: 0x00042F50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028982, XrefRangeEnd = 1029004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Task> _ClearFromDisk_b__13_1(Task _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.NativeMethodInfoPtr__ClearFromDisk_b__13_1_Private_Task_1_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task>>(intPtr3) : null;
			}
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00044DC0 File Offset: 0x00042FC0
		// Note: this type is marked as 'beforefieldinit'.
		static ParseCurrentUserController()
		{
			Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseCurrentUserController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr);
			ParseCurrentUserController.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, "mutex");
			ParseCurrentUserController.NativeFieldInfoPtr_taskQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, "taskQueue");
			ParseCurrentUserController.NativeFieldInfoPtr_storageController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, "storageController");
			ParseCurrentUserController.NativeFieldInfoPtr_currentUser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, "currentUser");
			ParseCurrentUserController.NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664879);
			ParseCurrentUserController.NativeMethodInfoPtr_get_CurrentUser_Public_get_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664880);
			ParseCurrentUserController.NativeMethodInfoPtr_set_CurrentUser_Public_set_Void_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664881);
			ParseCurrentUserController.NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664882);
			ParseCurrentUserController.NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664883);
			ParseCurrentUserController.NativeMethodInfoPtr_IsCurrent_Public_Virtual_Final_New_Boolean_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664884);
			ParseCurrentUserController.NativeMethodInfoPtr_ClearFromMemory_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664885);
			ParseCurrentUserController.NativeMethodInfoPtr_ClearFromDisk_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664886);
			ParseCurrentUserController.NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Public_Virtual_Final_New_Task_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664887);
			ParseCurrentUserController.NativeMethodInfoPtr_LogOutAsync_Public_Virtual_Final_New_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664888);
			ParseCurrentUserController.NativeMethodInfoPtr__GetAsync_b__9_0_Private_Task_1_ParseUser_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664889);
			ParseCurrentUserController.NativeMethodInfoPtr__GetAsync_b__9_1_Private_Task_1_ParseUser_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664890);
			ParseCurrentUserController.NativeMethodInfoPtr__GetAsync_b__9_2_Private_ParseUser_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664891);
			ParseCurrentUserController.NativeMethodInfoPtr__ClearFromDisk_b__13_0_Private_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664892);
			ParseCurrentUserController.NativeMethodInfoPtr__ClearFromDisk_b__13_1_Private_Task_1_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, 100664893);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00002409 File Offset: 0x00000609
		public ParseCurrentUserController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x00044F6C File Offset: 0x0004316C
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x00044FA0 File Offset: 0x000431A0
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00044FC8 File Offset: 0x000431C8
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x00044FFC File Offset: 0x000431FC
		public unsafe TaskQueue taskQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.NativeFieldInfoPtr_taskQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.NativeFieldInfoPtr_taskQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00045024 File Offset: 0x00043224
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x00045058 File Offset: 0x00043258
		public unsafe IStorageController storageController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.NativeFieldInfoPtr_storageController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStorageController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.NativeFieldInfoPtr_storageController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00045080 File Offset: 0x00043280
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x000450B4 File Offset: 0x000432B4
		public unsafe ParseUser currentUser
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.NativeFieldInfoPtr_currentUser);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.NativeFieldInfoPtr_currentUser), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeFieldInfoPtr_taskQueue;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeFieldInfoPtr_storageController;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeFieldInfoPtr_currentUser;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUser_Public_get_ParseUser_0;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentUser_Public_set_Void_ParseUser_0;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_ParseUser_CancellationToken_0;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_ParseUser_CancellationToken_0;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeMethodInfoPtr_IsCurrent_Public_Virtual_Final_New_Boolean_ParseUser_0;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeMethodInfoPtr_ClearFromMemory_Public_Virtual_Final_New_Void_0;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeMethodInfoPtr_ClearFromDisk_Public_Virtual_Final_New_Void_0;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Public_Virtual_Final_New_Task_1_String_CancellationToken_0;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeMethodInfoPtr_LogOutAsync_Public_Virtual_Final_New_Task_CancellationToken_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__9_0_Private_Task_1_ParseUser_Task_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__9_1_Private_Task_1_ParseUser_Task_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__9_2_Private_ParseUser_Task_1_IStorageDictionary_2_String_Object_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr__ClearFromDisk_b__13_0_Private_Task_Task_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr__ClearFromDisk_b__13_1_Private_Task_1_Task_Task_0;

		// Token: 0x0200015A RID: 346
		[ObfuscatedName("Parse.Core.Internal.ParseCurrentUserController/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique : Object
		{
			// Token: 0x06000D0A RID: 3338 RVA: 0x000450DC File Offset: 0x000432DC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D0B RID: 3339 RVA: 0x00045128 File Offset: 0x00043328
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028568, XrefRangeEnd = 1028580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeMethodInfoPtr__SetAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000D0C RID: 3340 RVA: 0x00045198 File Offset: 0x00043398
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028580, XrefRangeEnd = 1028667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000D0D RID: 3341 RVA: 0x00045208 File Offset: 0x00043408
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique()
			{
				Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr_user = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr, "user");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentUserController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr, "<>4__this");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr, "<>9__1");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr, 100664894);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeMethodInfoPtr__SetAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr, 100664895);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique>.NativeClassPtr, 100664896);
			}

			// Token: 0x06000D0E RID: 3342 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700036A RID: 874
			// (get) Token: 0x06000D0F RID: 3343 RVA: 0x000452AC File Offset: 0x000434AC
			// (set) Token: 0x06000D10 RID: 3344 RVA: 0x000452E0 File Offset: 0x000434E0
			public unsafe ParseUser user
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr_user);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr_user), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700036B RID: 875
			// (get) Token: 0x06000D11 RID: 3345 RVA: 0x00045308 File Offset: 0x00043508
			// (set) Token: 0x06000D12 RID: 3346 RVA: 0x0004533C File Offset: 0x0004353C
			public unsafe ParseCurrentUserController field_Public_ParseCurrentUserController_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentUserController_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCurrentUserController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentUserController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700036C RID: 876
			// (get) Token: 0x06000D13 RID: 3347 RVA: 0x00045364 File Offset: 0x00043564
			// (set) Token: 0x06000D14 RID: 3348 RVA: 0x00045398 File Offset: 0x00043598
			public unsafe Func<Task, Task> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPausFuPa2TaTaUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008D8 RID: 2264
			private static readonly IntPtr NativeFieldInfoPtr_user;

			// Token: 0x040008D9 RID: 2265
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseCurrentUserController_0;

			// Token: 0x040008DA RID: 2266
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x040008DB RID: 2267
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008DC RID: 2268
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__0_Internal_Task_Task_0;

			// Token: 0x040008DD RID: 2269
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_0;
		}

		// Token: 0x0200015B RID: 347
		[ObfuscatedName("Parse.Core.Internal.ParseCurrentUserController/<>c__DisplayClass8_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique : Object
		{
			// Token: 0x06000D15 RID: 3349 RVA: 0x000453C0 File Offset: 0x000435C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D16 RID: 3350 RVA: 0x0004540C File Offset: 0x0004360C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028667, XrefRangeEnd = 1028729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__3(Task<IStorageDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique.NativeMethodInfoPtr__SetAsync_b__3_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000D17 RID: 3351 RVA: 0x0004547C File Offset: 0x0004367C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique()
			{
				Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, "<>c__DisplayClass8_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique>.NativeClassPtr);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique>.NativeClassPtr, "data");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique>.NativeClassPtr, 100664897);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique.NativeMethodInfoPtr__SetAsync_b__3_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique>.NativeClassPtr, 100664898);
			}

			// Token: 0x06000D18 RID: 3352 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700036D RID: 877
			// (get) Token: 0x06000D19 RID: 3353 RVA: 0x000454E4 File Offset: 0x000436E4
			// (set) Token: 0x06000D1A RID: 3354 RVA: 0x00045518 File Offset: 0x00043718
			public unsafe IDictionary<string, Object> data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique.NativeFieldInfoPtr_data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedID2StObdaUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008DE RID: 2270
			private static readonly IntPtr NativeFieldInfoPtr_data;

			// Token: 0x040008DF RID: 2271
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008E0 RID: 2272
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__3_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0;
		}

		// Token: 0x0200015C RID: 348
		[ObfuscatedName("Parse.Core.Internal.ParseCurrentUserController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique : Object
		{
			// Token: 0x06000D1B RID: 3355 RVA: 0x00045540 File Offset: 0x00043740
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D1C RID: 3356 RVA: 0x0004558C File Offset: 0x0004378C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028729, XrefRangeEnd = 1028738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__8_2(Task<IStorageDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeMethodInfoPtr__SetAsync_b__8_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000D1D RID: 3357 RVA: 0x000455FC File Offset: 0x000437FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028738, XrefRangeEnd = 1028747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _ClearFromDisk_b__13_2(Task<IStorageDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeMethodInfoPtr__ClearFromDisk_b__13_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000D1E RID: 3358 RVA: 0x0004566C File Offset: 0x0004386C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028747, XrefRangeEnd = 1028750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetCurrentSessionTokenAsync_b__14_0(Task<ParseUser> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeMethodInfoPtr__GetCurrentSessionTokenAsync_b__14_0_Internal_String_Task_1_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000D1F RID: 3359 RVA: 0x000456D0 File Offset: 0x000438D0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique()
			{
				Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr, "<>9");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__8_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr, "<>9__8_2");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__13_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr, "<>9__13_2");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr, "<>9__14_0");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr, 100664900);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeMethodInfoPtr__SetAsync_b__8_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr, 100664901);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeMethodInfoPtr__ClearFromDisk_b__13_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr, 100664902);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeMethodInfoPtr__GetCurrentSessionTokenAsync_b__14_0_Internal_String_Task_1_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>.NativeClassPtr, 100664903);
			}

			// Token: 0x06000D20 RID: 3360 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700036E RID: 878
			// (get) Token: 0x06000D21 RID: 3361 RVA: 0x0004579C File Offset: 0x0004399C
			// (set) Token: 0x06000D22 RID: 3362 RVA: 0x000457C7 File Offset: 0x000439C7
			public unsafe static ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700036F RID: 879
			// (get) Token: 0x06000D23 RID: 3363 RVA: 0x000457DC File Offset: 0x000439DC
			// (set) Token: 0x06000D24 RID: 3364 RVA: 0x00045807 File Offset: 0x00043A07
			public unsafe static Func<Task<IStorageDictionary<string, Object>>, Task> __9__8_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__8_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IStorageDictionary<string, Object>>, Task>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__8_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000370 RID: 880
			// (get) Token: 0x06000D25 RID: 3365 RVA: 0x0004581C File Offset: 0x00043A1C
			// (set) Token: 0x06000D26 RID: 3366 RVA: 0x00045847 File Offset: 0x00043A47
			public unsafe static Func<Task<IStorageDictionary<string, Object>>, Task> __9__13_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__13_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IStorageDictionary<string, Object>>, Task>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__13_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000371 RID: 881
			// (get) Token: 0x06000D27 RID: 3367 RVA: 0x0004585C File Offset: 0x00043A5C
			// (set) Token: 0x06000D28 RID: 3368 RVA: 0x00045887 File Offset: 0x00043A87
			public unsafe static Func<Task<ParseUser>, string> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<ParseUser>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2PaObUnique.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008E1 RID: 2273
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008E2 RID: 2274
			private static readonly IntPtr NativeFieldInfoPtr___9__8_2;

			// Token: 0x040008E3 RID: 2275
			private static readonly IntPtr NativeFieldInfoPtr___9__13_2;

			// Token: 0x040008E4 RID: 2276
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x040008E5 RID: 2277
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008E6 RID: 2278
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__8_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0;

			// Token: 0x040008E7 RID: 2279
			private static readonly IntPtr NativeMethodInfoPtr__ClearFromDisk_b__13_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0;

			// Token: 0x040008E8 RID: 2280
			private static readonly IntPtr NativeMethodInfoPtr__GetCurrentSessionTokenAsync_b__14_0_Internal_String_Task_1_ParseUser_0;
		}

		// Token: 0x0200015D RID: 349
		[ObfuscatedName("Parse.Core.Internal.ParseCurrentUserController/<>c__DisplayClass15_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique : Object
		{
			// Token: 0x06000D29 RID: 3369 RVA: 0x0004589C File Offset: 0x00043A9C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D2A RID: 3370 RVA: 0x000458E8 File Offset: 0x00043AE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028750, XrefRangeEnd = 1028774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _LogOutAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeMethodInfoPtr__LogOutAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000D2B RID: 3371 RVA: 0x00045958 File Offset: 0x00043B58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028774, XrefRangeEnd = 1028776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<ParseUser> _LogOutAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeMethodInfoPtr__LogOutAsync_b__1_Internal_Task_1_ParseUser_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
				}
			}

			// Token: 0x06000D2C RID: 3372 RVA: 0x000459C8 File Offset: 0x00043BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028776, XrefRangeEnd = 1028778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LogOutAsync_b__2(Task<ParseUser> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeMethodInfoPtr__LogOutAsync_b__2_Internal_Void_Task_1_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D2D RID: 3373 RVA: 0x00045A24 File Offset: 0x00043C24
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique()
			{
				Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentUserController>.NativeClassPtr, "<>c__DisplayClass15_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentUserController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr, "<>4__this");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr, "cancellationToken");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr, "<>9__1");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr___9__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr, "<>9__2");
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr, 100664904);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeMethodInfoPtr__LogOutAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr, 100664905);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeMethodInfoPtr__LogOutAsync_b__1_Internal_Task_1_ParseUser_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr, 100664906);
				ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeMethodInfoPtr__LogOutAsync_b__2_Internal_Void_Task_1_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique>.NativeClassPtr, 100664907);
			}

			// Token: 0x06000D2E RID: 3374 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000372 RID: 882
			// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00045AF0 File Offset: 0x00043CF0
			// (set) Token: 0x06000D30 RID: 3376 RVA: 0x00045B24 File Offset: 0x00043D24
			public unsafe ParseCurrentUserController field_Public_ParseCurrentUserController_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentUserController_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCurrentUserController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentUserController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000373 RID: 883
			// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00045B4C File Offset: 0x00043D4C
			// (set) Token: 0x06000D32 RID: 3378 RVA: 0x00045B7E File Offset: 0x00043D7E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000374 RID: 884
			// (get) Token: 0x06000D33 RID: 3379 RVA: 0x00045BB4 File Offset: 0x00043DB4
			// (set) Token: 0x06000D34 RID: 3380 RVA: 0x00045BE8 File Offset: 0x00043DE8
			public unsafe Func<Task, Task<ParseUser>> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Task<ParseUser>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000375 RID: 885
			// (get) Token: 0x06000D35 RID: 3381 RVA: 0x00045C10 File Offset: 0x00043E10
			// (set) Token: 0x06000D36 RID: 3382 RVA: 0x00045C44 File Offset: 0x00043E44
			public unsafe Action<Task<ParseUser>> __9__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr___9__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Task<ParseUser>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentUserController.ObjectCompilerGeneratedNPrivateSealedPaCacaFu2Ta1TaAcPaUnique.NativeFieldInfoPtr___9__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008E9 RID: 2281
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseCurrentUserController_0;

			// Token: 0x040008EA RID: 2282
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040008EB RID: 2283
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x040008EC RID: 2284
			private static readonly IntPtr NativeFieldInfoPtr___9__2;

			// Token: 0x040008ED RID: 2285
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008EE RID: 2286
			private static readonly IntPtr NativeMethodInfoPtr__LogOutAsync_b__0_Internal_Task_Task_0;

			// Token: 0x040008EF RID: 2287
			private static readonly IntPtr NativeMethodInfoPtr__LogOutAsync_b__1_Internal_Task_1_ParseUser_Task_0;

			// Token: 0x040008F0 RID: 2288
			private static readonly IntPtr NativeMethodInfoPtr__LogOutAsync_b__2_Internal_Void_Task_1_ParseUser_0;
		}
	}
}
