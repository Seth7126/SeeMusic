using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000049 RID: 73
	public class UnityServicesInternal : Object
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00008FB4 File Offset: 0x000071B4
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00009004 File Offset: 0x00007204
		public unsafe virtual ServicesInitializationState State
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_ServicesInitializationState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_set_State_Private_set_Void_ServicesInitializationState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00009058 File Offset: 0x00007258
		// (set) Token: 0x0600018E RID: 398 RVA: 0x000090B0 File Offset: 0x000072B0
		public unsafe virtual InitializationOptions Options
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_get_Options_Public_Virtual_Final_New_get_InitializationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InitializationOptions>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_set_Options_Internal_set_Void_InitializationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000910C File Offset: 0x0000730C
		public unsafe CoreRegistry Registry
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_get_Registry_Private_get_CoreRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CoreRegistry>(intPtr3) : null;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00009164 File Offset: 0x00007364
		public unsafe CoreMetrics Metrics
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_get_Metrics_Private_get_CoreMetrics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CoreMetrics>(intPtr3) : null;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000191 RID: 401 RVA: 0x000091BC File Offset: 0x000073BC
		public unsafe CoreDiagnostics Diagnostics
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_get_Diagnostics_Private_get_CoreDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CoreDiagnostics>(intPtr3) : null;
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00009214 File Offset: 0x00007414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161056, XrefRangeEnd = 1161060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityServicesInternal(CoreRegistry registry, CoreMetrics metrics, CoreDiagnostics diagnostics)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(metrics);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(diagnostics);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr__ctor_Public_Void_CoreRegistry_CoreMetrics_CoreDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000092A8 File Offset: 0x000074A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161060, XrefRangeEnd = 1161071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task InitializeAsync(InitializationOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_InitializeAsync_Public_Virtual_Final_New_Task_InitializationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00009318 File Offset: 0x00007518
		[CallerCount(0)]
		public unsafe bool HasRequestedInitialization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_HasRequestedInitialization_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00009368 File Offset: 0x00007568
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161081, RefRangeEnd = 1161083, XrefRangeStart = 1161071, XrefRangeEnd = 1161081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task InitializeServicesAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_InitializeServicesAsync_Private_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000093C0 File Offset: 0x000075C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161106, RefRangeEnd = 1161107, XrefRangeStart = 1161083, XrefRangeEnd = 1161106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendInitializationMetrics(List<PackageInitializationInfo> packageInitInfos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(packageInitInfos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_SendInitializationMetrics_Internal_Void_List_1_PackageInitializationInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000941C File Offset: 0x0000761C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161107, XrefRangeEnd = 1161117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task EnableInitializationAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr_EnableInitializationAsync_Internal_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00009474 File Offset: 0x00007674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161117, XrefRangeEnd = 1161119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _InitializeAsync_g__HasInitializationFailed_20_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.NativeMethodInfoPtr__InitializeAsync_g__HasInitializationFailed_20_0_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000094C4 File Offset: 0x000076C4
		// Note: this type is marked as 'beforefieldinit'.
		static UnityServicesInternal()
		{
			Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "UnityServicesInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr);
			UnityServicesInternal.NativeFieldInfoPtr_field_Private_ServicesInitializationState_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<State>k__BackingField");
			UnityServicesInternal.NativeFieldInfoPtr_field_Private_InitializationOptions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<Options>k__BackingField");
			UnityServicesInternal.NativeFieldInfoPtr_CanInitialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "CanInitialize");
			UnityServicesInternal.NativeFieldInfoPtr_m_Initialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "m_Initialization");
			UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreRegistry_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<Registry>k__BackingField");
			UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreMetrics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<Metrics>k__BackingField");
			UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreDiagnostics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<Diagnostics>k__BackingField");
			UnityServicesInternal.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_ServicesInitializationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663446);
			UnityServicesInternal.NativeMethodInfoPtr_set_State_Private_set_Void_ServicesInitializationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663447);
			UnityServicesInternal.NativeMethodInfoPtr_get_Options_Public_Virtual_Final_New_get_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663448);
			UnityServicesInternal.NativeMethodInfoPtr_set_Options_Internal_set_Void_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663449);
			UnityServicesInternal.NativeMethodInfoPtr_get_Registry_Private_get_CoreRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663450);
			UnityServicesInternal.NativeMethodInfoPtr_get_Metrics_Private_get_CoreMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663451);
			UnityServicesInternal.NativeMethodInfoPtr_get_Diagnostics_Private_get_CoreDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663452);
			UnityServicesInternal.NativeMethodInfoPtr__ctor_Public_Void_CoreRegistry_CoreMetrics_CoreDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663453);
			UnityServicesInternal.NativeMethodInfoPtr_InitializeAsync_Public_Virtual_Final_New_Task_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663454);
			UnityServicesInternal.NativeMethodInfoPtr_HasRequestedInitialization_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663455);
			UnityServicesInternal.NativeMethodInfoPtr_InitializeServicesAsync_Private_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663456);
			UnityServicesInternal.NativeMethodInfoPtr_SendInitializationMetrics_Internal_Void_List_1_PackageInitializationInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663457);
			UnityServicesInternal.NativeMethodInfoPtr_EnableInitializationAsync_Internal_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663458);
			UnityServicesInternal.NativeMethodInfoPtr__InitializeAsync_g__HasInitializationFailed_20_0_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, 100663459);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002E68 File Offset: 0x00001068
		public UnityServicesInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00009698 File Offset: 0x00007898
		// (set) Token: 0x0600019C RID: 412 RVA: 0x000096C0 File Offset: 0x000078C0
		public unsafe ServicesInitializationState field_Private_ServicesInitializationState_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_ServicesInitializationState_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_ServicesInitializationState_0)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000096E4 File Offset: 0x000078E4
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00009718 File Offset: 0x00007918
		public unsafe InitializationOptions field_Private_InitializationOptions_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_InitializationOptions_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InitializationOptions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_InitializationOptions_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00009740 File Offset: 0x00007940
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00009768 File Offset: 0x00007968
		public unsafe bool CanInitialize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_CanInitialize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_CanInitialize)) = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000978C File Offset: 0x0000798C
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x000097C0 File Offset: 0x000079C0
		public unsafe TaskCompletionSource<Object> m_Initialization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_m_Initialization);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_m_Initialization), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x000097E8 File Offset: 0x000079E8
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000981C File Offset: 0x00007A1C
		public unsafe CoreRegistry field_Private_CoreRegistry_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreRegistry_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreRegistry_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00009844 File Offset: 0x00007A44
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00009878 File Offset: 0x00007A78
		public unsafe CoreMetrics field_Private_CoreMetrics_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreMetrics_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreMetrics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreMetrics_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x000098A0 File Offset: 0x00007AA0
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x000098D4 File Offset: 0x00007AD4
		public unsafe CoreDiagnostics field_Private_CoreDiagnostics_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreDiagnostics_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.NativeFieldInfoPtr_field_Private_CoreDiagnostics_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ServicesInitializationState_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_InitializationOptions_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeFieldInfoPtr_CanInitialize;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeFieldInfoPtr_m_Initialization;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CoreRegistry_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CoreMetrics_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CoreDiagnostics_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_ServicesInitializationState_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_set_State_Private_set_Void_ServicesInitializationState_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_get_Options_Public_Virtual_Final_New_get_InitializationOptions_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_set_Options_Internal_set_Void_InitializationOptions_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_get_Registry_Private_get_CoreRegistry_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_get_Metrics_Private_get_CoreMetrics_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_get_Diagnostics_Private_get_CoreDiagnostics_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CoreRegistry_CoreMetrics_CoreDiagnostics_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAsync_Public_Virtual_Final_New_Task_InitializationOptions_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_HasRequestedInitialization_Private_Boolean_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_InitializeServicesAsync_Private_Task_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_SendInitializationMetrics_Internal_Void_List_1_PackageInitializationInfo_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_EnableInitializationAsync_Internal_Task_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr__InitializeAsync_g__HasInitializationFailed_20_0_Private_Boolean_0;

		// Token: 0x0200004A RID: 74
		[ObfuscatedName("Unity.Services.Core.Internal.UnityServicesInternal/<InitializeAsync>d__20")]
		public sealed class _InitializeAsync_d__20 : ValueType
		{
			// Token: 0x060001A9 RID: 425 RVA: 0x000098FC File Offset: 0x00007AFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160807, XrefRangeEnd = 1160847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal._InitializeAsync_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AA RID: 426 RVA: 0x00009944 File Offset: 0x00007B44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160847, XrefRangeEnd = 1160851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal._InitializeAsync_d__20.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001AB RID: 427 RVA: 0x000099A4 File Offset: 0x00007BA4
			// Note: this type is marked as 'beforefieldinit'.
			static _InitializeAsync_d__20()
			{
				Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<InitializeAsync>d__20");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr);
				UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr, "<>1__state");
				UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr, "<>t__builder");
				UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr, "<>4__this");
				UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr, "options");
				UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr, "<>u__1");
				UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr, "<>u__2");
				UnityServicesInternal._InitializeAsync_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr, 100663460);
				UnityServicesInternal._InitializeAsync_d__20.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr, 100663461);
			}

			// Token: 0x060001AC RID: 428 RVA: 0x00003B54 File Offset: 0x00001D54
			public _InitializeAsync_d__20(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001AD RID: 429 RVA: 0x00009A6F File Offset: 0x00007C6F
			public _InitializeAsync_d__20()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServicesInternal._InitializeAsync_d__20>.NativeClassPtr))
			{
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060001AE RID: 430 RVA: 0x00009A84 File Offset: 0x00007C84
			// (set) Token: 0x060001AF RID: 431 RVA: 0x00009AAC File Offset: 0x00007CAC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x060001B0 RID: 432 RVA: 0x00009AD0 File Offset: 0x00007CD0
			// (set) Token: 0x060001B1 RID: 433 RVA: 0x00009B02 File Offset: 0x00007D02
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x060001B2 RID: 434 RVA: 0x00009B38 File Offset: 0x00007D38
			// (set) Token: 0x060001B3 RID: 435 RVA: 0x00009B6C File Offset: 0x00007D6C
			public unsafe UnityServicesInternal field_Public_UnityServicesInternal_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityServicesInternal>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x060001B4 RID: 436 RVA: 0x00009B94 File Offset: 0x00007D94
			// (set) Token: 0x060001B5 RID: 437 RVA: 0x00009BC8 File Offset: 0x00007DC8
			public unsafe InitializationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InitializationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x060001B6 RID: 438 RVA: 0x00009BF0 File Offset: 0x00007DF0
			// (set) Token: 0x060001B7 RID: 439 RVA: 0x00009C24 File Offset: 0x00007E24
			public unsafe TaskAwaiter<Object> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x060001B8 RID: 440 RVA: 0x00009C4C File Offset: 0x00007E4C
			// (set) Token: 0x060001B9 RID: 441 RVA: 0x00009C7E File Offset: 0x00007E7E
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeAsync_d__20.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000104 RID: 260
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000105 RID: 261
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000106 RID: 262
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UnityServicesInternal_0;

			// Token: 0x04000107 RID: 263
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04000108 RID: 264
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000109 RID: 265
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400010A RID: 266
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400010B RID: 267
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200004B RID: 75
		[ObfuscatedName("Unity.Services.Core.Internal.UnityServicesInternal/<>c__DisplayClass22_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique : Object
		{
			// Token: 0x060001BA RID: 442 RVA: 0x00009CB4 File Offset: 0x00007EB4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001BB RID: 443 RVA: 0x00009D00 File Offset: 0x00007F00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160894, XrefRangeEnd = 1160898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _InitializeServicesAsync_g__SortPackages_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__InitializeServicesAsync_g__SortPackages_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001BC RID: 444 RVA: 0x00009D44 File Offset: 0x00007F44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160898, XrefRangeEnd = 1160912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<List<PackageInitializationInfo>> _InitializeServicesAsync_g__InitializePackagesAsync_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__InitializeServicesAsync_g__InitializePackagesAsync_1_Internal_Task_1_List_1_PackageInitializationInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<List<PackageInitializationInfo>>>(intPtr3) : null;
			}

			// Token: 0x060001BD RID: 445 RVA: 0x00009D9C File Offset: 0x00007F9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160912, XrefRangeEnd = 1160934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _InitializeServicesAsync_g__FailServicesInitialization_2(Exception reason)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(reason);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__InitializeServicesAsync_g__FailServicesInitialization_2_Internal_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001BE RID: 446 RVA: 0x00009DF8 File Offset: 0x00007FF8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1160962, RefRangeEnd = 1160963, XrefRangeStart = 1160934, XrefRangeEnd = 1160962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _InitializeServicesAsync_g__SucceedServicesInitialization_3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__InitializeServicesAsync_g__SucceedServicesInitialization_3_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001BF RID: 447 RVA: 0x00009E3C File Offset: 0x0000803C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique()
			{
				Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<>c__DisplayClass22_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr);
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_dependencyTree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, "dependencyTree");
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_sortedPackageTypeHashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, "sortedPackageTypeHashes");
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, "<>4__this");
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_initStopwatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, "initStopwatch");
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, 100663462);
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__InitializeServicesAsync_g__SortPackages_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, 100663463);
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__InitializeServicesAsync_g__InitializePackagesAsync_1_Internal_Task_1_List_1_PackageInitializationInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, 100663464);
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__InitializeServicesAsync_g__FailServicesInitialization_2_Internal_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, 100663465);
				UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeMethodInfoPtr__InitializeServicesAsync_g__SucceedServicesInitialization_3_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, 100663466);
			}

			// Token: 0x060001C0 RID: 448 RVA: 0x00002E68 File Offset: 0x00001068
			public ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x060001C1 RID: 449 RVA: 0x00009F1C File Offset: 0x0000811C
			// (set) Token: 0x060001C2 RID: 450 RVA: 0x00009F50 File Offset: 0x00008150
			public unsafe DependencyTree dependencyTree
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_dependencyTree);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DependencyTree>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_dependencyTree), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x00009F78 File Offset: 0x00008178
			// (set) Token: 0x060001C4 RID: 452 RVA: 0x00009FAC File Offset: 0x000081AC
			public unsafe List<int> sortedPackageTypeHashes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_sortedPackageTypeHashes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_sortedPackageTypeHashes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x00009FD4 File Offset: 0x000081D4
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000A008 File Offset: 0x00008208
			public unsafe UnityServicesInternal field_Public_UnityServicesInternal_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityServicesInternal>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000A030 File Offset: 0x00008230
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000A064 File Offset: 0x00008264
			public unsafe Stopwatch initStopwatch
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_initStopwatch);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.NativeFieldInfoPtr_initStopwatch), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400010C RID: 268
			private static readonly IntPtr NativeFieldInfoPtr_dependencyTree;

			// Token: 0x0400010D RID: 269
			private static readonly IntPtr NativeFieldInfoPtr_sortedPackageTypeHashes;

			// Token: 0x0400010E RID: 270
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UnityServicesInternal_0;

			// Token: 0x0400010F RID: 271
			private static readonly IntPtr NativeFieldInfoPtr_initStopwatch;

			// Token: 0x04000110 RID: 272
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000111 RID: 273
			private static readonly IntPtr NativeMethodInfoPtr__InitializeServicesAsync_g__SortPackages_0_Internal_Void_0;

			// Token: 0x04000112 RID: 274
			private static readonly IntPtr NativeMethodInfoPtr__InitializeServicesAsync_g__InitializePackagesAsync_1_Internal_Task_1_List_1_PackageInitializationInfo_0;

			// Token: 0x04000113 RID: 275
			private static readonly IntPtr NativeMethodInfoPtr__InitializeServicesAsync_g__FailServicesInitialization_2_Internal_Void_Exception_0;

			// Token: 0x04000114 RID: 276
			private static readonly IntPtr NativeMethodInfoPtr__InitializeServicesAsync_g__SucceedServicesInitialization_3_Internal_Void_0;

			// Token: 0x0200004C RID: 76
			[ObfuscatedName("Unity.Services.Core.Internal.UnityServicesInternal/<>c__DisplayClass22_0/<<InitializeServicesAsync>g__InitializePackagesAsync|1>d")]
			public sealed class __InitializeServicesAsync_g__InitializePackagesAsync_1_d : ValueType
			{
				// Token: 0x060001C9 RID: 457 RVA: 0x0000A08C File Offset: 0x0000828C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160851, XrefRangeEnd = 1160888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060001CA RID: 458 RVA: 0x0000A0D4 File Offset: 0x000082D4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160888, XrefRangeEnd = 1160894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060001CB RID: 459 RVA: 0x0000A134 File Offset: 0x00008334
				// Note: this type is marked as 'beforefieldinit'.
				static __InitializeServicesAsync_g__InitializePackagesAsync_1_d()
				{
					Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>.NativeClassPtr, "<<InitializeServicesAsync>g__InitializePackagesAsync|1>d");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr);
					UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr, "<>1__state");
					UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr, "<>t__builder");
					UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr, "<>4__this");
					UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr, "<>u__1");
					UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr, 100663467);
					UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr, 100663468);
				}

				// Token: 0x060001CC RID: 460 RVA: 0x00003B54 File Offset: 0x00001D54
				public __InitializeServicesAsync_g__InitializePackagesAsync_1_d(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x060001CD RID: 461 RVA: 0x0000A1D7 File Offset: 0x000083D7
				public __InitializeServicesAsync_g__InitializePackagesAsync_1_d()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d>.NativeClassPtr))
				{
				}

				// Token: 0x1700006A RID: 106
				// (get) Token: 0x060001CE RID: 462 RVA: 0x0000A1EC File Offset: 0x000083EC
				// (set) Token: 0x060001CF RID: 463 RVA: 0x0000A214 File Offset: 0x00008414
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x1700006B RID: 107
				// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000A238 File Offset: 0x00008438
				// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000A26C File Offset: 0x0000846C
				public unsafe AsyncTaskMethodBuilder<List<PackageInitializationInfo>> __t__builder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr___t__builder);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<List<PackageInitializationInfo>>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700006C RID: 108
				// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000A294 File Offset: 0x00008494
				// (set) Token: 0x060001D3 RID: 467 RVA: 0x0000A2C8 File Offset: 0x000084C8
				public unsafe UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique field_Public_ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700006D RID: 109
				// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000A2F0 File Offset: 0x000084F0
				// (set) Token: 0x060001D5 RID: 469 RVA: 0x0000A324 File Offset: 0x00008524
				public unsafe TaskAwaiter<List<PackageInitializationInfo>> __u__1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr___u__1);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<List<PackageInitializationInfo>>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique.__InitializeServicesAsync_g__InitializePackagesAsync_1_d.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000115 RID: 277
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x04000116 RID: 278
				private static readonly IntPtr NativeFieldInfoPtr___t__builder;

				// Token: 0x04000117 RID: 279
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique_0;

				// Token: 0x04000118 RID: 280
				private static readonly IntPtr NativeFieldInfoPtr___u__1;

				// Token: 0x04000119 RID: 281
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

				// Token: 0x0400011A RID: 282
				private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
			}
		}

		// Token: 0x0200004D RID: 77
		[ObfuscatedName("Unity.Services.Core.Internal.UnityServicesInternal/<InitializeServicesAsync>d__22")]
		public sealed class _InitializeServicesAsync_d__22 : ValueType
		{
			// Token: 0x060001D6 RID: 470 RVA: 0x0000A34C File Offset: 0x0000854C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160963, XrefRangeEnd = 1161025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal._InitializeServicesAsync_d__22.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D7 RID: 471 RVA: 0x0000A394 File Offset: 0x00008594
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161025, XrefRangeEnd = 1161029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal._InitializeServicesAsync_d__22.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001D8 RID: 472 RVA: 0x0000A3F4 File Offset: 0x000085F4
			// Note: this type is marked as 'beforefieldinit'.
			static _InitializeServicesAsync_d__22()
			{
				Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<InitializeServicesAsync>d__22");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr);
				UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr, "<>1__state");
				UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr, "<>t__builder");
				UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr, "<>4__this");
				UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr, "<>8__1");
				UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr, "<>u__1");
				UnityServicesInternal._InitializeServicesAsync_d__22.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr, 100663469);
				UnityServicesInternal._InitializeServicesAsync_d__22.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr, 100663470);
			}

			// Token: 0x060001D9 RID: 473 RVA: 0x00003B54 File Offset: 0x00001D54
			public _InitializeServicesAsync_d__22(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001DA RID: 474 RVA: 0x0000A4AB File Offset: 0x000086AB
			public _InitializeServicesAsync_d__22()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServicesInternal._InitializeServicesAsync_d__22>.NativeClassPtr))
			{
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x060001DB RID: 475 RVA: 0x0000A4C0 File Offset: 0x000086C0
			// (set) Token: 0x060001DC RID: 476 RVA: 0x0000A4E8 File Offset: 0x000086E8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x060001DD RID: 477 RVA: 0x0000A50C File Offset: 0x0000870C
			// (set) Token: 0x060001DE RID: 478 RVA: 0x0000A53E File Offset: 0x0000873E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x060001DF RID: 479 RVA: 0x0000A574 File Offset: 0x00008774
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000A5A8 File Offset: 0x000087A8
			public unsafe UnityServicesInternal field_Public_UnityServicesInternal_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityServicesInternal>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000A5D0 File Offset: 0x000087D0
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000A604 File Offset: 0x00008804
			public unsafe UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique __8__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___8__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityServicesInternal.ObjectCompilerGeneratedNPrivateSealedDedeLi1InsoUnStinUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000A62C File Offset: 0x0000882C
			// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000A660 File Offset: 0x00008860
			public unsafe TaskAwaiter<List<PackageInitializationInfo>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<List<PackageInitializationInfo>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._InitializeServicesAsync_d__22.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400011B RID: 283
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400011C RID: 284
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400011D RID: 285
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UnityServicesInternal_0;

			// Token: 0x0400011E RID: 286
			private static readonly IntPtr NativeFieldInfoPtr___8__1;

			// Token: 0x0400011F RID: 287
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200004E RID: 78
		[ObfuscatedName("Unity.Services.Core.Internal.UnityServicesInternal/<EnableInitializationAsync>d__24")]
		public sealed class _EnableInitializationAsync_d__24 : ValueType
		{
			// Token: 0x060001E5 RID: 485 RVA: 0x0000A688 File Offset: 0x00008888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161029, XrefRangeEnd = 1161052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal._EnableInitializationAsync_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x0000A6D0 File Offset: 0x000088D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161052, XrefRangeEnd = 1161056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInternal._EnableInitializationAsync_d__24.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E7 RID: 487 RVA: 0x0000A730 File Offset: 0x00008930
			// Note: this type is marked as 'beforefieldinit'.
			static _EnableInitializationAsync_d__24()
			{
				Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityServicesInternal>.NativeClassPtr, "<EnableInitializationAsync>d__24");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr);
				UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr, "<>1__state");
				UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr, "<>t__builder");
				UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr, "<>4__this");
				UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr, "<>u__1");
				UnityServicesInternal._EnableInitializationAsync_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr, 100663471);
				UnityServicesInternal._EnableInitializationAsync_d__24.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr, 100663472);
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x00003B54 File Offset: 0x00001D54
			public _EnableInitializationAsync_d__24(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x0000A7D3 File Offset: 0x000089D3
			public _EnableInitializationAsync_d__24()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServicesInternal._EnableInitializationAsync_d__24>.NativeClassPtr))
			{
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x060001EA RID: 490 RVA: 0x0000A7E8 File Offset: 0x000089E8
			// (set) Token: 0x060001EB RID: 491 RVA: 0x0000A810 File Offset: 0x00008A10
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x060001EC RID: 492 RVA: 0x0000A834 File Offset: 0x00008A34
			// (set) Token: 0x060001ED RID: 493 RVA: 0x0000A866 File Offset: 0x00008A66
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x060001EE RID: 494 RVA: 0x0000A89C File Offset: 0x00008A9C
			// (set) Token: 0x060001EF RID: 495 RVA: 0x0000A8D0 File Offset: 0x00008AD0
			public unsafe UnityServicesInternal field_Public_UnityServicesInternal_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityServicesInternal>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr_field_Public_UnityServicesInternal_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000A8F8 File Offset: 0x00008AF8
			// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000A92A File Offset: 0x00008B2A
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInternal._EnableInitializationAsync_d__24.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UnityServicesInternal_0;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
