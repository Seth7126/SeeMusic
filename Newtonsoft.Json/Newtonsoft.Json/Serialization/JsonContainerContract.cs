using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000D3 RID: 211
	public class JsonContainerContract : JsonContract
	{
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x00033FB4 File Offset: 0x000321B4
		// (set) Token: 0x06000969 RID: 2409 RVA: 0x0003400C File Offset: 0x0003220C
		public unsafe JsonContract ItemContract
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_get_ItemContract_Internal_get_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 890008, RefRangeEnd = 890009, XrefRangeStart = 890004, XrefRangeEnd = 890008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_set_ItemContract_Internal_set_Void_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x00034068 File Offset: 0x00032268
		public unsafe JsonContract FinalItemContract
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_get_FinalItemContract_Internal_get_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr3) : null;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x000340C0 File Offset: 0x000322C0
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x00034118 File Offset: 0x00032318
		public unsafe JsonConverter ItemConverter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_get_ItemConverter_Public_get_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_set_ItemConverter_Public_set_Void_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00034174 File Offset: 0x00032374
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x000341C0 File Offset: 0x000323C0
		public unsafe Nullable<bool> ItemIsReference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_get_ItemIsReference_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_set_ItemIsReference_Public_set_Void_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00034220 File Offset: 0x00032420
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x0003426C File Offset: 0x0003246C
		public unsafe Nullable<ReferenceLoopHandling> ItemReferenceLoopHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_get_ItemReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<ReferenceLoopHandling>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_set_ItemReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x000342CC File Offset: 0x000324CC
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x00034318 File Offset: 0x00032518
		public unsafe Nullable<TypeNameHandling> ItemTypeNameHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_get_ItemTypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TypeNameHandling>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr_set_ItemTypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00034378 File Offset: 0x00032578
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 890024, RefRangeEnd = 890029, XrefRangeStart = 890009, XrefRangeEnd = 890024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonContainerContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerContract.NativeMethodInfoPtr__ctor_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x000343DC File Offset: 0x000325DC
		// Note: this type is marked as 'beforefieldinit'.
		static JsonContainerContract()
		{
			Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonContainerContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr);
			JsonContainerContract.NativeFieldInfoPtr__itemContract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, "_itemContract");
			JsonContainerContract.NativeFieldInfoPtr__finalItemContract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, "_finalItemContract");
			JsonContainerContract.NativeFieldInfoPtr_field_Private_JsonConverter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, "<ItemConverter>k__BackingField");
			JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, "<ItemIsReference>k__BackingField");
			JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, "<ItemReferenceLoopHandling>k__BackingField");
			JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, "<ItemTypeNameHandling>k__BackingField");
			JsonContainerContract.NativeMethodInfoPtr_get_ItemContract_Internal_get_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664481);
			JsonContainerContract.NativeMethodInfoPtr_set_ItemContract_Internal_set_Void_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664482);
			JsonContainerContract.NativeMethodInfoPtr_get_FinalItemContract_Internal_get_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664483);
			JsonContainerContract.NativeMethodInfoPtr_get_ItemConverter_Public_get_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664484);
			JsonContainerContract.NativeMethodInfoPtr_set_ItemConverter_Public_set_Void_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664485);
			JsonContainerContract.NativeMethodInfoPtr_get_ItemIsReference_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664486);
			JsonContainerContract.NativeMethodInfoPtr_set_ItemIsReference_Public_set_Void_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664487);
			JsonContainerContract.NativeMethodInfoPtr_get_ItemReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664488);
			JsonContainerContract.NativeMethodInfoPtr_set_ItemReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664489);
			JsonContainerContract.NativeMethodInfoPtr_get_ItemTypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664490);
			JsonContainerContract.NativeMethodInfoPtr_set_ItemTypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664491);
			JsonContainerContract.NativeMethodInfoPtr__ctor_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerContract>.NativeClassPtr, 100664492);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00034574 File Offset: 0x00032774
		public JsonContainerContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00034580 File Offset: 0x00032780
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x000345B4 File Offset: 0x000327B4
		public unsafe JsonContract _itemContract
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr__itemContract);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr__itemContract), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x000345DC File Offset: 0x000327DC
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x00034610 File Offset: 0x00032810
		public unsafe JsonContract _finalItemContract
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr__finalItemContract);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr__finalItemContract), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x00034638 File Offset: 0x00032838
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0003466C File Offset: 0x0003286C
		public new unsafe JsonConverter field_Private_JsonConverter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr_field_Private_JsonConverter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr_field_Private_JsonConverter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x00034694 File Offset: 0x00032894
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x000346C6 File Offset: 0x000328C6
		public new Nullable<bool> field_Private_Nullable_1_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x000346FC File Offset: 0x000328FC
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0003472E File Offset: 0x0003292E
		public Nullable<ReferenceLoopHandling> field_Private_Nullable_1_ReferenceLoopHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_0);
				return new Nullable<ReferenceLoopHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<ReferenceLoopHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<ReferenceLoopHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x00034764 File Offset: 0x00032964
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x00034796 File Offset: 0x00032996
		public Nullable<TypeNameHandling> field_Private_Nullable_1_TypeNameHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_0);
				return new Nullable<TypeNameHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TypeNameHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerContract.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TypeNameHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000735 RID: 1845
		private static readonly IntPtr NativeFieldInfoPtr__itemContract;

		// Token: 0x04000736 RID: 1846
		private static readonly IntPtr NativeFieldInfoPtr__finalItemContract;

		// Token: 0x04000737 RID: 1847
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonConverter_0;

		// Token: 0x04000738 RID: 1848
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0;

		// Token: 0x04000739 RID: 1849
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_0;

		// Token: 0x0400073A RID: 1850
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_0;

		// Token: 0x0400073B RID: 1851
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemContract_Internal_get_JsonContract_0;

		// Token: 0x0400073C RID: 1852
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemContract_Internal_set_Void_JsonContract_0;

		// Token: 0x0400073D RID: 1853
		private static readonly IntPtr NativeMethodInfoPtr_get_FinalItemContract_Internal_get_JsonContract_0;

		// Token: 0x0400073E RID: 1854
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemConverter_Public_get_JsonConverter_0;

		// Token: 0x0400073F RID: 1855
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemConverter_Public_set_Void_JsonConverter_0;

		// Token: 0x04000740 RID: 1856
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemIsReference_Public_get_Nullable_1_Boolean_0;

		// Token: 0x04000741 RID: 1857
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemIsReference_Public_set_Void_Nullable_1_Boolean_0;

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemTypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemTypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_0;
	}
}
