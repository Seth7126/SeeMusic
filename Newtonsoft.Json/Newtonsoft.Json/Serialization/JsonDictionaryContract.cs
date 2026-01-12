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
	// Token: 0x020000DC RID: 220
	public class JsonDictionaryContract : JsonContainerContract
	{
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x00036560 File Offset: 0x00034760
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x000365B8 File Offset: 0x000347B8
		public unsafe Func<string, string> DictionaryKeyResolver
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_DictionaryKeyResolver_Public_get_Func_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_set_DictionaryKeyResolver_Public_set_Void_Func_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00036614 File Offset: 0x00034814
		public unsafe Type DictionaryKeyType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_DictionaryKeyType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0003666C File Offset: 0x0003486C
		public unsafe Type DictionaryValueType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_DictionaryValueType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x000366C4 File Offset: 0x000348C4
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x0003671C File Offset: 0x0003491C
		public unsafe JsonContract KeyContract
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_KeyContract_Internal_get_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_set_KeyContract_Internal_set_Void_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x00036778 File Offset: 0x00034978
		public unsafe bool ShouldCreateWrapper
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_ShouldCreateWrapper_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x000367C8 File Offset: 0x000349C8
		public unsafe ObjectConstructor<Object> ParameterizedCreator
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890314, XrefRangeEnd = 890323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00036820 File Offset: 0x00034A20
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x00036878 File Offset: 0x00034A78
		public unsafe ObjectConstructor<Object> OverrideCreator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x000368D4 File Offset: 0x00034AD4
		// (set) Token: 0x060009FB RID: 2555 RVA: 0x00036924 File Offset: 0x00034B24
		public unsafe bool HasParameterizedCreator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_HasParameterizedCreator_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_set_HasParameterizedCreator_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x00036978 File Offset: 0x00034B78
		public unsafe bool HasParameterizedCreatorInternal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 890327, RefRangeEnd = 890328, XrefRangeStart = 890323, XrefRangeEnd = 890327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_get_HasParameterizedCreatorInternal_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x000369C8 File Offset: 0x00034BC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890472, RefRangeEnd = 890473, XrefRangeStart = 890328, XrefRangeEnd = 890472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonDictionaryContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00036A2C File Offset: 0x00034C2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 890504, RefRangeEnd = 890507, XrefRangeStart = 890473, XrefRangeEnd = 890504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IWrappedDictionary CreateWrapper(Object dictionary)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dictionary);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_CreateWrapper_Internal_IWrappedDictionary_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWrappedDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00036A9C File Offset: 0x00034C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890507, XrefRangeEnd = 890539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary CreateTemporaryDictionary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDictionaryContract.NativeMethodInfoPtr_CreateTemporaryDictionary_Internal_IDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00036AF4 File Offset: 0x00034CF4
		// Note: this type is marked as 'beforefieldinit'.
		static JsonDictionaryContract()
		{
			Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonDictionaryContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr);
			JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "<DictionaryKeyResolver>k__BackingField");
			JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "<DictionaryKeyType>k__BackingField");
			JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Type_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "<DictionaryValueType>k__BackingField");
			JsonDictionaryContract.NativeFieldInfoPtr_field_Private_JsonContract_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "<KeyContract>k__BackingField");
			JsonDictionaryContract.NativeFieldInfoPtr__genericCollectionDefinitionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "_genericCollectionDefinitionType");
			JsonDictionaryContract.NativeFieldInfoPtr__genericWrapperType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "_genericWrapperType");
			JsonDictionaryContract.NativeFieldInfoPtr__genericWrapperCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "_genericWrapperCreator");
			JsonDictionaryContract.NativeFieldInfoPtr__genericTemporaryDictionaryCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "_genericTemporaryDictionaryCreator");
			JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "<ShouldCreateWrapper>k__BackingField");
			JsonDictionaryContract.NativeFieldInfoPtr__parameterizedConstructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "_parameterizedConstructor");
			JsonDictionaryContract.NativeFieldInfoPtr__overrideCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "_overrideCreator");
			JsonDictionaryContract.NativeFieldInfoPtr__parameterizedCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "_parameterizedCreator");
			JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, "<HasParameterizedCreator>k__BackingField");
			JsonDictionaryContract.NativeMethodInfoPtr_get_DictionaryKeyResolver_Public_get_Func_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664531);
			JsonDictionaryContract.NativeMethodInfoPtr_set_DictionaryKeyResolver_Public_set_Void_Func_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664532);
			JsonDictionaryContract.NativeMethodInfoPtr_get_DictionaryKeyType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664533);
			JsonDictionaryContract.NativeMethodInfoPtr_get_DictionaryValueType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664534);
			JsonDictionaryContract.NativeMethodInfoPtr_get_KeyContract_Internal_get_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664535);
			JsonDictionaryContract.NativeMethodInfoPtr_set_KeyContract_Internal_set_Void_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664536);
			JsonDictionaryContract.NativeMethodInfoPtr_get_ShouldCreateWrapper_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664537);
			JsonDictionaryContract.NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664538);
			JsonDictionaryContract.NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664539);
			JsonDictionaryContract.NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664540);
			JsonDictionaryContract.NativeMethodInfoPtr_get_HasParameterizedCreator_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664541);
			JsonDictionaryContract.NativeMethodInfoPtr_set_HasParameterizedCreator_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664542);
			JsonDictionaryContract.NativeMethodInfoPtr_get_HasParameterizedCreatorInternal_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664543);
			JsonDictionaryContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664544);
			JsonDictionaryContract.NativeMethodInfoPtr_CreateWrapper_Internal_IWrappedDictionary_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664545);
			JsonDictionaryContract.NativeMethodInfoPtr_CreateTemporaryDictionary_Internal_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDictionaryContract>.NativeClassPtr, 100664546);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00033B4C File Offset: 0x00031D4C
		public JsonDictionaryContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x00036D68 File Offset: 0x00034F68
		// (set) Token: 0x06000A03 RID: 2563 RVA: 0x00036D9C File Offset: 0x00034F9C
		public unsafe Func<string, string> field_Private_Func_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x00036DC4 File Offset: 0x00034FC4
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x00036DF8 File Offset: 0x00034FF8
		public new unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x00036E20 File Offset: 0x00035020
		// (set) Token: 0x06000A07 RID: 2567 RVA: 0x00036E54 File Offset: 0x00035054
		public unsafe Type field_Private_Type_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Type_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Type_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00036E7C File Offset: 0x0003507C
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x00036EB0 File Offset: 0x000350B0
		public unsafe JsonContract field_Private_JsonContract_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_JsonContract_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_JsonContract_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00036ED8 File Offset: 0x000350D8
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x00036F0C File Offset: 0x0003510C
		public unsafe Type _genericCollectionDefinitionType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__genericCollectionDefinitionType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__genericCollectionDefinitionType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x00036F34 File Offset: 0x00035134
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x00036F68 File Offset: 0x00035168
		public unsafe Type _genericWrapperType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__genericWrapperType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__genericWrapperType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x00036F90 File Offset: 0x00035190
		// (set) Token: 0x06000A0F RID: 2575 RVA: 0x00036FC4 File Offset: 0x000351C4
		public unsafe ObjectConstructor<Object> _genericWrapperCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__genericWrapperCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__genericWrapperCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x00036FEC File Offset: 0x000351EC
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x00037020 File Offset: 0x00035220
		public unsafe Func<Object> _genericTemporaryDictionaryCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__genericTemporaryDictionaryCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__genericTemporaryDictionaryCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00037048 File Offset: 0x00035248
		// (set) Token: 0x06000A13 RID: 2579 RVA: 0x00037070 File Offset: 0x00035270
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00037094 File Offset: 0x00035294
		// (set) Token: 0x06000A15 RID: 2581 RVA: 0x000370C8 File Offset: 0x000352C8
		public unsafe ConstructorInfo _parameterizedConstructor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__parameterizedConstructor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__parameterizedConstructor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x000370F0 File Offset: 0x000352F0
		// (set) Token: 0x06000A17 RID: 2583 RVA: 0x00037124 File Offset: 0x00035324
		public unsafe ObjectConstructor<Object> _overrideCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__overrideCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__overrideCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x0003714C File Offset: 0x0003534C
		// (set) Token: 0x06000A19 RID: 2585 RVA: 0x00037180 File Offset: 0x00035380
		public unsafe ObjectConstructor<Object> _parameterizedCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__parameterizedCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr__parameterizedCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x000371A8 File Offset: 0x000353A8
		// (set) Token: 0x06000A1B RID: 2587 RVA: 0x000371D0 File Offset: 0x000353D0
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDictionaryContract.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_String_String_0;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_1;

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonContract_0;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeFieldInfoPtr__genericCollectionDefinitionType;

		// Token: 0x04000793 RID: 1939
		private static readonly IntPtr NativeFieldInfoPtr__genericWrapperType;

		// Token: 0x04000794 RID: 1940
		private static readonly IntPtr NativeFieldInfoPtr__genericWrapperCreator;

		// Token: 0x04000795 RID: 1941
		private static readonly IntPtr NativeFieldInfoPtr__genericTemporaryDictionaryCreator;

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000797 RID: 1943
		private static readonly IntPtr NativeFieldInfoPtr__parameterizedConstructor;

		// Token: 0x04000798 RID: 1944
		private static readonly IntPtr NativeFieldInfoPtr__overrideCreator;

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeFieldInfoPtr__parameterizedCreator;

		// Token: 0x0400079A RID: 1946
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400079B RID: 1947
		private static readonly IntPtr NativeMethodInfoPtr_get_DictionaryKeyResolver_Public_get_Func_2_String_String_0;

		// Token: 0x0400079C RID: 1948
		private static readonly IntPtr NativeMethodInfoPtr_set_DictionaryKeyResolver_Public_set_Void_Func_2_String_String_0;

		// Token: 0x0400079D RID: 1949
		private static readonly IntPtr NativeMethodInfoPtr_get_DictionaryKeyType_Public_get_Type_0;

		// Token: 0x0400079E RID: 1950
		private static readonly IntPtr NativeMethodInfoPtr_get_DictionaryValueType_Public_get_Type_0;

		// Token: 0x0400079F RID: 1951
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyContract_Internal_get_JsonContract_0;

		// Token: 0x040007A0 RID: 1952
		private static readonly IntPtr NativeMethodInfoPtr_set_KeyContract_Internal_set_Void_JsonContract_0;

		// Token: 0x040007A1 RID: 1953
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldCreateWrapper_Internal_get_Boolean_0;

		// Token: 0x040007A2 RID: 1954
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0;

		// Token: 0x040007A3 RID: 1955
		private static readonly IntPtr NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0;

		// Token: 0x040007A4 RID: 1956
		private static readonly IntPtr NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0;

		// Token: 0x040007A5 RID: 1957
		private static readonly IntPtr NativeMethodInfoPtr_get_HasParameterizedCreator_Public_get_Boolean_0;

		// Token: 0x040007A6 RID: 1958
		private static readonly IntPtr NativeMethodInfoPtr_set_HasParameterizedCreator_Public_set_Void_Boolean_0;

		// Token: 0x040007A7 RID: 1959
		private static readonly IntPtr NativeMethodInfoPtr_get_HasParameterizedCreatorInternal_Internal_get_Boolean_0;

		// Token: 0x040007A8 RID: 1960
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x040007A9 RID: 1961
		private static readonly IntPtr NativeMethodInfoPtr_CreateWrapper_Internal_IWrappedDictionary_Object_0;

		// Token: 0x040007AA RID: 1962
		private static readonly IntPtr NativeMethodInfoPtr_CreateTemporaryDictionary_Internal_IDictionary_0;
	}
}
