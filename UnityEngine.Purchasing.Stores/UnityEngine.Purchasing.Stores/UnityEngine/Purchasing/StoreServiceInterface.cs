using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000073 RID: 115
	public class StoreServiceInterface : Object
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x00015208 File Offset: 0x00013408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065798, XrefRangeEnd = 1065814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetClassType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreServiceInterface.NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00015250 File Offset: 0x00013450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065814, XrefRangeEnd = 1065833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyInfo GetNameProp()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreServiceInterface.NativeMethodInfoPtr_GetNameProp_Private_Static_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00015298 File Offset: 0x00013498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065833, XrefRangeEnd = 1065855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetName()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreServiceInterface.NativeMethodInfoPtr_GetName_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x000152D4 File Offset: 0x000134D4
		// Note: this type is marked as 'beforefieldinit'.
		static StoreServiceInterface()
		{
			Il2CppClassPointerStore<StoreServiceInterface>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "StoreServiceInterface");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StoreServiceInterface>.NativeClassPtr);
			StoreServiceInterface.NativeFieldInfoPtr_s_typeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StoreServiceInterface>.NativeClassPtr, "s_typeCache");
			StoreServiceInterface.NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreServiceInterface>.NativeClassPtr, 100663692);
			StoreServiceInterface.NativeMethodInfoPtr_GetNameProp_Private_Static_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreServiceInterface>.NativeClassPtr, 100663693);
			StoreServiceInterface.NativeMethodInfoPtr_GetName_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreServiceInterface>.NativeClassPtr, 100663694);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00002510 File Offset: 0x00000710
		public StoreServiceInterface(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00015354 File Offset: 0x00013554
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0001537F File Offset: 0x0001357F
		public unsafe static Type s_typeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StoreServiceInterface.NativeFieldInfoPtr_s_typeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StoreServiceInterface.NativeFieldInfoPtr_s_typeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeFieldInfoPtr_s_typeCache;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_GetNameProp_Private_Static_PropertyInfo_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Internal_Static_String_0;
	}
}
