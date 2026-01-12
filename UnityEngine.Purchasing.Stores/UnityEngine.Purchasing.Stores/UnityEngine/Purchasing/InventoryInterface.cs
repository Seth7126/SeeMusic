using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000071 RID: 113
	public class InventoryInterface : Object
	{
		// Token: 0x06000441 RID: 1089 RVA: 0x00014D0C File Offset: 0x00012F0C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1065718, RefRangeEnd = 1065724, XrefRangeStart = 1065702, XrefRangeEnd = 1065718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetClassType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InventoryInterface.NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00014D54 File Offset: 0x00012F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065724, XrefRangeEnd = 1065729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetProductListMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InventoryInterface.NativeMethodInfoPtr_GetProductListMethod_Internal_Static_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00014D9C File Offset: 0x00012F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1065734, RefRangeEnd = 1065735, XrefRangeStart = 1065729, XrefRangeEnd = 1065734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetPurchaseInfoMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InventoryInterface.NativeMethodInfoPtr_GetPurchaseInfoMethod_Internal_Static_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00014DE4 File Offset: 0x00012FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065735, XrefRangeEnd = 1065740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo HasPurchaseMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InventoryInterface.NativeMethodInfoPtr_HasPurchaseMethod_Internal_Static_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00014E2C File Offset: 0x0001302C
		// Note: this type is marked as 'beforefieldinit'.
		static InventoryInterface()
		{
			Il2CppClassPointerStore<InventoryInterface>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "InventoryInterface");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InventoryInterface>.NativeClassPtr);
			InventoryInterface.NativeFieldInfoPtr_s_typeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InventoryInterface>.NativeClassPtr, "s_typeCache");
			InventoryInterface.NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryInterface>.NativeClassPtr, 100663681);
			InventoryInterface.NativeMethodInfoPtr_GetProductListMethod_Internal_Static_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryInterface>.NativeClassPtr, 100663682);
			InventoryInterface.NativeMethodInfoPtr_GetPurchaseInfoMethod_Internal_Static_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryInterface>.NativeClassPtr, 100663683);
			InventoryInterface.NativeMethodInfoPtr_HasPurchaseMethod_Internal_Static_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryInterface>.NativeClassPtr, 100663684);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00002510 File Offset: 0x00000710
		public InventoryInterface(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00014EC0 File Offset: 0x000130C0
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00014EEB File Offset: 0x000130EB
		public unsafe static Type s_typeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InventoryInterface.NativeFieldInfoPtr_s_typeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InventoryInterface.NativeFieldInfoPtr_s_typeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeFieldInfoPtr_s_typeCache;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeMethodInfoPtr_GetProductListMethod_Internal_Static_MethodInfo_0;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeMethodInfoPtr_GetPurchaseInfoMethod_Internal_Static_MethodInfo_0;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr_HasPurchaseMethod_Internal_Static_MethodInfo_0;
	}
}
