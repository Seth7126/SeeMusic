using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000025 RID: 37
	public class PurchasingFactory : Object
	{
		// Token: 0x06000112 RID: 274 RVA: 0x000071CC File Offset: 0x000053CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158470, RefRangeEnd = 1158471, XrefRangeStart = 1158448, XrefRangeEnd = 1158470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PurchasingFactory(IPurchasingModule first, Il2CppReferenceArray<IPurchasingModule> remainingModules = null)
		{
			if (remainingModules == null)
			{
				remainingModules = new Il2CppReferenceArray<IPurchasingModule>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remainingModules);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.NativeMethodInfoPtr__ctor_Public_Void_IPurchasingModule_Il2CppReferenceArray_1_IPurchasingModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000725C File Offset: 0x0000545C
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000072A8 File Offset: 0x000054A8
		public unsafe string storeName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.NativeMethodInfoPtr_get_storeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.NativeMethodInfoPtr_set_storeName_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00007304 File Offset: 0x00005504
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000735C File Offset: 0x0000555C
		public unsafe IStore service
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1158471, RefRangeEnd = 1158473, XrefRangeStart = 1158471, XrefRangeEnd = 1158471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.NativeMethodInfoPtr_get_service_Public_get_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.NativeMethodInfoPtr_set_service_Public_set_Void_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000073B8 File Offset: 0x000055B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158473, XrefRangeEnd = 1158475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterStore(string name, IStore s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.NativeMethodInfoPtr_RegisterStore_Public_Virtual_Final_New_Void_String_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000742C File Offset: 0x0000562C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158475, XrefRangeEnd = 1158483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterExtension<T>(T instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = instance;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref instance;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.MethodInfoStoreGeneric_RegisterExtension_Public_Virtual_Final_New_Void_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000074C4 File Offset: 0x000056C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158483, XrefRangeEnd = 1158491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterConfiguration<T>(T instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = instance;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref instance;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.MethodInfoStoreGeneric_RegisterConfiguration_Public_Virtual_Final_New_Void_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000755C File Offset: 0x0000575C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158491, XrefRangeEnd = 1158505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetConfig<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.MethodInfoStoreGeneric_GetConfig_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000075AC File Offset: 0x000057AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158505, XrefRangeEnd = 1158519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual T GetExtension<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.MethodInfoStoreGeneric_GetExtension_Public_Virtual_Final_New_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000075FC File Offset: 0x000057FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ICatalogProvider GetCatalogProvider()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingFactory.NativeMethodInfoPtr_GetCatalogProvider_Internal_ICatalogProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICatalogProvider>(intPtr3) : null;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00007652 File Offset: 0x00005852
		public PurchasingFactory(IPurchasingModule first, params IPurchasingModule[] remainingModules)
			: this(first, new Il2CppReferenceArray<IPurchasingModule>(remainingModules))
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00007668 File Offset: 0x00005868
		// Note: this type is marked as 'beforefieldinit'.
		static PurchasingFactory()
		{
			Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "PurchasingFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr);
			PurchasingFactory.NativeFieldInfoPtr_m_ConfigMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, "m_ConfigMap");
			PurchasingFactory.NativeFieldInfoPtr_m_ExtensionMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, "m_ExtensionMap");
			PurchasingFactory.NativeFieldInfoPtr_m_Store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, "m_Store");
			PurchasingFactory.NativeFieldInfoPtr_m_CatalogProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, "m_CatalogProvider");
			PurchasingFactory.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, "<storeName>k__BackingField");
			PurchasingFactory.NativeMethodInfoPtr__ctor_Public_Void_IPurchasingModule_Il2CppReferenceArray_1_IPurchasingModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663423);
			PurchasingFactory.NativeMethodInfoPtr_get_storeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663424);
			PurchasingFactory.NativeMethodInfoPtr_set_storeName_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663425);
			PurchasingFactory.NativeMethodInfoPtr_get_service_Public_get_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663426);
			PurchasingFactory.NativeMethodInfoPtr_set_service_Public_set_Void_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663427);
			PurchasingFactory.NativeMethodInfoPtr_RegisterStore_Public_Virtual_Final_New_Void_String_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663428);
			PurchasingFactory.NativeMethodInfoPtr_RegisterExtension_Public_Virtual_Final_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663429);
			PurchasingFactory.NativeMethodInfoPtr_RegisterConfiguration_Public_Virtual_Final_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663430);
			PurchasingFactory.NativeMethodInfoPtr_GetConfig_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663431);
			PurchasingFactory.NativeMethodInfoPtr_GetExtension_Public_Virtual_Final_New_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663432);
			PurchasingFactory.NativeMethodInfoPtr_GetCatalogProvider_Internal_ICatalogProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr, 100663433);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000027B0 File Offset: 0x000009B0
		public PurchasingFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000077D8 File Offset: 0x000059D8
		// (set) Token: 0x06000121 RID: 289 RVA: 0x0000780C File Offset: 0x00005A0C
		public unsafe Dictionary<Type, IStoreConfiguration> m_ConfigMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_m_ConfigMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, IStoreConfiguration>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_m_ConfigMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00007834 File Offset: 0x00005A34
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00007868 File Offset: 0x00005A68
		public unsafe Dictionary<Type, IStoreExtension> m_ExtensionMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_m_ExtensionMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, IStoreExtension>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_m_ExtensionMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00007890 File Offset: 0x00005A90
		// (set) Token: 0x06000125 RID: 293 RVA: 0x000078C4 File Offset: 0x00005AC4
		public unsafe IStore m_Store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_m_Store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_m_Store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000078EC File Offset: 0x00005AEC
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00007920 File Offset: 0x00005B20
		public unsafe ICatalogProvider m_CatalogProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_m_CatalogProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICatalogProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_m_CatalogProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00007948 File Offset: 0x00005B48
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00007971 File Offset: 0x00005B71
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingFactory.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeFieldInfoPtr_m_ConfigMap;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr_m_ExtensionMap;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr_m_Store;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr_m_CatalogProvider;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IPurchasingModule_Il2CppReferenceArray_1_IPurchasingModule_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_get_storeName_Public_get_String_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_set_storeName_Private_set_Void_String_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_get_service_Public_get_IStore_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_set_service_Public_set_Void_IStore_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStore_Public_Virtual_Final_New_Void_String_IStore_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_RegisterExtension_Public_Virtual_Final_New_Void_T_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_RegisterConfiguration_Public_Virtual_Final_New_Void_T_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_GetConfig_Public_T_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_GetExtension_Public_Virtual_Final_New_T_0;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_GetCatalogProvider_Internal_ICatalogProvider_0;

		// Token: 0x02000026 RID: 38
		private sealed class MethodInfoStoreGeneric_RegisterExtension_Public_Virtual_Final_New_Void_T_0<T>
		{
			// Token: 0x040000D5 RID: 213
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PurchasingFactory.NativeMethodInfoPtr_RegisterExtension_Public_Virtual_Final_New_Void_T_0, Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000027 RID: 39
		private sealed class MethodInfoStoreGeneric_RegisterConfiguration_Public_Virtual_Final_New_Void_T_0<T>
		{
			// Token: 0x040000D6 RID: 214
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PurchasingFactory.NativeMethodInfoPtr_RegisterConfiguration_Public_Virtual_Final_New_Void_T_0, Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000028 RID: 40
		private sealed class MethodInfoStoreGeneric_GetConfig_Public_T_0<T>
		{
			// Token: 0x040000D7 RID: 215
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PurchasingFactory.NativeMethodInfoPtr_GetConfig_Public_T_0, Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000029 RID: 41
		private sealed class MethodInfoStoreGeneric_GetExtension_Public_Virtual_Final_New_T_0<T>
		{
			// Token: 0x040000D8 RID: 216
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PurchasingFactory.NativeMethodInfoPtr_GetExtension_Public_Virtual_Final_New_T_0, Il2CppClassPointerStore<PurchasingFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
