using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json
{
	// Token: 0x02000025 RID: 37
	public sealed class JsonPropertyAttribute : Attribute
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000059C0 File Offset: 0x00003BC0
		public unsafe Type ItemConverterType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_ItemConverterType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005A18 File Offset: 0x00003C18
		public unsafe Il2CppReferenceArray<Object> ItemConverterParameters
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_ItemConverterParameters_Public_get_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005A70 File Offset: 0x00003C70
		public unsafe Type NamingStrategyType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_NamingStrategyType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005AC8 File Offset: 0x00003CC8
		public unsafe Il2CppReferenceArray<Object> NamingStrategyParameters
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_NamingStrategyParameters_Public_get_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005B20 File Offset: 0x00003D20
		public unsafe NullValueHandling NullValueHandling
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 878704, RefRangeEnd = 878705, XrefRangeStart = 878703, XrefRangeEnd = 878704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_NullValueHandling_Public_get_NullValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005B70 File Offset: 0x00003D70
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00005BC0 File Offset: 0x00003DC0
		public unsafe DefaultValueHandling DefaultValueHandling
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 878706, RefRangeEnd = 878707, XrefRangeStart = 878705, XrefRangeEnd = 878706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_DefaultValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878707, XrefRangeEnd = 878710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_set_DefaultValueHandling_Public_set_Void_DefaultValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005C14 File Offset: 0x00003E14
		public unsafe TypeNameHandling TypeNameHandling
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 878711, RefRangeEnd = 878713, XrefRangeStart = 878710, XrefRangeEnd = 878711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_TypeNameHandling_Public_get_TypeNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700004F RID: 79
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005C64 File Offset: 0x00003E64
		public unsafe int Order
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878713, XrefRangeEnd = 878716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_set_Order_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005CB8 File Offset: 0x00003EB8
		public unsafe Required Required
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 878717, RefRangeEnd = 878719, XrefRangeStart = 878716, XrefRangeEnd = 878717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_Required_Public_get_Required_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00005D08 File Offset: 0x00003F08
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00005D54 File Offset: 0x00003F54
		public unsafe string PropertyName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005DB0 File Offset: 0x00003FB0
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonPropertyAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005DFC File Offset: 0x00003FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878719, XrefRangeEnd = 878721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonPropertyAttribute(string propertyName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005E60 File Offset: 0x00004060
		// Note: this type is marked as 'beforefieldinit'.
		static JsonPropertyAttribute()
		{
			Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonPropertyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr);
			JsonPropertyAttribute.NativeFieldInfoPtr__nullValueHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_nullValueHandling");
			JsonPropertyAttribute.NativeFieldInfoPtr__defaultValueHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_defaultValueHandling");
			JsonPropertyAttribute.NativeFieldInfoPtr__referenceLoopHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_referenceLoopHandling");
			JsonPropertyAttribute.NativeFieldInfoPtr__objectCreationHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_objectCreationHandling");
			JsonPropertyAttribute.NativeFieldInfoPtr__typeNameHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_typeNameHandling");
			JsonPropertyAttribute.NativeFieldInfoPtr__isReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_isReference");
			JsonPropertyAttribute.NativeFieldInfoPtr__order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_order");
			JsonPropertyAttribute.NativeFieldInfoPtr__required = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_required");
			JsonPropertyAttribute.NativeFieldInfoPtr__itemIsReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_itemIsReference");
			JsonPropertyAttribute.NativeFieldInfoPtr__itemReferenceLoopHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_itemReferenceLoopHandling");
			JsonPropertyAttribute.NativeFieldInfoPtr__itemTypeNameHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "_itemTypeNameHandling");
			JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "<ItemConverterType>k__BackingField");
			JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "<ItemConverterParameters>k__BackingField");
			JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "<NamingStrategyType>k__BackingField");
			JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "<NamingStrategyParameters>k__BackingField");
			JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, "<PropertyName>k__BackingField");
			JsonPropertyAttribute.NativeMethodInfoPtr_get_ItemConverterType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663376);
			JsonPropertyAttribute.NativeMethodInfoPtr_get_ItemConverterParameters_Public_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663377);
			JsonPropertyAttribute.NativeMethodInfoPtr_get_NamingStrategyType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663378);
			JsonPropertyAttribute.NativeMethodInfoPtr_get_NamingStrategyParameters_Public_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663379);
			JsonPropertyAttribute.NativeMethodInfoPtr_get_NullValueHandling_Public_get_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663380);
			JsonPropertyAttribute.NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_DefaultValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663381);
			JsonPropertyAttribute.NativeMethodInfoPtr_set_DefaultValueHandling_Public_set_Void_DefaultValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663382);
			JsonPropertyAttribute.NativeMethodInfoPtr_get_TypeNameHandling_Public_get_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663383);
			JsonPropertyAttribute.NativeMethodInfoPtr_set_Order_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663384);
			JsonPropertyAttribute.NativeMethodInfoPtr_get_Required_Public_get_Required_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663385);
			JsonPropertyAttribute.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663386);
			JsonPropertyAttribute.NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663387);
			JsonPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663388);
			JsonPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyAttribute>.NativeClassPtr, 100663389);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000020D4 File Offset: 0x000002D4
		public JsonPropertyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000060E8 File Offset: 0x000042E8
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000611C File Offset: 0x0000431C
		public unsafe Nullable<NullValueHandling> _nullValueHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__nullValueHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<NullValueHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__nullValueHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006144 File Offset: 0x00004344
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00006178 File Offset: 0x00004378
		public unsafe Nullable<DefaultValueHandling> _defaultValueHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__defaultValueHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<DefaultValueHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__defaultValueHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000061A0 File Offset: 0x000043A0
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000061D4 File Offset: 0x000043D4
		public unsafe Nullable<ReferenceLoopHandling> _referenceLoopHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__referenceLoopHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<ReferenceLoopHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__referenceLoopHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000061FC File Offset: 0x000043FC
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00006230 File Offset: 0x00004430
		public unsafe Nullable<ObjectCreationHandling> _objectCreationHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__objectCreationHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<ObjectCreationHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__objectCreationHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006258 File Offset: 0x00004458
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000628C File Offset: 0x0000448C
		public unsafe Nullable<TypeNameHandling> _typeNameHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__typeNameHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<TypeNameHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__typeNameHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000062B4 File Offset: 0x000044B4
		// (set) Token: 0x060000EC RID: 236 RVA: 0x000062E8 File Offset: 0x000044E8
		public unsafe Nullable<bool> _isReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__isReference);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__isReference), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006310 File Offset: 0x00004510
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00006344 File Offset: 0x00004544
		public unsafe Nullable<int> _order
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__order);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__order), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0000636C File Offset: 0x0000456C
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000063A0 File Offset: 0x000045A0
		public unsafe Nullable<Required> _required
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__required);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Required>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__required), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000063C8 File Offset: 0x000045C8
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000063FC File Offset: 0x000045FC
		public unsafe Nullable<bool> _itemIsReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__itemIsReference);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__itemIsReference), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006424 File Offset: 0x00004624
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00006458 File Offset: 0x00004658
		public unsafe Nullable<ReferenceLoopHandling> _itemReferenceLoopHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__itemReferenceLoopHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<ReferenceLoopHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__itemReferenceLoopHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00006480 File Offset: 0x00004680
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000064B4 File Offset: 0x000046B4
		public unsafe Nullable<TypeNameHandling> _itemTypeNameHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__itemTypeNameHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<TypeNameHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr__itemTypeNameHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000064DC File Offset: 0x000046DC
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00006510 File Offset: 0x00004710
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006538 File Offset: 0x00004738
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000656C File Offset: 0x0000476C
		public unsafe Il2CppReferenceArray<Object> field_Private_Il2CppReferenceArray_1_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00006594 File Offset: 0x00004794
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000065C8 File Offset: 0x000047C8
		public unsafe Type field_Private_Type_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000065F0 File Offset: 0x000047F0
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00006624 File Offset: 0x00004824
		public unsafe Il2CppReferenceArray<Object> field_Private_Il2CppReferenceArray_1_Object_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000664C File Offset: 0x0000484C
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00006675 File Offset: 0x00004875
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr__nullValueHandling;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr__defaultValueHandling;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeFieldInfoPtr__referenceLoopHandling;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeFieldInfoPtr__objectCreationHandling;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr__typeNameHandling;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr__isReference;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeFieldInfoPtr__order;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeFieldInfoPtr__required;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeFieldInfoPtr__itemIsReference;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr__itemReferenceLoopHandling;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr__itemTypeNameHandling;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_1;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_1;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemConverterType_Public_get_Type_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemConverterParameters_Public_get_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_get_NamingStrategyType_Public_get_Type_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_get_NamingStrategyParameters_Public_get_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_get_NullValueHandling_Public_get_NullValueHandling_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_DefaultValueHandling_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValueHandling_Public_set_Void_DefaultValueHandling_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeNameHandling_Public_get_TypeNameHandling_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_set_Order_Public_set_Void_Int32_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_get_Required_Public_get_Required_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyName_Public_get_String_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
