using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200000A RID: 10
	public class LegacyAnalyticsWrapper : Object
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002C5C File Offset: 0x00000E5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157994, XrefRangeEnd = 1158008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LegacyAnalyticsWrapper(IAnalyticsAdapter legacyAdapter, IAnalyticsAdapter emptyAdapter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyAdapter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(emptyAdapter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LegacyAnalyticsWrapper.NativeMethodInfoPtr__ctor_Internal_Void_IAnalyticsAdapter_IAnalyticsAdapter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002CD8 File Offset: 0x00000ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158008, XrefRangeEnd = 1158013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SendTransactionEvent(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LegacyAnalyticsWrapper.NativeMethodInfoPtr_SendTransactionEvent_Public_Virtual_Final_New_Void_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002D34 File Offset: 0x00000F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158013, XrefRangeEnd = 1158017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SendTransactionFailedEvent(Product product, PurchaseFailureDescription description)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(description);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LegacyAnalyticsWrapper.NativeMethodInfoPtr_SendTransactionFailedEvent_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002DA8 File Offset: 0x00000FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158017, XrefRangeEnd = 1158021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnUpdatedCoreServicesEnvironment(string currentEnvironment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(currentEnvironment);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LegacyAnalyticsWrapper.NativeMethodInfoPtr_OnUpdatedCoreServicesEnvironment_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002E04 File Offset: 0x00001004
		public unsafe IAnalyticsAdapter m_AnalyticsAdapter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LegacyAnalyticsWrapper.NativeMethodInfoPtr_get_m_AnalyticsAdapter_Private_get_IAnalyticsAdapter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAnalyticsAdapter>(intPtr3) : null;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002E5C File Offset: 0x0000105C
		// Note: this type is marked as 'beforefieldinit'.
		static LegacyAnalyticsWrapper()
		{
			Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "LegacyAnalyticsWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr);
			LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_Enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr, "m_Enabled");
			LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_LegacyAdapter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr, "m_LegacyAdapter");
			LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_EmptyAdapter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr, "m_EmptyAdapter");
			LegacyAnalyticsWrapper.NativeMethodInfoPtr__ctor_Internal_Void_IAnalyticsAdapter_IAnalyticsAdapter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr, 100663315);
			LegacyAnalyticsWrapper.NativeMethodInfoPtr_SendTransactionEvent_Public_Virtual_Final_New_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr, 100663316);
			LegacyAnalyticsWrapper.NativeMethodInfoPtr_SendTransactionFailedEvent_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr, 100663317);
			LegacyAnalyticsWrapper.NativeMethodInfoPtr_OnUpdatedCoreServicesEnvironment_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr, 100663318);
			LegacyAnalyticsWrapper.NativeMethodInfoPtr_get_m_AnalyticsAdapter_Private_get_IAnalyticsAdapter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LegacyAnalyticsWrapper>.NativeClassPtr, 100663319);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000027B0 File Offset: 0x000009B0
		public LegacyAnalyticsWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002F2C File Offset: 0x0000112C
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002F54 File Offset: 0x00001154
		public unsafe bool m_Enabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_Enabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_Enabled)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002F78 File Offset: 0x00001178
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002FAC File Offset: 0x000011AC
		public unsafe IAnalyticsAdapter m_LegacyAdapter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_LegacyAdapter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAnalyticsAdapter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_LegacyAdapter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002FD4 File Offset: 0x000011D4
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003008 File Offset: 0x00001208
		public unsafe IAnalyticsAdapter m_EmptyAdapter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_EmptyAdapter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAnalyticsAdapter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LegacyAnalyticsWrapper.NativeFieldInfoPtr_m_EmptyAdapter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_m_Enabled;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_m_LegacyAdapter;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr_m_EmptyAdapter;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IAnalyticsAdapter_IAnalyticsAdapter_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_SendTransactionEvent_Public_Virtual_Final_New_Void_Product_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_SendTransactionFailedEvent_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_OnUpdatedCoreServicesEnvironment_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_get_m_AnalyticsAdapter_Private_get_IAnalyticsAdapter_0;
	}
}
