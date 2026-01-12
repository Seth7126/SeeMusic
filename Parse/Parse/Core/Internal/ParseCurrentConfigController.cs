using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;

namespace Parse.Core.Internal
{
	// Token: 0x02000116 RID: 278
	public class ParseCurrentConfigController : Object
	{
		// Token: 0x06000A27 RID: 2599 RVA: 0x0003573C File Offset: 0x0003393C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024678, XrefRangeEnd = 1024686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCurrentConfigController(IStorageController storageController)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storageController);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x000357A0 File Offset: 0x000339A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024686, XrefRangeEnd = 1024703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<ParseConfig> GetCurrentConfigAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr_GetCurrentConfigAsync_Public_Virtual_Final_New_Task_1_ParseConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseConfig>>(intPtr3) : null;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x000357F8 File Offset: 0x000339F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024703, XrefRangeEnd = 1024723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task SetCurrentConfigAsync(ParseConfig config)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(config);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr_SetCurrentConfigAsync_Public_Virtual_Final_New_Task_ParseConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00035868 File Offset: 0x00033A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024723, XrefRangeEnd = 1024737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task ClearCurrentConfigAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr_ClearCurrentConfigAsync_Public_Virtual_Final_New_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x000358C0 File Offset: 0x00033AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024737, XrefRangeEnd = 1024751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task ClearCurrentConfigInMemoryAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr_ClearCurrentConfigInMemoryAsync_Public_Virtual_Final_New_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00035918 File Offset: 0x00033B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024751, XrefRangeEnd = 1024761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Task<ParseConfig>> _GetCurrentConfigAsync_b__5_0(Task toAwait)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_0_Private_Task_1_Task_1_ParseConfig_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task<ParseConfig>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00035988 File Offset: 0x00033B88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024761, XrefRangeEnd = 1024780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseConfig> _GetCurrentConfigAsync_b__5_1(Task _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_1_Private_Task_1_ParseConfig_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseConfig>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x000359F8 File Offset: 0x00033BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024780, XrefRangeEnd = 1024804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseConfig _GetCurrentConfigAsync_b__5_2(Task<IStorageDictionary<string, Object>> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_2_Private_ParseConfig_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseConfig>(intPtr3) : null;
			}
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00035A68 File Offset: 0x00033C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024804, XrefRangeEnd = 1024818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task _ClearCurrentConfigAsync_b__7_0(Task toAwait)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_0_Private_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00035AD8 File Offset: 0x00033CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024818, XrefRangeEnd = 1024841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Task> _ClearCurrentConfigAsync_b__7_1(Task _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_1_Private_Task_1_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00035B48 File Offset: 0x00033D48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024841, XrefRangeEnd = 1024849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task _ClearCurrentConfigInMemoryAsync_b__8_0(Task toAwait)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr__ClearCurrentConfigInMemoryAsync_b__8_0_Private_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00035BB8 File Offset: 0x00033DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _ClearCurrentConfigInMemoryAsync_b__8_1(Task _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.NativeMethodInfoPtr__ClearCurrentConfigInMemoryAsync_b__8_1_Private_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00035C14 File Offset: 0x00033E14
		// Note: this type is marked as 'beforefieldinit'.
		static ParseCurrentConfigController()
		{
			Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseCurrentConfigController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr);
			ParseCurrentConfigController.NativeFieldInfoPtr_taskQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, "taskQueue");
			ParseCurrentConfigController.NativeFieldInfoPtr_currentConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, "currentConfig");
			ParseCurrentConfigController.NativeFieldInfoPtr_storageController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, "storageController");
			ParseCurrentConfigController.NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664509);
			ParseCurrentConfigController.NativeMethodInfoPtr_GetCurrentConfigAsync_Public_Virtual_Final_New_Task_1_ParseConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664510);
			ParseCurrentConfigController.NativeMethodInfoPtr_SetCurrentConfigAsync_Public_Virtual_Final_New_Task_ParseConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664511);
			ParseCurrentConfigController.NativeMethodInfoPtr_ClearCurrentConfigAsync_Public_Virtual_Final_New_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664512);
			ParseCurrentConfigController.NativeMethodInfoPtr_ClearCurrentConfigInMemoryAsync_Public_Virtual_Final_New_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664513);
			ParseCurrentConfigController.NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_0_Private_Task_1_Task_1_ParseConfig_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664514);
			ParseCurrentConfigController.NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_1_Private_Task_1_ParseConfig_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664515);
			ParseCurrentConfigController.NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_2_Private_ParseConfig_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664516);
			ParseCurrentConfigController.NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_0_Private_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664517);
			ParseCurrentConfigController.NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_1_Private_Task_1_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664518);
			ParseCurrentConfigController.NativeMethodInfoPtr__ClearCurrentConfigInMemoryAsync_b__8_0_Private_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664519);
			ParseCurrentConfigController.NativeMethodInfoPtr__ClearCurrentConfigInMemoryAsync_b__8_1_Private_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, 100664520);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00002409 File Offset: 0x00000609
		public ParseCurrentConfigController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00035D70 File Offset: 0x00033F70
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00035DA4 File Offset: 0x00033FA4
		public unsafe TaskQueue taskQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.NativeFieldInfoPtr_taskQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.NativeFieldInfoPtr_taskQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00035DCC File Offset: 0x00033FCC
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00035E00 File Offset: 0x00034000
		public unsafe ParseConfig currentConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.NativeFieldInfoPtr_currentConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.NativeFieldInfoPtr_currentConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00035E28 File Offset: 0x00034028
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00035E5C File Offset: 0x0003405C
		public unsafe IStorageController storageController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.NativeFieldInfoPtr_storageController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStorageController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.NativeFieldInfoPtr_storageController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeFieldInfoPtr_taskQueue;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeFieldInfoPtr_currentConfig;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeFieldInfoPtr_storageController;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentConfigAsync_Public_Virtual_Final_New_Task_1_ParseConfig_0;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentConfigAsync_Public_Virtual_Final_New_Task_ParseConfig_0;

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeMethodInfoPtr_ClearCurrentConfigAsync_Public_Virtual_Final_New_Task_0;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeMethodInfoPtr_ClearCurrentConfigInMemoryAsync_Public_Virtual_Final_New_Task_0;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_0_Private_Task_1_Task_1_ParseConfig_Task_0;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_1_Private_Task_1_ParseConfig_Task_0;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeMethodInfoPtr__GetCurrentConfigAsync_b__5_2_Private_ParseConfig_Task_1_IStorageDictionary_2_String_Object_0;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_0_Private_Task_Task_0;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_1_Private_Task_1_Task_Task_0;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeMethodInfoPtr__ClearCurrentConfigInMemoryAsync_b__8_0_Private_Task_Task_0;

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeMethodInfoPtr__ClearCurrentConfigInMemoryAsync_b__8_1_Private_Void_Task_0;

		// Token: 0x02000117 RID: 279
		[ObfuscatedName("Parse.Core.Internal.ParseCurrentConfigController/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique : Object
		{
			// Token: 0x06000A3B RID: 2619 RVA: 0x00035E84 File Offset: 0x00034084
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A3C RID: 2620 RVA: 0x00035ED0 File Offset: 0x000340D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024620, XrefRangeEnd = 1024635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetCurrentConfigAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeMethodInfoPtr__SetCurrentConfigAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000A3D RID: 2621 RVA: 0x00035F40 File Offset: 0x00034140
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024635, XrefRangeEnd = 1024661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Task> _SetCurrentConfigAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeMethodInfoPtr__SetCurrentConfigAsync_b__1_Internal_Task_1_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task>>(intPtr3) : null;
				}
			}

			// Token: 0x06000A3E RID: 2622 RVA: 0x00035FB0 File Offset: 0x000341B0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique()
			{
				Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr);
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentConfigController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr, "<>4__this");
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr_config = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr, "config");
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr, "<>9__1");
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr, 100664521);
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeMethodInfoPtr__SetCurrentConfigAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr, 100664522);
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeMethodInfoPtr__SetCurrentConfigAsync_b__1_Internal_Task_1_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique>.NativeClassPtr, 100664523);
			}

			// Token: 0x06000A3F RID: 2623 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002B6 RID: 694
			// (get) Token: 0x06000A40 RID: 2624 RVA: 0x00036054 File Offset: 0x00034254
			// (set) Token: 0x06000A41 RID: 2625 RVA: 0x00036088 File Offset: 0x00034288
			public unsafe ParseCurrentConfigController field_Public_ParseCurrentConfigController_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentConfigController_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCurrentConfigController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr_field_Public_ParseCurrentConfigController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002B7 RID: 695
			// (get) Token: 0x06000A42 RID: 2626 RVA: 0x000360B0 File Offset: 0x000342B0
			// (set) Token: 0x06000A43 RID: 2627 RVA: 0x000360E4 File Offset: 0x000342E4
			public unsafe ParseConfig config
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr_config);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseConfig>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr_config), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002B8 RID: 696
			// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0003610C File Offset: 0x0003430C
			// (set) Token: 0x06000A45 RID: 2629 RVA: 0x00036140 File Offset: 0x00034340
			public unsafe Func<Task, Task<Task>> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Task<Task>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedPacoPaFu2Ta1TaTaUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006F9 RID: 1785
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseCurrentConfigController_0;

			// Token: 0x040006FA RID: 1786
			private static readonly IntPtr NativeFieldInfoPtr_config;

			// Token: 0x040006FB RID: 1787
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x040006FC RID: 1788
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006FD RID: 1789
			private static readonly IntPtr NativeMethodInfoPtr__SetCurrentConfigAsync_b__0_Internal_Task_Task_0;

			// Token: 0x040006FE RID: 1790
			private static readonly IntPtr NativeMethodInfoPtr__SetCurrentConfigAsync_b__1_Internal_Task_1_Task_Task_0;
		}

		// Token: 0x02000118 RID: 280
		[ObfuscatedName("Parse.Core.Internal.ParseCurrentConfigController/<>c__DisplayClass6_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStjsUnique : Object
		{
			// Token: 0x06000A46 RID: 2630 RVA: 0x00036168 File Offset: 0x00034368
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStjsUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A47 RID: 2631 RVA: 0x000361B4 File Offset: 0x000343B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024661, XrefRangeEnd = 1024669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetCurrentConfigAsync_b__2(Task<IStorageDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique.NativeMethodInfoPtr__SetCurrentConfigAsync_b__2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000A48 RID: 2632 RVA: 0x00036224 File Offset: 0x00034424
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStjsUnique()
			{
				Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, "<>c__DisplayClass6_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique>.NativeClassPtr);
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique.NativeFieldInfoPtr_jsonString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique>.NativeClassPtr, "jsonString");
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique>.NativeClassPtr, 100664524);
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique.NativeMethodInfoPtr__SetCurrentConfigAsync_b__2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique>.NativeClassPtr, 100664525);
			}

			// Token: 0x06000A49 RID: 2633 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStjsUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002B9 RID: 697
			// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0003628C File Offset: 0x0003448C
			// (set) Token: 0x06000A4B RID: 2635 RVA: 0x000362B5 File Offset: 0x000344B5
			public unsafe string jsonString
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique.NativeFieldInfoPtr_jsonString);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedStjsUnique.NativeFieldInfoPtr_jsonString), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040006FF RID: 1791
			private static readonly IntPtr NativeFieldInfoPtr_jsonString;

			// Token: 0x04000700 RID: 1792
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000701 RID: 1793
			private static readonly IntPtr NativeMethodInfoPtr__SetCurrentConfigAsync_b__2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0;
		}

		// Token: 0x02000119 RID: 281
		[ObfuscatedName("Parse.Core.Internal.ParseCurrentConfigController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique : Object
		{
			// Token: 0x06000A4C RID: 2636 RVA: 0x000362DC File Offset: 0x000344DC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A4D RID: 2637 RVA: 0x00036328 File Offset: 0x00034528
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024669, XrefRangeEnd = 1024678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _ClearCurrentConfigAsync_b__7_2(Task<IStorageDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000A4E RID: 2638 RVA: 0x00036398 File Offset: 0x00034598
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique()
			{
				Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCurrentConfigController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr);
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr, "<>9");
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9__7_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr, "<>9__7_2");
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr, 100664527);
				ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr, 100664528);
			}

			// Token: 0x06000A4F RID: 2639 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002BA RID: 698
			// (get) Token: 0x06000A50 RID: 2640 RVA: 0x00036414 File Offset: 0x00034614
			// (set) Token: 0x06000A51 RID: 2641 RVA: 0x0003643F File Offset: 0x0003463F
			public unsafe static ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002BB RID: 699
			// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00036454 File Offset: 0x00034654
			// (set) Token: 0x06000A53 RID: 2643 RVA: 0x0003647F File Offset: 0x0003467F
			public unsafe static Func<Task<IStorageDictionary<string, Object>>, Task> __9__7_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9__7_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IStorageDictionary<string, Object>>, Task>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseCurrentConfigController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9__7_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000702 RID: 1794
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000703 RID: 1795
			private static readonly IntPtr NativeFieldInfoPtr___9__7_2;

			// Token: 0x04000704 RID: 1796
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000705 RID: 1797
			private static readonly IntPtr NativeMethodInfoPtr__ClearCurrentConfigAsync_b__7_2_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0;
		}
	}
}
