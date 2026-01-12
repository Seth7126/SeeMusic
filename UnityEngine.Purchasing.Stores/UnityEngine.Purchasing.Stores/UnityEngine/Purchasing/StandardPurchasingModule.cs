using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000A8 RID: 168
	public class StandardPurchasingModule : AbstractPurchasingModule
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0001E4FC File Offset: 0x0001C6FC
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0001E554 File Offset: 0x0001C754
		public unsafe IUtil util
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_get_util_Internal_get_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_set_util_Private_set_Void_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0001E5B0 File Offset: 0x0001C7B0
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0001E608 File Offset: 0x0001C808
		public unsafe ILogger logger
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_get_logger_Internal_get_ILogger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_set_logger_Private_set_Void_ILogger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0001E664 File Offset: 0x0001C864
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0001E6BC File Offset: 0x0001C8BC
		public unsafe StandardPurchasingModule.StoreInstance storeInstance
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_get_storeInstance_Internal_get_StoreInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StandardPurchasingModule.StoreInstance>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_set_storeInstance_Private_set_Void_StoreInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0001E718 File Offset: 0x0001C918
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0001E770 File Offset: 0x0001C970
		public unsafe ITelemetryMetricsInstanceWrapper telemetryMetricsInstanceWrapper
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_get_telemetryMetricsInstanceWrapper_Internal_get_ITelemetryMetricsInstanceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsInstanceWrapper>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_set_telemetryMetricsInstanceWrapper_Internal_set_Void_ITelemetryMetricsInstanceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0001E7CC File Offset: 0x0001C9CC
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0001E824 File Offset: 0x0001CA24
		public unsafe ITelemetryDiagnosticsInstanceWrapper telemetryDiagnosticsInstanceWrapper
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_get_telemetryDiagnosticsInstanceWrapper_Internal_get_ITelemetryDiagnosticsInstanceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnosticsInstanceWrapper>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_set_telemetryDiagnosticsInstanceWrapper_Internal_set_Void_ITelemetryDiagnosticsInstanceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001E880 File Offset: 0x0001CA80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067814, XrefRangeEnd = 1067824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StandardPurchasingModule(IUtil util, ILogger logger, INativeStoreProvider nativeStoreProvider, RuntimePlatform platform, AppStore android, ITelemetryDiagnosticsInstanceWrapper telemetryDiagnosticsInstanceWrapper, ITelemetryMetricsInstanceWrapper telemetryMetricsInstanceWrapper)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(util);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nativeStoreProvider);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref platform;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref android;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnosticsInstanceWrapper);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryMetricsInstanceWrapper);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr__ctor_Internal_Void_IUtil_ILogger_INativeStoreProvider_RuntimePlatform_AppStore_ITelemetryDiagnosticsInstanceWrapper_ITelemetryMetricsInstanceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0001E968 File Offset: 0x0001CB68
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0001E9B8 File Offset: 0x0001CBB8
		public unsafe virtual AppStore appStore
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_get_appStore_Public_Virtual_Final_New_get_AppStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 167219, RefRangeEnd = 167223, XrefRangeStart = 167219, XrefRangeEnd = 167223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_set_appStore_Private_set_Void_AppStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0001EA0C File Offset: 0x0001CC0C
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0001EA5C File Offset: 0x0001CC5C
		public unsafe FakeStoreUIMode useFakeStoreUIMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_get_useFakeStoreUIMode_Public_get_FakeStoreUIMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 536480, RefRangeEnd = 536489, XrefRangeStart = 536480, XrefRangeEnd = 536489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_set_useFakeStoreUIMode_Public_set_Void_FakeStoreUIMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0001EAB0 File Offset: 0x0001CCB0
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x0001EB00 File Offset: 0x0001CD00
		public unsafe bool useFakeStoreAlways
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_get_useFakeStoreAlways_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_set_useFakeStoreAlways_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0001EB54 File Offset: 0x0001CD54
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1067828, RefRangeEnd = 1067832, XrefRangeStart = 1067824, XrefRangeEnd = 1067828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StandardPurchasingModule Instance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_Instance_Public_Static_StandardPurchasingModule_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StandardPurchasingModule>(intPtr3) : null;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0001EB9C File Offset: 0x0001CD9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067900, RefRangeEnd = 1067901, XrefRangeStart = 1067832, XrefRangeEnd = 1067900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StandardPurchasingModule Instance(AppStore androidStore)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref androidStore;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_Instance_Public_Static_StandardPurchasingModule_AppStore_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StandardPurchasingModule>(intPtr3) : null;
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0001EBF8 File Offset: 0x0001CDF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067901, XrefRangeEnd = 1067996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Configure()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StandardPurchasingModule.NativeMethodInfoPtr_Configure_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0001EC48 File Offset: 0x0001CE48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1068040, RefRangeEnd = 1068041, XrefRangeStart = 1067996, XrefRangeEnd = 1068040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StandardPurchasingModule.StoreInstance InstantiateStore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_InstantiateStore_Private_StoreInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StandardPurchasingModule.StoreInstance>(intPtr3) : null;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001ECA0 File Offset: 0x0001CEA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068041, XrefRangeEnd = 1068052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IStore InstantiateAndroid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_InstantiateAndroid_Private_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0001ECF8 File Offset: 0x0001CEF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1068151, RefRangeEnd = 1068152, XrefRangeStart = 1068052, XrefRangeEnd = 1068151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IStore InstantiateGoogleStore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_InstantiateGoogleStore_Private_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001ED50 File Offset: 0x0001CF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068152, XrefRangeEnd = 1068155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindGoogleExtension(GooglePlayStoreExtensions googlePlayStoreExtensions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreExtensions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_BindGoogleExtension_Private_Void_GooglePlayStoreExtensions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001EDAC File Offset: 0x0001CFAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068155, XrefRangeEnd = 1068166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GooglePlayConfiguration BuildGooglePlayStoreConfiguration(IGooglePlayStoreService googlePlayStoreService, IGooglePurchaseCallback googlePurchaseCallback, IGoogleProductCallback googleProductCallback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreService);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePurchaseCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googleProductCallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_BuildGooglePlayStoreConfiguration_Private_Static_GooglePlayConfiguration_IGooglePlayStoreService_IGooglePurchaseCallback_IGoogleProductCallback_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GooglePlayConfiguration>(intPtr3) : null;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0001EE3C File Offset: 0x0001D03C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068166, XrefRangeEnd = 1068169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindGoogleConfiguration(GooglePlayConfiguration googlePlayConfiguration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayConfiguration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_BindGoogleConfiguration_Private_Void_GooglePlayConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0001EE98 File Offset: 0x0001D098
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1068281, RefRangeEnd = 1068282, XrefRangeStart = 1068169, XrefRangeEnd = 1068281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IGooglePlayStoreService BuildAndInitGooglePlayStoreServiceAar(IGooglePurchaseCallback googlePurchaseCallback, IGoogleProductCallback googleProductCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchaseCallback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googleProductCallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_BuildAndInitGooglePlayStoreServiceAar_Private_IGooglePlayStoreService_IGooglePurchaseCallback_IGoogleProductCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IGooglePlayStoreService>(intPtr3) : null;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001EF20 File Offset: 0x0001D120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068282, XrefRangeEnd = 1068294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IStore InstantiateUDP()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_InstantiateUDP_Private_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001EF78 File Offset: 0x0001D178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068294, XrefRangeEnd = 1068296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IStore InstantiateAndroidHelper(JSONStore store)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_InstantiateAndroidHelper_Private_IStore_JSONStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001EFE8 File Offset: 0x0001D1E8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1068299, RefRangeEnd = 1068304, XrefRangeStart = 1068296, XrefRangeEnd = 1068299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe INativeStore GetAndroidNativeStore(JSONStore store)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_GetAndroidNativeStore_Private_INativeStore_JSONStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<INativeStore>(intPtr3) : null;
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001F058 File Offset: 0x0001D258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068304, XrefRangeEnd = 1068347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IStore InstantiateApple()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_InstantiateApple_Private_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001F0B0 File Offset: 0x0001D2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068347, XrefRangeEnd = 1068362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IStore instantiateWindowsStore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_instantiateWindowsStore_Private_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001F108 File Offset: 0x0001D308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068362, XrefRangeEnd = 1068367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IStore InstantiateFakeStore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.NativeMethodInfoPtr_InstantiateFakeStore_Private_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001F160 File Offset: 0x0001D360
		// Note: this type is marked as 'beforefieldinit'.
		static StandardPurchasingModule()
		{
			Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "StandardPurchasingModule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr);
			StandardPurchasingModule.NativeFieldInfoPtr_k_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "k_Version");
			StandardPurchasingModule.NativeFieldInfoPtr_m_NativeStoreProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "m_NativeStoreProvider");
			StandardPurchasingModule.NativeFieldInfoPtr_m_RuntimePlatform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "m_RuntimePlatform");
			StandardPurchasingModule.NativeFieldInfoPtr_ModuleInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "ModuleInstance");
			StandardPurchasingModule.NativeFieldInfoPtr_field_Private_IUtil_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "<util>k__BackingField");
			StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ILogger_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "<logger>k__BackingField");
			StandardPurchasingModule.NativeFieldInfoPtr_field_Private_StoreInstance_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "<storeInstance>k__BackingField");
			StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ITelemetryMetricsInstanceWrapper_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "<telemetryMetricsInstanceWrapper>k__BackingField");
			StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ITelemetryDiagnosticsInstanceWrapper_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "<telemetryDiagnosticsInstanceWrapper>k__BackingField");
			StandardPurchasingModule.NativeFieldInfoPtr_AndroidStoreNameMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "AndroidStoreNameMap");
			StandardPurchasingModule.NativeFieldInfoPtr_field_Private_AppStore_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "<appStore>k__BackingField");
			StandardPurchasingModule.NativeFieldInfoPtr_field_Private_FakeStoreUIMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "<useFakeStoreUIMode>k__BackingField");
			StandardPurchasingModule.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "<useFakeStoreAlways>k__BackingField");
			StandardPurchasingModule.NativeFieldInfoPtr_windowsStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "windowsStore");
			StandardPurchasingModule.NativeMethodInfoPtr_get_util_Internal_get_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663893);
			StandardPurchasingModule.NativeMethodInfoPtr_set_util_Private_set_Void_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663894);
			StandardPurchasingModule.NativeMethodInfoPtr_get_logger_Internal_get_ILogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663895);
			StandardPurchasingModule.NativeMethodInfoPtr_set_logger_Private_set_Void_ILogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663896);
			StandardPurchasingModule.NativeMethodInfoPtr_get_storeInstance_Internal_get_StoreInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663897);
			StandardPurchasingModule.NativeMethodInfoPtr_set_storeInstance_Private_set_Void_StoreInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663898);
			StandardPurchasingModule.NativeMethodInfoPtr_get_telemetryMetricsInstanceWrapper_Internal_get_ITelemetryMetricsInstanceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663899);
			StandardPurchasingModule.NativeMethodInfoPtr_set_telemetryMetricsInstanceWrapper_Internal_set_Void_ITelemetryMetricsInstanceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663900);
			StandardPurchasingModule.NativeMethodInfoPtr_get_telemetryDiagnosticsInstanceWrapper_Internal_get_ITelemetryDiagnosticsInstanceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663901);
			StandardPurchasingModule.NativeMethodInfoPtr_set_telemetryDiagnosticsInstanceWrapper_Internal_set_Void_ITelemetryDiagnosticsInstanceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663902);
			StandardPurchasingModule.NativeMethodInfoPtr__ctor_Internal_Void_IUtil_ILogger_INativeStoreProvider_RuntimePlatform_AppStore_ITelemetryDiagnosticsInstanceWrapper_ITelemetryMetricsInstanceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663903);
			StandardPurchasingModule.NativeMethodInfoPtr_get_appStore_Public_Virtual_Final_New_get_AppStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663904);
			StandardPurchasingModule.NativeMethodInfoPtr_set_appStore_Private_set_Void_AppStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663905);
			StandardPurchasingModule.NativeMethodInfoPtr_get_useFakeStoreUIMode_Public_get_FakeStoreUIMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663906);
			StandardPurchasingModule.NativeMethodInfoPtr_set_useFakeStoreUIMode_Public_set_Void_FakeStoreUIMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663907);
			StandardPurchasingModule.NativeMethodInfoPtr_get_useFakeStoreAlways_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663908);
			StandardPurchasingModule.NativeMethodInfoPtr_set_useFakeStoreAlways_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663909);
			StandardPurchasingModule.NativeMethodInfoPtr_Instance_Public_Static_StandardPurchasingModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663910);
			StandardPurchasingModule.NativeMethodInfoPtr_Instance_Public_Static_StandardPurchasingModule_AppStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663911);
			StandardPurchasingModule.NativeMethodInfoPtr_Configure_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663912);
			StandardPurchasingModule.NativeMethodInfoPtr_InstantiateStore_Private_StoreInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663913);
			StandardPurchasingModule.NativeMethodInfoPtr_InstantiateAndroid_Private_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663914);
			StandardPurchasingModule.NativeMethodInfoPtr_InstantiateGoogleStore_Private_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663915);
			StandardPurchasingModule.NativeMethodInfoPtr_BindGoogleExtension_Private_Void_GooglePlayStoreExtensions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663916);
			StandardPurchasingModule.NativeMethodInfoPtr_BuildGooglePlayStoreConfiguration_Private_Static_GooglePlayConfiguration_IGooglePlayStoreService_IGooglePurchaseCallback_IGoogleProductCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663917);
			StandardPurchasingModule.NativeMethodInfoPtr_BindGoogleConfiguration_Private_Void_GooglePlayConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663918);
			StandardPurchasingModule.NativeMethodInfoPtr_BuildAndInitGooglePlayStoreServiceAar_Private_IGooglePlayStoreService_IGooglePurchaseCallback_IGoogleProductCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663919);
			StandardPurchasingModule.NativeMethodInfoPtr_InstantiateUDP_Private_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663920);
			StandardPurchasingModule.NativeMethodInfoPtr_InstantiateAndroidHelper_Private_IStore_JSONStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663921);
			StandardPurchasingModule.NativeMethodInfoPtr_GetAndroidNativeStore_Private_INativeStore_JSONStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663922);
			StandardPurchasingModule.NativeMethodInfoPtr_InstantiateApple_Private_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663923);
			StandardPurchasingModule.NativeMethodInfoPtr_instantiateWindowsStore_Private_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663924);
			StandardPurchasingModule.NativeMethodInfoPtr_InstantiateFakeStore_Private_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, 100663925);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0001F53C File Offset: 0x0001D73C
		public StandardPurchasingModule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0001F548 File Offset: 0x0001D748
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0001F571 File Offset: 0x0001D771
		public unsafe string k_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_k_Version);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_k_Version), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0001F598 File Offset: 0x0001D798
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x0001F5CC File Offset: 0x0001D7CC
		public unsafe INativeStoreProvider m_NativeStoreProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_m_NativeStoreProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<INativeStoreProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_m_NativeStoreProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0001F5F4 File Offset: 0x0001D7F4
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x0001F61C File Offset: 0x0001D81C
		public unsafe RuntimePlatform m_RuntimePlatform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_m_RuntimePlatform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_m_RuntimePlatform)) = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0001F640 File Offset: 0x0001D840
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x0001F66B File Offset: 0x0001D86B
		public unsafe static StandardPurchasingModule ModuleInstance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StandardPurchasingModule.NativeFieldInfoPtr_ModuleInstance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StandardPurchasingModule>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StandardPurchasingModule.NativeFieldInfoPtr_ModuleInstance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x0001F680 File Offset: 0x0001D880
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x0001F6B4 File Offset: 0x0001D8B4
		public unsafe IUtil field_Private_IUtil_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_IUtil_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_IUtil_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0001F6DC File Offset: 0x0001D8DC
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0001F710 File Offset: 0x0001D910
		public unsafe ILogger field_Private_ILogger_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ILogger_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ILogger_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0001F738 File Offset: 0x0001D938
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0001F76C File Offset: 0x0001D96C
		public unsafe StandardPurchasingModule.StoreInstance field_Private_StoreInstance_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_StoreInstance_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StandardPurchasingModule.StoreInstance>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_StoreInstance_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0001F794 File Offset: 0x0001D994
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x0001F7C8 File Offset: 0x0001D9C8
		public unsafe ITelemetryMetricsInstanceWrapper field_Private_ITelemetryMetricsInstanceWrapper_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ITelemetryMetricsInstanceWrapper_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsInstanceWrapper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ITelemetryMetricsInstanceWrapper_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0001F7F0 File Offset: 0x0001D9F0
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x0001F824 File Offset: 0x0001DA24
		public unsafe ITelemetryDiagnosticsInstanceWrapper field_Private_ITelemetryDiagnosticsInstanceWrapper_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ITelemetryDiagnosticsInstanceWrapper_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnosticsInstanceWrapper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_ITelemetryDiagnosticsInstanceWrapper_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0001F84C File Offset: 0x0001DA4C
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x0001F877 File Offset: 0x0001DA77
		public unsafe static Dictionary<AppStore, string> AndroidStoreNameMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StandardPurchasingModule.NativeFieldInfoPtr_AndroidStoreNameMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<AppStore, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StandardPurchasingModule.NativeFieldInfoPtr_AndroidStoreNameMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0001F88C File Offset: 0x0001DA8C
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x0001F8B4 File Offset: 0x0001DAB4
		public unsafe AppStore field_Private_AppStore_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_AppStore_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_AppStore_0)) = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0001F8D8 File Offset: 0x0001DAD8
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0001F900 File Offset: 0x0001DB00
		public unsafe FakeStoreUIMode field_Private_FakeStoreUIMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_FakeStoreUIMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_FakeStoreUIMode_0)) = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0001F924 File Offset: 0x0001DB24
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x0001F94C File Offset: 0x0001DB4C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0001F970 File Offset: 0x0001DB70
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x0001F9A4 File Offset: 0x0001DBA4
		public unsafe WinRTStore windowsStore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_windowsStore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WinRTStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.NativeFieldInfoPtr_windowsStore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeFieldInfoPtr_k_Version;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeFieldInfoPtr_m_NativeStoreProvider;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeFieldInfoPtr_m_RuntimePlatform;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeFieldInfoPtr_ModuleInstance;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IUtil_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ILogger_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StoreInstance_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ITelemetryMetricsInstanceWrapper_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ITelemetryDiagnosticsInstanceWrapper_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeFieldInfoPtr_AndroidStoreNameMap;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AppStore_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FakeStoreUIMode_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeFieldInfoPtr_windowsStore;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_get_util_Internal_get_IUtil_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_set_util_Private_set_Void_IUtil_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_get_logger_Internal_get_ILogger_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_set_logger_Private_set_Void_ILogger_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_get_storeInstance_Internal_get_StoreInstance_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_set_storeInstance_Private_set_Void_StoreInstance_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_get_telemetryMetricsInstanceWrapper_Internal_get_ITelemetryMetricsInstanceWrapper_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_set_telemetryMetricsInstanceWrapper_Internal_set_Void_ITelemetryMetricsInstanceWrapper_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_get_telemetryDiagnosticsInstanceWrapper_Internal_get_ITelemetryDiagnosticsInstanceWrapper_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_set_telemetryDiagnosticsInstanceWrapper_Internal_set_Void_ITelemetryDiagnosticsInstanceWrapper_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IUtil_ILogger_INativeStoreProvider_RuntimePlatform_AppStore_ITelemetryDiagnosticsInstanceWrapper_ITelemetryMetricsInstanceWrapper_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_get_appStore_Public_Virtual_Final_New_get_AppStore_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_set_appStore_Private_set_Void_AppStore_0;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr_get_useFakeStoreUIMode_Public_get_FakeStoreUIMode_0;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr_set_useFakeStoreUIMode_Public_set_Void_FakeStoreUIMode_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_get_useFakeStoreAlways_Public_get_Boolean_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_set_useFakeStoreAlways_Public_set_Void_Boolean_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_Instance_Public_Static_StandardPurchasingModule_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_Instance_Public_Static_StandardPurchasingModule_AppStore_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_Void_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateStore_Private_StoreInstance_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateAndroid_Private_IStore_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateGoogleStore_Private_IStore_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_BindGoogleExtension_Private_Void_GooglePlayStoreExtensions_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_BuildGooglePlayStoreConfiguration_Private_Static_GooglePlayConfiguration_IGooglePlayStoreService_IGooglePurchaseCallback_IGoogleProductCallback_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_BindGoogleConfiguration_Private_Void_GooglePlayConfiguration_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_BuildAndInitGooglePlayStoreServiceAar_Private_IGooglePlayStoreService_IGooglePurchaseCallback_IGoogleProductCallback_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateUDP_Private_IStore_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateAndroidHelper_Private_IStore_JSONStore_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_GetAndroidNativeStore_Private_INativeStore_JSONStore_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateApple_Private_IStore_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_instantiateWindowsStore_Private_IStore_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateFakeStore_Private_IStore_0;

		// Token: 0x020000A9 RID: 169
		public class StoreInstance : Object
		{
			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0001F9CC File Offset: 0x0001DBCC
			public unsafe string storeName
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.StoreInstance.NativeMethodInfoPtr_get_storeName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0001FA18 File Offset: 0x0001DC18
			public unsafe IStore instance
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.StoreInstance.NativeMethodInfoPtr_get_instance_Internal_get_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
				}
			}

			// Token: 0x060006AA RID: 1706 RVA: 0x0001FA70 File Offset: 0x0001DC70
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StoreInstance(string name, IStore instance)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StandardPurchasingModule.StoreInstance>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.StoreInstance.NativeMethodInfoPtr__ctor_Internal_Void_String_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006AB RID: 1707 RVA: 0x0001FAEC File Offset: 0x0001DCEC
			// Note: this type is marked as 'beforefieldinit'.
			static StoreInstance()
			{
				Il2CppClassPointerStore<StandardPurchasingModule.StoreInstance>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "StoreInstance");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StandardPurchasingModule.StoreInstance>.NativeClassPtr);
				StandardPurchasingModule.StoreInstance.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule.StoreInstance>.NativeClassPtr, "<storeName>k__BackingField");
				StandardPurchasingModule.StoreInstance.NativeFieldInfoPtr_field_Private_IStore_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule.StoreInstance>.NativeClassPtr, "<instance>k__BackingField");
				StandardPurchasingModule.StoreInstance.NativeMethodInfoPtr_get_storeName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule.StoreInstance>.NativeClassPtr, 100663927);
				StandardPurchasingModule.StoreInstance.NativeMethodInfoPtr_get_instance_Internal_get_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule.StoreInstance>.NativeClassPtr, 100663928);
				StandardPurchasingModule.StoreInstance.NativeMethodInfoPtr__ctor_Internal_Void_String_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule.StoreInstance>.NativeClassPtr, 100663929);
			}

			// Token: 0x060006AC RID: 1708 RVA: 0x00002510 File Offset: 0x00000710
			public StoreInstance(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019E RID: 414
			// (get) Token: 0x060006AD RID: 1709 RVA: 0x0001FB7C File Offset: 0x0001DD7C
			// (set) Token: 0x060006AE RID: 1710 RVA: 0x0001FBA5 File Offset: 0x0001DDA5
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.StoreInstance.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.StoreInstance.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700019F RID: 415
			// (get) Token: 0x060006AF RID: 1711 RVA: 0x0001FBCC File Offset: 0x0001DDCC
			// (set) Token: 0x060006B0 RID: 1712 RVA: 0x0001FC00 File Offset: 0x0001DE00
			public unsafe IStore field_Private_IStore_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.StoreInstance.NativeFieldInfoPtr_field_Private_IStore_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.StoreInstance.NativeFieldInfoPtr_field_Private_IStore_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000431 RID: 1073
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x04000432 RID: 1074
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_IStore_0;

			// Token: 0x04000433 RID: 1075
			private static readonly IntPtr NativeMethodInfoPtr_get_storeName_Internal_get_String_0;

			// Token: 0x04000434 RID: 1076
			private static readonly IntPtr NativeMethodInfoPtr_get_instance_Internal_get_IStore_0;

			// Token: 0x04000435 RID: 1077
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_IStore_0;
		}

		// Token: 0x020000AA RID: 170
		public class MicrosoftConfiguration : Object
		{
			// Token: 0x060006B1 RID: 1713 RVA: 0x0001FC28 File Offset: 0x0001DE28
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MicrosoftConfiguration(StandardPurchasingModule module)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StandardPurchasingModule.MicrosoftConfiguration>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(module);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardPurchasingModule.MicrosoftConfiguration.NativeMethodInfoPtr__ctor_Public_Void_StandardPurchasingModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006B2 RID: 1714 RVA: 0x0001FC8C File Offset: 0x0001DE8C
			// Note: this type is marked as 'beforefieldinit'.
			static MicrosoftConfiguration()
			{
				Il2CppClassPointerStore<StandardPurchasingModule.MicrosoftConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StandardPurchasingModule>.NativeClassPtr, "MicrosoftConfiguration");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StandardPurchasingModule.MicrosoftConfiguration>.NativeClassPtr);
				StandardPurchasingModule.MicrosoftConfiguration.NativeFieldInfoPtr_module = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardPurchasingModule.MicrosoftConfiguration>.NativeClassPtr, "module");
				StandardPurchasingModule.MicrosoftConfiguration.NativeMethodInfoPtr__ctor_Public_Void_StandardPurchasingModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardPurchasingModule.MicrosoftConfiguration>.NativeClassPtr, 100663930);
			}

			// Token: 0x060006B3 RID: 1715 RVA: 0x00002510 File Offset: 0x00000710
			public MicrosoftConfiguration(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A2 RID: 418
			// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0001FCE0 File Offset: 0x0001DEE0
			// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0001FD14 File Offset: 0x0001DF14
			public unsafe StandardPurchasingModule module
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.MicrosoftConfiguration.NativeFieldInfoPtr_module);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StandardPurchasingModule>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardPurchasingModule.MicrosoftConfiguration.NativeFieldInfoPtr_module), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000436 RID: 1078
			private static readonly IntPtr NativeFieldInfoPtr_module;

			// Token: 0x04000437 RID: 1079
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StandardPurchasingModule_0;
		}
	}
}
