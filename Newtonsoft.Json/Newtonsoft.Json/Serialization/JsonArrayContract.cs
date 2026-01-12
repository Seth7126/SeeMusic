using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000D2 RID: 210
	public class JsonArrayContract : JsonContainerContract
	{
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00033364 File Offset: 0x00031564
		public unsafe Type CollectionItemType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_CollectionItemType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x000333BC File Offset: 0x000315BC
		public unsafe bool IsMultidimensionalArray
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_IsMultidimensionalArray_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0003340C File Offset: 0x0003160C
		public unsafe bool IsArray
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_IsArray_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0003345C File Offset: 0x0003165C
		public unsafe bool ShouldCreateWrapper
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_ShouldCreateWrapper_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x000334AC File Offset: 0x000316AC
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x000334FC File Offset: 0x000316FC
		public unsafe bool CanDeserialize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_CanDeserialize_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_set_CanDeserialize_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00033550 File Offset: 0x00031750
		public unsafe ObjectConstructor<Object> ParameterizedCreator
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889654, XrefRangeEnd = 889663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x000335A8 File Offset: 0x000317A8
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x00033600 File Offset: 0x00031800
		public unsafe ObjectConstructor<Object> OverrideCreator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 889664, RefRangeEnd = 889665, XrefRangeStart = 889663, XrefRangeEnd = 889664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0003365C File Offset: 0x0003185C
		// (set) Token: 0x06000946 RID: 2374 RVA: 0x000336AC File Offset: 0x000318AC
		public unsafe bool HasParameterizedCreator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_HasParameterizedCreator_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_set_HasParameterizedCreator_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00033700 File Offset: 0x00031900
		public unsafe bool HasParameterizedCreatorInternal
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 889669, RefRangeEnd = 889672, XrefRangeStart = 889665, XrefRangeEnd = 889669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_get_HasParameterizedCreatorInternal_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00033750 File Offset: 0x00031950
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 889897, RefRangeEnd = 889898, XrefRangeStart = 889672, XrefRangeEnd = 889897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonArrayContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x000337B4 File Offset: 0x000319B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 889950, RefRangeEnd = 889954, XrefRangeStart = 889898, XrefRangeEnd = 889950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IWrappedCollection CreateWrapper(Object list)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_CreateWrapper_Internal_IWrappedCollection_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWrappedCollection>(intPtr3) : null;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00033824 File Offset: 0x00031A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889954, XrefRangeEnd = 889984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IList CreateTemporaryCollection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_CreateTemporaryCollection_Internal_IList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList>(intPtr3) : null;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0003387C File Offset: 0x00031A7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 890002, RefRangeEnd = 890004, XrefRangeStart = 889984, XrefRangeEnd = 890002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StoreFSharpListCreatorIfNecessary(Type underlyingType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonArrayContract.NativeMethodInfoPtr_StoreFSharpListCreatorIfNecessary_Private_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x000338D8 File Offset: 0x00031AD8
		// Note: this type is marked as 'beforefieldinit'.
		static JsonArrayContract()
		{
			Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonArrayContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr);
			JsonArrayContract.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "<CollectionItemType>k__BackingField");
			JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "<IsMultidimensionalArray>k__BackingField");
			JsonArrayContract.NativeFieldInfoPtr__genericCollectionDefinitionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "_genericCollectionDefinitionType");
			JsonArrayContract.NativeFieldInfoPtr__genericWrapperType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "_genericWrapperType");
			JsonArrayContract.NativeFieldInfoPtr__genericWrapperCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "_genericWrapperCreator");
			JsonArrayContract.NativeFieldInfoPtr__genericTemporaryCollectionCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "_genericTemporaryCollectionCreator");
			JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "<IsArray>k__BackingField");
			JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "<ShouldCreateWrapper>k__BackingField");
			JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "<CanDeserialize>k__BackingField");
			JsonArrayContract.NativeFieldInfoPtr__parameterizedConstructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "_parameterizedConstructor");
			JsonArrayContract.NativeFieldInfoPtr__parameterizedCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "_parameterizedCreator");
			JsonArrayContract.NativeFieldInfoPtr__overrideCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "_overrideCreator");
			JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, "<HasParameterizedCreator>k__BackingField");
			JsonArrayContract.NativeMethodInfoPtr_get_CollectionItemType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664465);
			JsonArrayContract.NativeMethodInfoPtr_get_IsMultidimensionalArray_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664466);
			JsonArrayContract.NativeMethodInfoPtr_get_IsArray_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664467);
			JsonArrayContract.NativeMethodInfoPtr_get_ShouldCreateWrapper_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664468);
			JsonArrayContract.NativeMethodInfoPtr_get_CanDeserialize_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664469);
			JsonArrayContract.NativeMethodInfoPtr_set_CanDeserialize_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664470);
			JsonArrayContract.NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664471);
			JsonArrayContract.NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664472);
			JsonArrayContract.NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664473);
			JsonArrayContract.NativeMethodInfoPtr_get_HasParameterizedCreator_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664474);
			JsonArrayContract.NativeMethodInfoPtr_set_HasParameterizedCreator_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664475);
			JsonArrayContract.NativeMethodInfoPtr_get_HasParameterizedCreatorInternal_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664476);
			JsonArrayContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664477);
			JsonArrayContract.NativeMethodInfoPtr_CreateWrapper_Internal_IWrappedCollection_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664478);
			JsonArrayContract.NativeMethodInfoPtr_CreateTemporaryCollection_Internal_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664479);
			JsonArrayContract.NativeMethodInfoPtr_StoreFSharpListCreatorIfNecessary_Private_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonArrayContract>.NativeClassPtr, 100664480);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00033B4C File Offset: 0x00031D4C
		public JsonArrayContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00033B58 File Offset: 0x00031D58
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x00033B8C File Offset: 0x00031D8C
		public new unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00033BB4 File Offset: 0x00031DB4
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x00033BDC File Offset: 0x00031DDC
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00033C00 File Offset: 0x00031E00
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x00033C34 File Offset: 0x00031E34
		public unsafe Type _genericCollectionDefinitionType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__genericCollectionDefinitionType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__genericCollectionDefinitionType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00033C5C File Offset: 0x00031E5C
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x00033C90 File Offset: 0x00031E90
		public unsafe Type _genericWrapperType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__genericWrapperType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__genericWrapperType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00033CB8 File Offset: 0x00031EB8
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x00033CEC File Offset: 0x00031EEC
		public unsafe ObjectConstructor<Object> _genericWrapperCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__genericWrapperCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__genericWrapperCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x00033D14 File Offset: 0x00031F14
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x00033D48 File Offset: 0x00031F48
		public unsafe Func<Object> _genericTemporaryCollectionCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__genericTemporaryCollectionCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__genericTemporaryCollectionCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x00033D70 File Offset: 0x00031F70
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x00033D98 File Offset: 0x00031F98
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x00033DBC File Offset: 0x00031FBC
		// (set) Token: 0x0600095D RID: 2397 RVA: 0x00033DE4 File Offset: 0x00031FE4
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x00033E08 File Offset: 0x00032008
		// (set) Token: 0x0600095F RID: 2399 RVA: 0x00033E30 File Offset: 0x00032030
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x00033E54 File Offset: 0x00032054
		// (set) Token: 0x06000961 RID: 2401 RVA: 0x00033E88 File Offset: 0x00032088
		public unsafe ConstructorInfo _parameterizedConstructor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__parameterizedConstructor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__parameterizedConstructor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x00033EB0 File Offset: 0x000320B0
		// (set) Token: 0x06000963 RID: 2403 RVA: 0x00033EE4 File Offset: 0x000320E4
		public unsafe ObjectConstructor<Object> _parameterizedCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__parameterizedCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__parameterizedCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x00033F0C File Offset: 0x0003210C
		// (set) Token: 0x06000965 RID: 2405 RVA: 0x00033F40 File Offset: 0x00032140
		public unsafe ObjectConstructor<Object> _overrideCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__overrideCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr__overrideCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x00033F68 File Offset: 0x00032168
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x00033F90 File Offset: 0x00032190
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonArrayContract.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeFieldInfoPtr__genericCollectionDefinitionType;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeFieldInfoPtr__genericWrapperType;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeFieldInfoPtr__genericWrapperCreator;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeFieldInfoPtr__genericTemporaryCollectionCreator;

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04000720 RID: 1824
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x04000721 RID: 1825
		private static readonly IntPtr NativeFieldInfoPtr__parameterizedConstructor;

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeFieldInfoPtr__parameterizedCreator;

		// Token: 0x04000723 RID: 1827
		private static readonly IntPtr NativeFieldInfoPtr__overrideCreator;

		// Token: 0x04000724 RID: 1828
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x04000725 RID: 1829
		private static readonly IntPtr NativeMethodInfoPtr_get_CollectionItemType_Public_get_Type_0;

		// Token: 0x04000726 RID: 1830
		private static readonly IntPtr NativeMethodInfoPtr_get_IsMultidimensionalArray_Public_get_Boolean_0;

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeMethodInfoPtr_get_IsArray_Internal_get_Boolean_0;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldCreateWrapper_Internal_get_Boolean_0;

		// Token: 0x04000729 RID: 1833
		private static readonly IntPtr NativeMethodInfoPtr_get_CanDeserialize_Internal_get_Boolean_0;

		// Token: 0x0400072A RID: 1834
		private static readonly IntPtr NativeMethodInfoPtr_set_CanDeserialize_Private_set_Void_Boolean_0;

		// Token: 0x0400072B RID: 1835
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0;

		// Token: 0x0400072C RID: 1836
		private static readonly IntPtr NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0;

		// Token: 0x0400072D RID: 1837
		private static readonly IntPtr NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0;

		// Token: 0x0400072E RID: 1838
		private static readonly IntPtr NativeMethodInfoPtr_get_HasParameterizedCreator_Public_get_Boolean_0;

		// Token: 0x0400072F RID: 1839
		private static readonly IntPtr NativeMethodInfoPtr_set_HasParameterizedCreator_Public_set_Void_Boolean_0;

		// Token: 0x04000730 RID: 1840
		private static readonly IntPtr NativeMethodInfoPtr_get_HasParameterizedCreatorInternal_Internal_get_Boolean_0;

		// Token: 0x04000731 RID: 1841
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x04000732 RID: 1842
		private static readonly IntPtr NativeMethodInfoPtr_CreateWrapper_Internal_IWrappedCollection_Object_0;

		// Token: 0x04000733 RID: 1843
		private static readonly IntPtr NativeMethodInfoPtr_CreateTemporaryCollection_Internal_IList_0;

		// Token: 0x04000734 RID: 1844
		private static readonly IntPtr NativeMethodInfoPtr_StoreFSharpListCreatorIfNecessary_Private_Void_Type_0;
	}
}
