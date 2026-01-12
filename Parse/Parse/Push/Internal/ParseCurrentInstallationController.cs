using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;
using Parse.Core.Internal;

namespace Parse.Push.Internal
{
	// Token: 0x020000C9 RID: 201
	public class ParseCurrentInstallationController : Object
	{
		// Token: 0x06000722 RID: 1826 RVA: 0x0002685C File Offset: 0x00024A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019616, XrefRangeEnd = 1019631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCurrentInstallationController(IInstallationIdController installationIdController, IStorageController storageController, IParseInstallationCoder installationCoder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(installationIdController);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(storageController);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(installationCoder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr__ctor_Public_Void_IInstallationIdController_IStorageController_IParseInstallationCoder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x000268F0 File Offset: 0x00024AF0
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00026948 File Offset: 0x00024B48
		public unsafe ParseInstallation CurrentInstallation
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1019635, RefRangeEnd = 1019637, XrefRangeStart = 1019631, XrefRangeEnd = 1019635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr_get_CurrentInstallation_Internal_get_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1019642, RefRangeEnd = 1019645, XrefRangeStart = 1019637, XrefRangeEnd = 1019642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr_set_CurrentInstallation_Internal_set_Void_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x000269A4 File Offset: 0x00024BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019645, XrefRangeEnd = 1019661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task SetAsync(ParseInstallation installation, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(installation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_ParseInstallation_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00026A30 File Offset: 0x00024C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019661, XrefRangeEnd = 1019678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<ParseInstallation> GetAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_ParseInstallation_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseInstallation>>(intPtr3) : null;
			}
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00026AA4 File Offset: 0x00024CA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019678, XrefRangeEnd = 1019679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsCurrent(ParseInstallation installation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(installation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr_IsCurrent_Public_Virtual_Final_New_Boolean_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00026B0C File Offset: 0x00024D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019679, XrefRangeEnd = 1019680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClearFromMemory()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr_ClearFromMemory_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00026B50 File Offset: 0x00024D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019680, XrefRangeEnd = 1019696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseInstallation> _GetAsync_b__12_0(Task toAwait)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr__GetAsync_b__12_0_Private_Task_1_ParseInstallation_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseInstallation>>(intPtr3) : null;
			}
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00026BC0 File Offset: 0x00024DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019696, XrefRangeEnd = 1019709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Task<ParseInstallation>> _GetAsync_b__12_1(Task _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr__GetAsync_b__12_1_Private_Task_1_Task_1_ParseInstallation_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task<ParseInstallation>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00026C30 File Offset: 0x00024E30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019709, XrefRangeEnd = 1019783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseInstallation> _GetAsync_b__12_2(Task<IStorageDictionary<string, Object>> stroage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stroage);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.NativeMethodInfoPtr__GetAsync_b__12_2_Private_Task_1_ParseInstallation_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseInstallation>>(intPtr3) : null;
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00026CA0 File Offset: 0x00024EA0
		// Note: this type is marked as 'beforefieldinit'.
		static ParseCurrentInstallationController()
		{
			Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "ParseCurrentInstallationController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr);
			ParseCurrentInstallationController.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, "mutex");
			ParseCurrentInstallationController.NativeFieldInfoPtr_taskQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, "taskQueue");
			ParseCurrentInstallationController.NativeFieldInfoPtr_installationIdController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, "installationIdController");
			ParseCurrentInstallationController.NativeFieldInfoPtr_storageController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, "storageController");
			ParseCurrentInstallationController.NativeFieldInfoPtr_installationCoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, "installationCoder");
			ParseCurrentInstallationController.NativeFieldInfoPtr_currentInstallation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, "currentInstallation");
			ParseCurrentInstallationController.NativeMethodInfoPtr__ctor_Public_Void_IInstallationIdController_IStorageController_IParseInstallationCoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664171);
			ParseCurrentInstallationController.NativeMethodInfoPtr_get_CurrentInstallation_Internal_get_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664172);
			ParseCurrentInstallationController.NativeMethodInfoPtr_set_CurrentInstallation_Internal_set_Void_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664173);
			ParseCurrentInstallationController.NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_ParseInstallation_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664174);
			ParseCurrentInstallationController.NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_ParseInstallation_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664175);
			ParseCurrentInstallationController.NativeMethodInfoPtr_IsCurrent_Public_Virtual_Final_New_Boolean_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664176);
			ParseCurrentInstallationController.NativeMethodInfoPtr_ClearFromMemory_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664177);
			ParseCurrentInstallationController.NativeMethodInfoPtr__GetAsync_b__12_0_Private_Task_1_ParseInstallation_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664178);
			ParseCurrentInstallationController.NativeMethodInfoPtr__GetAsync_b__12_1_Private_Task_1_Task_1_ParseInstallation_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664179);
			ParseCurrentInstallationController.NativeMethodInfoPtr__GetAsync_b__12_2_Private_Task_1_ParseInstallation_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, 100664180);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00002409 File Offset: 0x00000609
		public ParseCurrentInstallationController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00026E10 File Offset: 0x00025010
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x00026E44 File Offset: 0x00025044
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00026E6C File Offset: 0x0002506C
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x00026EA0 File Offset: 0x000250A0
		public unsafe TaskQueue taskQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_taskQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_taskQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x00026EC8 File Offset: 0x000250C8
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x00026EFC File Offset: 0x000250FC
		public unsafe IInstallationIdController installationIdController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_installationIdController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInstallationIdController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_installationIdController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x00026F24 File Offset: 0x00025124
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x00026F58 File Offset: 0x00025158
		public unsafe IStorageController storageController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_storageController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStorageController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_storageController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x00026F80 File Offset: 0x00025180
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x00026FB4 File Offset: 0x000251B4
		public unsafe IParseInstallationCoder installationCoder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_installationCoder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseInstallationCoder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_installationCoder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00026FDC File Offset: 0x000251DC
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x00027010 File Offset: 0x00025210
		public unsafe ParseInstallation currentInstallation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_currentInstallation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.NativeFieldInfoPtr_currentInstallation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeFieldInfoPtr_taskQueue;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeFieldInfoPtr_installationIdController;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeFieldInfoPtr_storageController;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeFieldInfoPtr_installationCoder;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeFieldInfoPtr_currentInstallation;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IInstallationIdController_IStorageController_IParseInstallationCoder_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentInstallation_Internal_get_ParseInstallation_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentInstallation_Internal_set_Void_ParseInstallation_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_ParseInstallation_CancellationToken_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_ParseInstallation_CancellationToken_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_IsCurrent_Public_Virtual_Final_New_Boolean_ParseInstallation_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_ClearFromMemory_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__12_0_Private_Task_1_ParseInstallation_Task_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__12_1_Private_Task_1_Task_1_ParseInstallation_Task_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__12_2_Private_Task_1_ParseInstallation_Task_1_IStorageDictionary_2_String_Object_0;

		// Token: 0x020000CA RID: 202
		[ObfuscatedName("Parse.Push.Internal.ParseCurrentInstallationController/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique : Object
		{
			// Token: 0x0600073A RID: 1850 RVA: 0x00027038 File Offset: 0x00025238
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x00027084 File Offset: 0x00025284
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019563, XrefRangeEnd = 1019575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeMethodInfoPtr__SetAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600073C RID: 1852 RVA: 0x000270F4 File Offset: 0x000252F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019575, XrefRangeEnd = 1019590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600073D RID: 1853 RVA: 0x00027164 File Offset: 0x00025364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019590, XrefRangeEnd = 1019605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__2(Task<IStorageDictionary<string, Object>> storage)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(storage);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeMethodInfoPtr__SetAsync_b__2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600073E RID: 1854 RVA: 0x000271D4 File Offset: 0x000253D4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique()
			{
				Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr);
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr_field_Public_ParseCurrentInstallationController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr, "<>4__this");
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr_installation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr, "installation");
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr___9__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr, "<>9__2");
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr, "<>9__1");
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr, 100664181);
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeMethodInfoPtr__SetAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr, 100664182);
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr, 100664183);
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeMethodInfoPtr__SetAsync_b__2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique>.NativeClassPtr, 100664184);
			}

			// Token: 0x0600073F RID: 1855 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x06000740 RID: 1856 RVA: 0x000272A0 File Offset: 0x000254A0
			// (set) Token: 0x06000741 RID: 1857 RVA: 0x000272D4 File Offset: 0x000254D4
			public unsafe ParseCurrentInstallationController field_Public_ParseCurrentInstallationController_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr_field_Public_ParseCurrentInstallationController_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCurrentInstallationController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr_field_Public_ParseCurrentInstallationController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E4 RID: 484
			// (get) Token: 0x06000742 RID: 1858 RVA: 0x000272FC File Offset: 0x000254FC
			// (set) Token: 0x06000743 RID: 1859 RVA: 0x00027330 File Offset: 0x00025530
			public unsafe ParseInstallation installation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr_installation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr_installation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x06000744 RID: 1860 RVA: 0x00027358 File Offset: 0x00025558
			// (set) Token: 0x06000745 RID: 1861 RVA: 0x0002738C File Offset: 0x0002558C
			public unsafe Func<Task<IStorageDictionary<string, Object>>, Task> __9__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr___9__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IStorageDictionary<string, Object>>, Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr___9__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E6 RID: 486
			// (get) Token: 0x06000746 RID: 1862 RVA: 0x000273B4 File Offset: 0x000255B4
			// (set) Token: 0x06000747 RID: 1863 RVA: 0x000273E8 File Offset: 0x000255E8
			public unsafe Func<Task, Task> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainPaFu2Ta1ISSt2Unique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000514 RID: 1300
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseCurrentInstallationController_0;

			// Token: 0x04000515 RID: 1301
			private static readonly IntPtr NativeFieldInfoPtr_installation;

			// Token: 0x04000516 RID: 1302
			private static readonly IntPtr NativeFieldInfoPtr___9__2;

			// Token: 0x04000517 RID: 1303
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x04000518 RID: 1304
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000519 RID: 1305
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__0_Internal_Task_Task_0;

			// Token: 0x0400051A RID: 1306
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_0;

			// Token: 0x0400051B RID: 1307
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0;
		}

		// Token: 0x020000CB RID: 203
		[ObfuscatedName("Parse.Push.Internal.ParseCurrentInstallationController/<>c__DisplayClass12_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPainUnique : Object
		{
			// Token: 0x06000748 RID: 1864 RVA: 0x00027410 File Offset: 0x00025610
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPainUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000749 RID: 1865 RVA: 0x0002745C File Offset: 0x0002565C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019605, XrefRangeEnd = 1019616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetAsync_b__3(Task<Nullable<Guid>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeMethodInfoPtr__GetAsync_b__3_Internal_Void_Task_1_Nullable_1_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600074A RID: 1866 RVA: 0x000274B8 File Offset: 0x000256B8
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseInstallation _GetAsync_b__4(Task t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeMethodInfoPtr__GetAsync_b__4_Internal_ParseInstallation_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr3) : null;
				}
			}

			// Token: 0x0600074B RID: 1867 RVA: 0x00027528 File Offset: 0x00025728
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPainUnique()
			{
				Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentInstallationController>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique>.NativeClassPtr);
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeFieldInfoPtr_installation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique>.NativeClassPtr, "installation");
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique>.NativeClassPtr, 100664185);
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeMethodInfoPtr__GetAsync_b__3_Internal_Void_Task_1_Nullable_1_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique>.NativeClassPtr, 100664186);
				ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeMethodInfoPtr__GetAsync_b__4_Internal_ParseInstallation_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique>.NativeClassPtr, 100664187);
			}

			// Token: 0x0600074C RID: 1868 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPainUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E7 RID: 487
			// (get) Token: 0x0600074D RID: 1869 RVA: 0x000275A4 File Offset: 0x000257A4
			// (set) Token: 0x0600074E RID: 1870 RVA: 0x000275D8 File Offset: 0x000257D8
			public unsafe ParseInstallation installation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeFieldInfoPtr_installation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentInstallationController.ObjectCompilerGeneratedNPrivateSealedPainUnique.NativeFieldInfoPtr_installation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400051C RID: 1308
			private static readonly IntPtr NativeFieldInfoPtr_installation;

			// Token: 0x0400051D RID: 1309
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400051E RID: 1310
			private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__3_Internal_Void_Task_1_Nullable_1_Guid_0;

			// Token: 0x0400051F RID: 1311
			private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__4_Internal_ParseInstallation_Task_0;
		}
	}
}
