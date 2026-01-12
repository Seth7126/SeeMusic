using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000074 RID: 116
	public class UdpIapBridgeInterface : Object
	{
		// Token: 0x0600045B RID: 1115 RVA: 0x00015394 File Offset: 0x00013594
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1065871, RefRangeEnd = 1065882, XrefRangeStart = 1065855, XrefRangeEnd = 1065871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetClassType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UdpIapBridgeInterface.NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x000153DC File Offset: 0x000135DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065882, XrefRangeEnd = 1065887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetInitMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UdpIapBridgeInterface.NativeMethodInfoPtr_GetInitMethod_Internal_Static_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00015424 File Offset: 0x00013624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065887, XrefRangeEnd = 1065892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetPurchaseMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UdpIapBridgeInterface.NativeMethodInfoPtr_GetPurchaseMethod_Internal_Static_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001546C File Offset: 0x0001366C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065892, XrefRangeEnd = 1065897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetRetrieveProductsMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UdpIapBridgeInterface.NativeMethodInfoPtr_GetRetrieveProductsMethod_Internal_Static_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x000154B4 File Offset: 0x000136B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065897, XrefRangeEnd = 1065902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetFinishTransactionMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UdpIapBridgeInterface.NativeMethodInfoPtr_GetFinishTransactionMethod_Internal_Static_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000154FC File Offset: 0x000136FC
		// Note: this type is marked as 'beforefieldinit'.
		static UdpIapBridgeInterface()
		{
			Il2CppClassPointerStore<UdpIapBridgeInterface>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UdpIapBridgeInterface");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UdpIapBridgeInterface>.NativeClassPtr);
			UdpIapBridgeInterface.NativeFieldInfoPtr_s_typeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UdpIapBridgeInterface>.NativeClassPtr, "s_typeCache");
			UdpIapBridgeInterface.NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UdpIapBridgeInterface>.NativeClassPtr, 100663695);
			UdpIapBridgeInterface.NativeMethodInfoPtr_GetInitMethod_Internal_Static_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UdpIapBridgeInterface>.NativeClassPtr, 100663696);
			UdpIapBridgeInterface.NativeMethodInfoPtr_GetPurchaseMethod_Internal_Static_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UdpIapBridgeInterface>.NativeClassPtr, 100663697);
			UdpIapBridgeInterface.NativeMethodInfoPtr_GetRetrieveProductsMethod_Internal_Static_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UdpIapBridgeInterface>.NativeClassPtr, 100663698);
			UdpIapBridgeInterface.NativeMethodInfoPtr_GetFinishTransactionMethod_Internal_Static_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UdpIapBridgeInterface>.NativeClassPtr, 100663699);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00002510 File Offset: 0x00000710
		public UdpIapBridgeInterface(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x000155A4 File Offset: 0x000137A4
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x000155CF File Offset: 0x000137CF
		public unsafe static Type s_typeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UdpIapBridgeInterface.NativeFieldInfoPtr_s_typeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UdpIapBridgeInterface.NativeFieldInfoPtr_s_typeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeFieldInfoPtr_s_typeCache;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_GetInitMethod_Internal_Static_MethodInfo_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_GetPurchaseMethod_Internal_Static_MethodInfo_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_GetRetrieveProductsMethod_Internal_Static_MethodInfo_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_GetFinishTransactionMethod_Internal_Static_MethodInfo_0;
	}
}
