using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000E2 RID: 226
	public class JsonObjectContract : JsonContainerContract
	{
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00038084 File Offset: 0x00036284
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x000380D4 File Offset: 0x000362D4
		public unsafe MemberSerialization MemberSerialization
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_MemberSerialization_Public_get_MemberSerialization_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_MemberSerialization_Public_set_Void_MemberSerialization_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x00038128 File Offset: 0x00036328
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x00038174 File Offset: 0x00036374
		public unsafe Nullable<MissingMemberHandling> MissingMemberHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_MissingMemberHandling_Public_get_Nullable_1_MissingMemberHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<MissingMemberHandling>(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_MissingMemberHandling_Public_set_Void_Nullable_1_MissingMemberHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x000381D4 File Offset: 0x000363D4
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x00038220 File Offset: 0x00036420
		public unsafe Nullable<Required> ItemRequired
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_ItemRequired_Public_get_Nullable_1_Required_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<Required>(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_ItemRequired_Public_set_Void_Nullable_1_Required_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00038280 File Offset: 0x00036480
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x000382CC File Offset: 0x000364CC
		public unsafe Nullable<NullValueHandling> ItemNullValueHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_ItemNullValueHandling_Public_get_Nullable_1_NullValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<NullValueHandling>(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_ItemNullValueHandling_Public_set_Void_Nullable_1_NullValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x0003832C File Offset: 0x0003652C
		public unsafe JsonPropertyCollection Properties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_Properties_Public_get_JsonPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00038384 File Offset: 0x00036584
		public unsafe JsonPropertyCollection CreatorParameters
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 890697, RefRangeEnd = 890709, XrefRangeStart = 890692, XrefRangeEnd = 890697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_CreatorParameters_Public_get_JsonPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x000383DC File Offset: 0x000365DC
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x00038434 File Offset: 0x00036634
		public unsafe ObjectConstructor<Object> OverrideCreator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00038490 File Offset: 0x00036690
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x000384E8 File Offset: 0x000366E8
		public unsafe ObjectConstructor<Object> ParameterizedCreator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_ParameterizedCreator_Internal_set_Void_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00038544 File Offset: 0x00036744
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x0003859C File Offset: 0x0003679C
		public unsafe ExtensionDataSetter ExtensionDataSetter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_ExtensionDataSetter_Public_get_ExtensionDataSetter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExtensionDataSetter>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_ExtensionDataSetter_Public_set_Void_ExtensionDataSetter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x000385F8 File Offset: 0x000367F8
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x00038650 File Offset: 0x00036850
		public unsafe ExtensionDataGetter ExtensionDataGetter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_ExtensionDataGetter_Public_get_ExtensionDataGetter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExtensionDataGetter>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_ExtensionDataGetter_Public_set_Void_ExtensionDataGetter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002DB RID: 731
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x000386AC File Offset: 0x000368AC
		public unsafe Type ExtensionDataValueType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 890720, RefRangeEnd = 890721, XrefRangeStart = 890709, XrefRangeEnd = 890720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_ExtensionDataValueType_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00038708 File Offset: 0x00036908
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00038760 File Offset: 0x00036960
		public unsafe Func<string, string> ExtensionDataNameResolver
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_ExtensionDataNameResolver_Public_get_Func_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_set_ExtensionDataNameResolver_Public_set_Void_Func_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000387BC File Offset: 0x000369BC
		public unsafe bool HasRequiredOrDefaultValueProperties
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 890759, RefRangeEnd = 890761, XrefRangeStart = 890721, XrefRangeEnd = 890759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_get_HasRequiredOrDefaultValueProperties_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0003880C File Offset: 0x00036A0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890768, RefRangeEnd = 890769, XrefRangeStart = 890761, XrefRangeEnd = 890768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonObjectContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00038870 File Offset: 0x00036A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890769, XrefRangeEnd = 890788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetUninitializedObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectContract.NativeMethodInfoPtr_GetUninitializedObject_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x000388C8 File Offset: 0x00036AC8
		// Note: this type is marked as 'beforefieldinit'.
		static JsonObjectContract()
		{
			Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonObjectContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr);
			JsonObjectContract.NativeFieldInfoPtr_field_Private_MemberSerialization_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "<MemberSerialization>k__BackingField");
			JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_MissingMemberHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "<MissingMemberHandling>k__BackingField");
			JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_Required_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "<ItemRequired>k__BackingField");
			JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_NullValueHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "<ItemNullValueHandling>k__BackingField");
			JsonObjectContract.NativeFieldInfoPtr_field_Private_JsonPropertyCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "<Properties>k__BackingField");
			JsonObjectContract.NativeFieldInfoPtr_field_Private_ExtensionDataSetter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "<ExtensionDataSetter>k__BackingField");
			JsonObjectContract.NativeFieldInfoPtr_field_Private_ExtensionDataGetter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "<ExtensionDataGetter>k__BackingField");
			JsonObjectContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "<ExtensionDataNameResolver>k__BackingField");
			JsonObjectContract.NativeFieldInfoPtr_ExtensionDataIsJToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "ExtensionDataIsJToken");
			JsonObjectContract.NativeFieldInfoPtr__hasRequiredOrDefaultValueProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "_hasRequiredOrDefaultValueProperties");
			JsonObjectContract.NativeFieldInfoPtr__overrideCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "_overrideCreator");
			JsonObjectContract.NativeFieldInfoPtr__parameterizedCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "_parameterizedCreator");
			JsonObjectContract.NativeFieldInfoPtr__creatorParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "_creatorParameters");
			JsonObjectContract.NativeFieldInfoPtr__extensionDataValueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, "_extensionDataValueType");
			JsonObjectContract.NativeMethodInfoPtr_get_MemberSerialization_Public_get_MemberSerialization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664567);
			JsonObjectContract.NativeMethodInfoPtr_set_MemberSerialization_Public_set_Void_MemberSerialization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664568);
			JsonObjectContract.NativeMethodInfoPtr_get_MissingMemberHandling_Public_get_Nullable_1_MissingMemberHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664569);
			JsonObjectContract.NativeMethodInfoPtr_set_MissingMemberHandling_Public_set_Void_Nullable_1_MissingMemberHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664570);
			JsonObjectContract.NativeMethodInfoPtr_get_ItemRequired_Public_get_Nullable_1_Required_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664571);
			JsonObjectContract.NativeMethodInfoPtr_set_ItemRequired_Public_set_Void_Nullable_1_Required_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664572);
			JsonObjectContract.NativeMethodInfoPtr_get_ItemNullValueHandling_Public_get_Nullable_1_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664573);
			JsonObjectContract.NativeMethodInfoPtr_set_ItemNullValueHandling_Public_set_Void_Nullable_1_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664574);
			JsonObjectContract.NativeMethodInfoPtr_get_Properties_Public_get_JsonPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664575);
			JsonObjectContract.NativeMethodInfoPtr_get_CreatorParameters_Public_get_JsonPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664576);
			JsonObjectContract.NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664577);
			JsonObjectContract.NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664578);
			JsonObjectContract.NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664579);
			JsonObjectContract.NativeMethodInfoPtr_set_ParameterizedCreator_Internal_set_Void_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664580);
			JsonObjectContract.NativeMethodInfoPtr_get_ExtensionDataSetter_Public_get_ExtensionDataSetter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664581);
			JsonObjectContract.NativeMethodInfoPtr_set_ExtensionDataSetter_Public_set_Void_ExtensionDataSetter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664582);
			JsonObjectContract.NativeMethodInfoPtr_get_ExtensionDataGetter_Public_get_ExtensionDataGetter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664583);
			JsonObjectContract.NativeMethodInfoPtr_set_ExtensionDataGetter_Public_set_Void_ExtensionDataGetter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664584);
			JsonObjectContract.NativeMethodInfoPtr_set_ExtensionDataValueType_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664585);
			JsonObjectContract.NativeMethodInfoPtr_get_ExtensionDataNameResolver_Public_get_Func_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664586);
			JsonObjectContract.NativeMethodInfoPtr_set_ExtensionDataNameResolver_Public_set_Void_Func_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664587);
			JsonObjectContract.NativeMethodInfoPtr_get_HasRequiredOrDefaultValueProperties_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664588);
			JsonObjectContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664589);
			JsonObjectContract.NativeMethodInfoPtr_GetUninitializedObject_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectContract>.NativeClassPtr, 100664590);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00033B4C File Offset: 0x00031D4C
		public JsonObjectContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00038BF0 File Offset: 0x00036DF0
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x00038C18 File Offset: 0x00036E18
		public unsafe MemberSerialization field_Private_MemberSerialization_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_MemberSerialization_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_MemberSerialization_0)) = value;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00038C3C File Offset: 0x00036E3C
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x00038C6E File Offset: 0x00036E6E
		public Nullable<MissingMemberHandling> field_Private_Nullable_1_MissingMemberHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_MissingMemberHandling_0);
				return new Nullable<MissingMemberHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.MissingMemberHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_MissingMemberHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.MissingMemberHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x00038CA4 File Offset: 0x00036EA4
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x00038CD6 File Offset: 0x00036ED6
		public Nullable<Required> field_Private_Nullable_1_Required_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_Required_0);
				return new Nullable<Required>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Required>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_Required_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Required>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00038D0C File Offset: 0x00036F0C
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x00038D3E File Offset: 0x00036F3E
		public Nullable<NullValueHandling> field_Private_Nullable_1_NullValueHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_NullValueHandling_0);
				return new Nullable<NullValueHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<NullValueHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_Nullable_1_NullValueHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<NullValueHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00038D74 File Offset: 0x00036F74
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x00038DA8 File Offset: 0x00036FA8
		public unsafe JsonPropertyCollection field_Private_JsonPropertyCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_JsonPropertyCollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonPropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_JsonPropertyCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00038DD0 File Offset: 0x00036FD0
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x00038E04 File Offset: 0x00037004
		public unsafe ExtensionDataSetter field_Private_ExtensionDataSetter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_ExtensionDataSetter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExtensionDataSetter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_ExtensionDataSetter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00038E2C File Offset: 0x0003702C
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x00038E60 File Offset: 0x00037060
		public unsafe ExtensionDataGetter field_Private_ExtensionDataGetter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_ExtensionDataGetter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExtensionDataGetter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_ExtensionDataGetter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00038E88 File Offset: 0x00037088
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x00038EBC File Offset: 0x000370BC
		public unsafe Func<string, string> field_Private_Func_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00038EE4 File Offset: 0x000370E4
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x00038F0C File Offset: 0x0003710C
		public unsafe bool ExtensionDataIsJToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_ExtensionDataIsJToken);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr_ExtensionDataIsJToken)) = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x00038F30 File Offset: 0x00037130
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x00038F62 File Offset: 0x00037162
		public Nullable<bool> _hasRequiredOrDefaultValueProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__hasRequiredOrDefaultValueProperties);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__hasRequiredOrDefaultValueProperties), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00038F98 File Offset: 0x00037198
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00038FCC File Offset: 0x000371CC
		public unsafe ObjectConstructor<Object> _overrideCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__overrideCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__overrideCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00038FF4 File Offset: 0x000371F4
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x00039028 File Offset: 0x00037228
		public unsafe ObjectConstructor<Object> _parameterizedCreator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__parameterizedCreator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__parameterizedCreator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00039050 File Offset: 0x00037250
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x00039084 File Offset: 0x00037284
		public unsafe JsonPropertyCollection _creatorParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__creatorParameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonPropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__creatorParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000390AC File Offset: 0x000372AC
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x000390E0 File Offset: 0x000372E0
		public unsafe Type _extensionDataValueType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__extensionDataValueType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectContract.NativeFieldInfoPtr__extensionDataValueType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MemberSerialization_0;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_MissingMemberHandling_0;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Required_0;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_NullValueHandling_0;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonPropertyCollection_0;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExtensionDataSetter_0;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExtensionDataGetter_0;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_String_String_0;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeFieldInfoPtr_ExtensionDataIsJToken;

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeFieldInfoPtr__hasRequiredOrDefaultValueProperties;

		// Token: 0x040007D2 RID: 2002
		private static readonly IntPtr NativeFieldInfoPtr__overrideCreator;

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeFieldInfoPtr__parameterizedCreator;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeFieldInfoPtr__creatorParameters;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeFieldInfoPtr__extensionDataValueType;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberSerialization_Public_get_MemberSerialization_0;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeMethodInfoPtr_set_MemberSerialization_Public_set_Void_MemberSerialization_0;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeMethodInfoPtr_get_MissingMemberHandling_Public_get_Nullable_1_MissingMemberHandling_0;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeMethodInfoPtr_set_MissingMemberHandling_Public_set_Void_Nullable_1_MissingMemberHandling_0;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemRequired_Public_get_Nullable_1_Required_0;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemRequired_Public_set_Void_Nullable_1_Required_0;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemNullValueHandling_Public_get_Nullable_1_NullValueHandling_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemNullValueHandling_Public_set_Void_Nullable_1_NullValueHandling_0;

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_get_JsonPropertyCollection_0;

		// Token: 0x040007DF RID: 2015
		private static readonly IntPtr NativeMethodInfoPtr_get_CreatorParameters_Public_get_JsonPropertyCollection_0;

		// Token: 0x040007E0 RID: 2016
		private static readonly IntPtr NativeMethodInfoPtr_get_OverrideCreator_Public_get_ObjectConstructor_1_Object_0;

		// Token: 0x040007E1 RID: 2017
		private static readonly IntPtr NativeMethodInfoPtr_set_OverrideCreator_Public_set_Void_ObjectConstructor_1_Object_0;

		// Token: 0x040007E2 RID: 2018
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterizedCreator_Internal_get_ObjectConstructor_1_Object_0;

		// Token: 0x040007E3 RID: 2019
		private static readonly IntPtr NativeMethodInfoPtr_set_ParameterizedCreator_Internal_set_Void_ObjectConstructor_1_Object_0;

		// Token: 0x040007E4 RID: 2020
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtensionDataSetter_Public_get_ExtensionDataSetter_0;

		// Token: 0x040007E5 RID: 2021
		private static readonly IntPtr NativeMethodInfoPtr_set_ExtensionDataSetter_Public_set_Void_ExtensionDataSetter_0;

		// Token: 0x040007E6 RID: 2022
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtensionDataGetter_Public_get_ExtensionDataGetter_0;

		// Token: 0x040007E7 RID: 2023
		private static readonly IntPtr NativeMethodInfoPtr_set_ExtensionDataGetter_Public_set_Void_ExtensionDataGetter_0;

		// Token: 0x040007E8 RID: 2024
		private static readonly IntPtr NativeMethodInfoPtr_set_ExtensionDataValueType_Public_set_Void_Type_0;

		// Token: 0x040007E9 RID: 2025
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtensionDataNameResolver_Public_get_Func_2_String_String_0;

		// Token: 0x040007EA RID: 2026
		private static readonly IntPtr NativeMethodInfoPtr_set_ExtensionDataNameResolver_Public_set_Void_Func_2_String_String_0;

		// Token: 0x040007EB RID: 2027
		private static readonly IntPtr NativeMethodInfoPtr_get_HasRequiredOrDefaultValueProperties_Internal_get_Boolean_0;

		// Token: 0x040007EC RID: 2028
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x040007ED RID: 2029
		private static readonly IntPtr NativeMethodInfoPtr_GetUninitializedObject_Internal_Object_0;
	}
}
