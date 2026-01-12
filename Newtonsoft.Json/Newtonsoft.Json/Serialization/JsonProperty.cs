using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000E4 RID: 228
	public class JsonProperty : Object
	{
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x00039330 File Offset: 0x00037530
		// (set) Token: 0x06000A89 RID: 2697 RVA: 0x00039388 File Offset: 0x00037588
		public unsafe JsonContract PropertyContract
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_PropertyContract_Internal_get_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_PropertyContract_Internal_set_Void_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x000393E4 File Offset: 0x000375E4
		// (set) Token: 0x06000A8B RID: 2699 RVA: 0x00039430 File Offset: 0x00037630
		public unsafe string PropertyName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 890808, RefRangeEnd = 890814, XrefRangeStart = 890802, XrefRangeEnd = 890808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x0003948C File Offset: 0x0003768C
		// (set) Token: 0x06000A8D RID: 2701 RVA: 0x000394E4 File Offset: 0x000376E4
		public unsafe Type DeclaringType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_DeclaringType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_DeclaringType_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00039540 File Offset: 0x00037740
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x0003958C File Offset: 0x0003778C
		public unsafe Nullable<int> Order
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_Order_Public_get_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_Order_Public_set_Void_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x000395EC File Offset: 0x000377EC
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x00039638 File Offset: 0x00037838
		public unsafe string UnderlyingName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_UnderlyingName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_UnderlyingName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00039694 File Offset: 0x00037894
		// (set) Token: 0x06000A93 RID: 2707 RVA: 0x000396EC File Offset: 0x000378EC
		public unsafe IValueProvider ValueProvider
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ValueProvider_Public_get_IValueProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IValueProvider>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ValueProvider_Public_set_Void_IValueProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000307 RID: 775
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x00039748 File Offset: 0x00037948
		public unsafe IAttributeProvider AttributeProvider
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_AttributeProvider_Public_set_Void_IAttributeProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x000397A4 File Offset: 0x000379A4
		// (set) Token: 0x06000A96 RID: 2710 RVA: 0x000397FC File Offset: 0x000379FC
		public unsafe Type PropertyType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_PropertyType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 890819, RefRangeEnd = 890822, XrefRangeStart = 890814, XrefRangeEnd = 890819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_PropertyType_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x00039858 File Offset: 0x00037A58
		// (set) Token: 0x06000A98 RID: 2712 RVA: 0x000398B0 File Offset: 0x00037AB0
		public unsafe JsonConverter Converter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_Converter_Public_get_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_Converter_Public_set_Void_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x0003990C File Offset: 0x00037B0C
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x0003995C File Offset: 0x00037B5C
		public unsafe bool Ignored
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_Ignored_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_Ignored_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x000399B0 File Offset: 0x00037BB0
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x00039A00 File Offset: 0x00037C00
		public unsafe bool Readable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_Readable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_Readable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x00039A54 File Offset: 0x00037C54
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00039AA4 File Offset: 0x00037CA4
		public unsafe bool Writable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_Writable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_Writable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00039AF8 File Offset: 0x00037CF8
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00039B48 File Offset: 0x00037D48
		public unsafe bool HasMemberAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_HasMemberAttribute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_HasMemberAttribute_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00039B9C File Offset: 0x00037D9C
		// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x00039BF4 File Offset: 0x00037DF4
		public unsafe Object DefaultValue
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 890822, RefRangeEnd = 890824, XrefRangeStart = 890822, XrefRangeEnd = 890822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_DefaultValue_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 890825, RefRangeEnd = 890827, XrefRangeStart = 890824, XrefRangeEnd = 890825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_DefaultValue_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00039C50 File Offset: 0x00037E50
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 890836, RefRangeEnd = 890842, XrefRangeStart = 890827, XrefRangeEnd = 890836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetResolvedDefaultValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_GetResolvedDefaultValue_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00039CA8 File Offset: 0x00037EA8
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x00039CF8 File Offset: 0x00037EF8
		public unsafe Required Required
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 890843, RefRangeEnd = 890849, XrefRangeStart = 890842, XrefRangeEnd = 890843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_Required_Public_get_Required_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 890852, RefRangeEnd = 890853, XrefRangeStart = 890849, XrefRangeEnd = 890852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_Required_Public_set_Void_Required_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00039D4C File Offset: 0x00037F4C
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x00039D98 File Offset: 0x00037F98
		public unsafe Nullable<bool> IsReference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_IsReference_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_IsReference_Public_set_Void_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00039DF8 File Offset: 0x00037FF8
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x00039E44 File Offset: 0x00038044
		public unsafe Nullable<NullValueHandling> NullValueHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_NullValueHandling_Public_get_Nullable_1_NullValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_NullValueHandling_Public_set_Void_Nullable_1_NullValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00039EA4 File Offset: 0x000380A4
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x00039EF0 File Offset: 0x000380F0
		public unsafe Nullable<DefaultValueHandling> DefaultValueHandling
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_Nullable_1_DefaultValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DefaultValueHandling>(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_DefaultValueHandling_Public_set_Void_Nullable_1_DefaultValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00039F50 File Offset: 0x00038150
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x00039F9C File Offset: 0x0003819C
		public unsafe Nullable<ReferenceLoopHandling> ReferenceLoopHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x00039FFC File Offset: 0x000381FC
		// (set) Token: 0x06000AAF RID: 2735 RVA: 0x0003A048 File Offset: 0x00038248
		public unsafe Nullable<ObjectCreationHandling> ObjectCreationHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ObjectCreationHandling_Public_get_Nullable_1_ObjectCreationHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<ObjectCreationHandling>(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ObjectCreationHandling_Public_set_Void_Nullable_1_ObjectCreationHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0003A0A8 File Offset: 0x000382A8
		// (set) Token: 0x06000AB1 RID: 2737 RVA: 0x0003A0F4 File Offset: 0x000382F4
		public unsafe Nullable<TypeNameHandling> TypeNameHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_TypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_TypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x0003A154 File Offset: 0x00038354
		// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x0003A1AC File Offset: 0x000383AC
		public unsafe Predicate<Object> ShouldSerialize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ShouldSerialize_Public_get_Predicate_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ShouldSerialize_Public_set_Void_Predicate_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x0003A208 File Offset: 0x00038408
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x0003A260 File Offset: 0x00038460
		public unsafe Predicate<Object> ShouldDeserialize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ShouldDeserialize_Public_get_Predicate_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ShouldDeserialize_Public_set_Void_Predicate_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0003A2BC File Offset: 0x000384BC
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x0003A314 File Offset: 0x00038514
		public unsafe Predicate<Object> GetIsSpecified
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_GetIsSpecified_Public_get_Predicate_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_GetIsSpecified_Public_set_Void_Predicate_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x0003A370 File Offset: 0x00038570
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x0003A3C8 File Offset: 0x000385C8
		public unsafe Action<Object, Object> SetIsSpecified
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_SetIsSpecified_Public_get_Action_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<Object, Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_SetIsSpecified_Public_set_Void_Action_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0003A424 File Offset: 0x00038624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890853, XrefRangeEnd = 890855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonProperty.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x0003A47C File Offset: 0x0003867C
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x0003A4D4 File Offset: 0x000386D4
		public unsafe JsonConverter ItemConverter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ItemConverter_Public_get_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ItemConverter_Public_set_Void_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x0003A530 File Offset: 0x00038730
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x0003A57C File Offset: 0x0003877C
		public unsafe Nullable<bool> ItemIsReference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ItemIsReference_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ItemIsReference_Public_set_Void_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x0003A5DC File Offset: 0x000387DC
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x0003A628 File Offset: 0x00038828
		public unsafe Nullable<TypeNameHandling> ItemTypeNameHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ItemTypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ItemTypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0003A688 File Offset: 0x00038888
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x0003A6D4 File Offset: 0x000388D4
		public unsafe Nullable<ReferenceLoopHandling> ItemReferenceLoopHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_get_ItemReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_set_ItemReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0003A734 File Offset: 0x00038934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890855, XrefRangeEnd = 890856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WritePropertyName(JsonWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr_WritePropertyName_Internal_Void_JsonWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0003A790 File Offset: 0x00038990
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonProperty()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProperty.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0003A7DC File Offset: 0x000389DC
		// Note: this type is marked as 'beforefieldinit'.
		static JsonProperty()
		{
			Il2CppClassPointerStore<JsonProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr);
			JsonProperty.NativeFieldInfoPtr__required = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "_required");
			JsonProperty.NativeFieldInfoPtr__hasExplicitDefaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "_hasExplicitDefaultValue");
			JsonProperty.NativeFieldInfoPtr__defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "_defaultValue");
			JsonProperty.NativeFieldInfoPtr__hasGeneratedDefaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "_hasGeneratedDefaultValue");
			JsonProperty.NativeFieldInfoPtr__propertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "_propertyName");
			JsonProperty.NativeFieldInfoPtr__skipPropertyNameEscape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "_skipPropertyNameEscape");
			JsonProperty.NativeFieldInfoPtr__propertyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "_propertyType");
			JsonProperty.NativeFieldInfoPtr_field_Private_JsonContract_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<PropertyContract>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<DeclaringType>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<Order>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<UnderlyingName>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_IValueProvider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ValueProvider>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_IAttributeProvider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<AttributeProvider>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_JsonConverter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<Converter>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<Ignored>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<Readable>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<Writable>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<HasMemberAttribute>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<IsReference>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_NullValueHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<NullValueHandling>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_DefaultValueHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<DefaultValueHandling>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ReferenceLoopHandling>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ObjectCreationHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ObjectCreationHandling>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<TypeNameHandling>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ShouldSerialize>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ShouldDeserialize>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<GetIsSpecified>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Action_2_Object_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<SetIsSpecified>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_JsonConverter_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ItemConverter>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ItemIsReference>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ItemTypeNameHandling>k__BackingField");
			JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, "<ItemReferenceLoopHandling>k__BackingField");
			JsonProperty.NativeMethodInfoPtr_get_PropertyContract_Internal_get_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664595);
			JsonProperty.NativeMethodInfoPtr_set_PropertyContract_Internal_set_Void_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664596);
			JsonProperty.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664597);
			JsonProperty.NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664598);
			JsonProperty.NativeMethodInfoPtr_get_DeclaringType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664599);
			JsonProperty.NativeMethodInfoPtr_set_DeclaringType_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664600);
			JsonProperty.NativeMethodInfoPtr_get_Order_Public_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664601);
			JsonProperty.NativeMethodInfoPtr_set_Order_Public_set_Void_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664602);
			JsonProperty.NativeMethodInfoPtr_get_UnderlyingName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664603);
			JsonProperty.NativeMethodInfoPtr_set_UnderlyingName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664604);
			JsonProperty.NativeMethodInfoPtr_get_ValueProvider_Public_get_IValueProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664605);
			JsonProperty.NativeMethodInfoPtr_set_ValueProvider_Public_set_Void_IValueProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664606);
			JsonProperty.NativeMethodInfoPtr_set_AttributeProvider_Public_set_Void_IAttributeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664607);
			JsonProperty.NativeMethodInfoPtr_get_PropertyType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664608);
			JsonProperty.NativeMethodInfoPtr_set_PropertyType_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664609);
			JsonProperty.NativeMethodInfoPtr_get_Converter_Public_get_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664610);
			JsonProperty.NativeMethodInfoPtr_set_Converter_Public_set_Void_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664611);
			JsonProperty.NativeMethodInfoPtr_get_Ignored_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664612);
			JsonProperty.NativeMethodInfoPtr_set_Ignored_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664613);
			JsonProperty.NativeMethodInfoPtr_get_Readable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664614);
			JsonProperty.NativeMethodInfoPtr_set_Readable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664615);
			JsonProperty.NativeMethodInfoPtr_get_Writable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664616);
			JsonProperty.NativeMethodInfoPtr_set_Writable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664617);
			JsonProperty.NativeMethodInfoPtr_get_HasMemberAttribute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664618);
			JsonProperty.NativeMethodInfoPtr_set_HasMemberAttribute_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664619);
			JsonProperty.NativeMethodInfoPtr_get_DefaultValue_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664620);
			JsonProperty.NativeMethodInfoPtr_set_DefaultValue_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664621);
			JsonProperty.NativeMethodInfoPtr_GetResolvedDefaultValue_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664622);
			JsonProperty.NativeMethodInfoPtr_get_Required_Public_get_Required_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664623);
			JsonProperty.NativeMethodInfoPtr_set_Required_Public_set_Void_Required_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664624);
			JsonProperty.NativeMethodInfoPtr_get_IsReference_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664625);
			JsonProperty.NativeMethodInfoPtr_set_IsReference_Public_set_Void_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664626);
			JsonProperty.NativeMethodInfoPtr_get_NullValueHandling_Public_get_Nullable_1_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664627);
			JsonProperty.NativeMethodInfoPtr_set_NullValueHandling_Public_set_Void_Nullable_1_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664628);
			JsonProperty.NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_Nullable_1_DefaultValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664629);
			JsonProperty.NativeMethodInfoPtr_set_DefaultValueHandling_Public_set_Void_Nullable_1_DefaultValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664630);
			JsonProperty.NativeMethodInfoPtr_get_ReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664631);
			JsonProperty.NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664632);
			JsonProperty.NativeMethodInfoPtr_get_ObjectCreationHandling_Public_get_Nullable_1_ObjectCreationHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664633);
			JsonProperty.NativeMethodInfoPtr_set_ObjectCreationHandling_Public_set_Void_Nullable_1_ObjectCreationHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664634);
			JsonProperty.NativeMethodInfoPtr_get_TypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664635);
			JsonProperty.NativeMethodInfoPtr_set_TypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664636);
			JsonProperty.NativeMethodInfoPtr_get_ShouldSerialize_Public_get_Predicate_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664637);
			JsonProperty.NativeMethodInfoPtr_set_ShouldSerialize_Public_set_Void_Predicate_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664638);
			JsonProperty.NativeMethodInfoPtr_get_ShouldDeserialize_Public_get_Predicate_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664639);
			JsonProperty.NativeMethodInfoPtr_set_ShouldDeserialize_Public_set_Void_Predicate_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664640);
			JsonProperty.NativeMethodInfoPtr_get_GetIsSpecified_Public_get_Predicate_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664641);
			JsonProperty.NativeMethodInfoPtr_set_GetIsSpecified_Public_set_Void_Predicate_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664642);
			JsonProperty.NativeMethodInfoPtr_get_SetIsSpecified_Public_get_Action_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664643);
			JsonProperty.NativeMethodInfoPtr_set_SetIsSpecified_Public_set_Void_Action_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664644);
			JsonProperty.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664645);
			JsonProperty.NativeMethodInfoPtr_get_ItemConverter_Public_get_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664646);
			JsonProperty.NativeMethodInfoPtr_set_ItemConverter_Public_set_Void_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664647);
			JsonProperty.NativeMethodInfoPtr_get_ItemIsReference_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664648);
			JsonProperty.NativeMethodInfoPtr_set_ItemIsReference_Public_set_Void_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664649);
			JsonProperty.NativeMethodInfoPtr_get_ItemTypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664650);
			JsonProperty.NativeMethodInfoPtr_set_ItemTypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664651);
			JsonProperty.NativeMethodInfoPtr_get_ItemReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664652);
			JsonProperty.NativeMethodInfoPtr_set_ItemReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664653);
			JsonProperty.NativeMethodInfoPtr_WritePropertyName_Internal_Void_JsonWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664654);
			JsonProperty.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProperty>.NativeClassPtr, 100664655);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x0003AF50 File Offset: 0x00039150
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x0003AF82 File Offset: 0x00039182
		public Nullable<Required> _required
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__required);
				return new Nullable<Required>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Required>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__required), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Required>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x0003AFB8 File Offset: 0x000391B8
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x0003AFE0 File Offset: 0x000391E0
		public unsafe bool _hasExplicitDefaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__hasExplicitDefaultValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__hasExplicitDefaultValue)) = value;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x0003B004 File Offset: 0x00039204
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x0003B038 File Offset: 0x00039238
		public unsafe Object _defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__defaultValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__defaultValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0003B060 File Offset: 0x00039260
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x0003B088 File Offset: 0x00039288
		public unsafe bool _hasGeneratedDefaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__hasGeneratedDefaultValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__hasGeneratedDefaultValue)) = value;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x0003B0AC File Offset: 0x000392AC
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x0003B0D5 File Offset: 0x000392D5
		public unsafe string _propertyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__propertyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__propertyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0003B0FC File Offset: 0x000392FC
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x0003B124 File Offset: 0x00039324
		public unsafe bool _skipPropertyNameEscape
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__skipPropertyNameEscape);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__skipPropertyNameEscape)) = value;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x0003B148 File Offset: 0x00039348
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x0003B17C File Offset: 0x0003937C
		public unsafe Type _propertyType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__propertyType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr__propertyType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0003B1A4 File Offset: 0x000393A4
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0003B1D8 File Offset: 0x000393D8
		public unsafe JsonContract field_Private_JsonContract_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_JsonContract_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_JsonContract_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x0003B200 File Offset: 0x00039400
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x0003B234 File Offset: 0x00039434
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0003B25C File Offset: 0x0003945C
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x0003B28E File Offset: 0x0003948E
		public Nullable<int> field_Private_Nullable_1_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x0003B2C4 File Offset: 0x000394C4
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x0003B2ED File Offset: 0x000394ED
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0003B314 File Offset: 0x00039514
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x0003B348 File Offset: 0x00039548
		public unsafe IValueProvider field_Private_IValueProvider_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_IValueProvider_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IValueProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_IValueProvider_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x0003B370 File Offset: 0x00039570
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x0003B3A4 File Offset: 0x000395A4
		public unsafe IAttributeProvider field_Private_IAttributeProvider_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_IAttributeProvider_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAttributeProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_IAttributeProvider_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0003B3CC File Offset: 0x000395CC
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x0003B400 File Offset: 0x00039600
		public unsafe JsonConverter field_Private_JsonConverter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_JsonConverter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_JsonConverter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x0003B428 File Offset: 0x00039628
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x0003B450 File Offset: 0x00039650
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x0003B474 File Offset: 0x00039674
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x0003B49C File Offset: 0x0003969C
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x0003B4C0 File Offset: 0x000396C0
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x0003B4E8 File Offset: 0x000396E8
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0003B50C File Offset: 0x0003970C
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x0003B534 File Offset: 0x00039734
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x0003B558 File Offset: 0x00039758
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0003B58A File Offset: 0x0003978A
		public Nullable<bool> field_Private_Nullable_1_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x0003B5C0 File Offset: 0x000397C0
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x0003B5F2 File Offset: 0x000397F2
		public Nullable<NullValueHandling> field_Private_Nullable_1_NullValueHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_NullValueHandling_0);
				return new Nullable<NullValueHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.NullValueHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_NullValueHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.NullValueHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x0003B628 File Offset: 0x00039828
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x0003B65A File Offset: 0x0003985A
		public Nullable<DefaultValueHandling> field_Private_Nullable_1_DefaultValueHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_DefaultValueHandling_0);
				return new Nullable<DefaultValueHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.DefaultValueHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_DefaultValueHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.DefaultValueHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x0003B690 File Offset: 0x00039890
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x0003B6C2 File Offset: 0x000398C2
		public Nullable<ReferenceLoopHandling> field_Private_Nullable_1_ReferenceLoopHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_0);
				return new Nullable<ReferenceLoopHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.ReferenceLoopHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.ReferenceLoopHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x0003B6F8 File Offset: 0x000398F8
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x0003B72A File Offset: 0x0003992A
		public Nullable<ObjectCreationHandling> field_Private_Nullable_1_ObjectCreationHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ObjectCreationHandling_0);
				return new Nullable<ObjectCreationHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.ObjectCreationHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ObjectCreationHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.ObjectCreationHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x0003B760 File Offset: 0x00039960
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x0003B792 File Offset: 0x00039992
		public Nullable<TypeNameHandling> field_Private_Nullable_1_TypeNameHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_0);
				return new Nullable<TypeNameHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.TypeNameHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.TypeNameHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x0003B7C8 File Offset: 0x000399C8
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x0003B7FC File Offset: 0x000399FC
		public unsafe Predicate<Object> field_Private_Predicate_1_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0003B824 File Offset: 0x00039A24
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x0003B858 File Offset: 0x00039A58
		public unsafe Predicate<Object> field_Private_Predicate_1_Object_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x0003B880 File Offset: 0x00039A80
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x0003B8B4 File Offset: 0x00039AB4
		public unsafe Predicate<Object> field_Private_Predicate_1_Object_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Predicate_1_Object_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x0003B8DC File Offset: 0x00039ADC
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x0003B910 File Offset: 0x00039B10
		public unsafe Action<Object, Object> field_Private_Action_2_Object_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Action_2_Object_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Action_2_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0003B938 File Offset: 0x00039B38
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x0003B96C File Offset: 0x00039B6C
		public unsafe JsonConverter field_Private_JsonConverter_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_JsonConverter_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_JsonConverter_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0003B994 File Offset: 0x00039B94
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x0003B9C6 File Offset: 0x00039BC6
		public Nullable<bool> field_Private_Nullable_1_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_1);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x0003B9FC File Offset: 0x00039BFC
		// (set) Token: 0x06000B04 RID: 2820 RVA: 0x0003BA2E File Offset: 0x00039C2E
		public Nullable<TypeNameHandling> field_Private_Nullable_1_TypeNameHandling_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_1);
				return new Nullable<TypeNameHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.TypeNameHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.TypeNameHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x0003BA64 File Offset: 0x00039C64
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x0003BA96 File Offset: 0x00039C96
		public Nullable<ReferenceLoopHandling> field_Private_Nullable_1_ReferenceLoopHandling_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_1);
				return new Nullable<ReferenceLoopHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.ReferenceLoopHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonProperty.NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Newtonsoft.Json.ReferenceLoopHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeFieldInfoPtr__required;

		// Token: 0x040007F4 RID: 2036
		private static readonly IntPtr NativeFieldInfoPtr__hasExplicitDefaultValue;

		// Token: 0x040007F5 RID: 2037
		private static readonly IntPtr NativeFieldInfoPtr__defaultValue;

		// Token: 0x040007F6 RID: 2038
		private static readonly IntPtr NativeFieldInfoPtr__hasGeneratedDefaultValue;

		// Token: 0x040007F7 RID: 2039
		private static readonly IntPtr NativeFieldInfoPtr__propertyName;

		// Token: 0x040007F8 RID: 2040
		private static readonly IntPtr NativeFieldInfoPtr__skipPropertyNameEscape;

		// Token: 0x040007F9 RID: 2041
		private static readonly IntPtr NativeFieldInfoPtr__propertyType;

		// Token: 0x040007FA RID: 2042
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonContract_0;

		// Token: 0x040007FB RID: 2043
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x040007FC RID: 2044
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0;

		// Token: 0x040007FD RID: 2045
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040007FE RID: 2046
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IValueProvider_0;

		// Token: 0x040007FF RID: 2047
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IAttributeProvider_0;

		// Token: 0x04000800 RID: 2048
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonConverter_0;

		// Token: 0x04000801 RID: 2049
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000802 RID: 2050
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000803 RID: 2051
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04000804 RID: 2052
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x04000805 RID: 2053
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0;

		// Token: 0x04000806 RID: 2054
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_NullValueHandling_0;

		// Token: 0x04000807 RID: 2055
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_DefaultValueHandling_0;

		// Token: 0x04000808 RID: 2056
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_0;

		// Token: 0x04000809 RID: 2057
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_ObjectCreationHandling_0;

		// Token: 0x0400080A RID: 2058
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_0;

		// Token: 0x0400080B RID: 2059
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Predicate_1_Object_0;

		// Token: 0x0400080C RID: 2060
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Predicate_1_Object_1;

		// Token: 0x0400080D RID: 2061
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Predicate_1_Object_2;

		// Token: 0x0400080E RID: 2062
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_2_Object_Object_0;

		// Token: 0x0400080F RID: 2063
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonConverter_1;

		// Token: 0x04000810 RID: 2064
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_1;

		// Token: 0x04000811 RID: 2065
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TypeNameHandling_1;

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_ReferenceLoopHandling_1;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyContract_Internal_get_JsonContract_0;

		// Token: 0x04000814 RID: 2068
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyContract_Internal_set_Void_JsonContract_0;

		// Token: 0x04000815 RID: 2069
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyName_Public_get_String_0;

		// Token: 0x04000816 RID: 2070
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0;

		// Token: 0x04000817 RID: 2071
		private static readonly IntPtr NativeMethodInfoPtr_get_DeclaringType_Public_get_Type_0;

		// Token: 0x04000818 RID: 2072
		private static readonly IntPtr NativeMethodInfoPtr_set_DeclaringType_Public_set_Void_Type_0;

		// Token: 0x04000819 RID: 2073
		private static readonly IntPtr NativeMethodInfoPtr_get_Order_Public_get_Nullable_1_Int32_0;

		// Token: 0x0400081A RID: 2074
		private static readonly IntPtr NativeMethodInfoPtr_set_Order_Public_set_Void_Nullable_1_Int32_0;

		// Token: 0x0400081B RID: 2075
		private static readonly IntPtr NativeMethodInfoPtr_get_UnderlyingName_Public_get_String_0;

		// Token: 0x0400081C RID: 2076
		private static readonly IntPtr NativeMethodInfoPtr_set_UnderlyingName_Public_set_Void_String_0;

		// Token: 0x0400081D RID: 2077
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueProvider_Public_get_IValueProvider_0;

		// Token: 0x0400081E RID: 2078
		private static readonly IntPtr NativeMethodInfoPtr_set_ValueProvider_Public_set_Void_IValueProvider_0;

		// Token: 0x0400081F RID: 2079
		private static readonly IntPtr NativeMethodInfoPtr_set_AttributeProvider_Public_set_Void_IAttributeProvider_0;

		// Token: 0x04000820 RID: 2080
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyType_Public_get_Type_0;

		// Token: 0x04000821 RID: 2081
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyType_Public_set_Void_Type_0;

		// Token: 0x04000822 RID: 2082
		private static readonly IntPtr NativeMethodInfoPtr_get_Converter_Public_get_JsonConverter_0;

		// Token: 0x04000823 RID: 2083
		private static readonly IntPtr NativeMethodInfoPtr_set_Converter_Public_set_Void_JsonConverter_0;

		// Token: 0x04000824 RID: 2084
		private static readonly IntPtr NativeMethodInfoPtr_get_Ignored_Public_get_Boolean_0;

		// Token: 0x04000825 RID: 2085
		private static readonly IntPtr NativeMethodInfoPtr_set_Ignored_Public_set_Void_Boolean_0;

		// Token: 0x04000826 RID: 2086
		private static readonly IntPtr NativeMethodInfoPtr_get_Readable_Public_get_Boolean_0;

		// Token: 0x04000827 RID: 2087
		private static readonly IntPtr NativeMethodInfoPtr_set_Readable_Public_set_Void_Boolean_0;

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeMethodInfoPtr_get_Writable_Public_get_Boolean_0;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeMethodInfoPtr_set_Writable_Public_set_Void_Boolean_0;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeMethodInfoPtr_get_HasMemberAttribute_Public_get_Boolean_0;

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeMethodInfoPtr_set_HasMemberAttribute_Public_set_Void_Boolean_0;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValue_Public_get_Object_0;

		// Token: 0x0400082D RID: 2093
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValue_Public_set_Void_Object_0;

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeMethodInfoPtr_GetResolvedDefaultValue_Internal_Object_0;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeMethodInfoPtr_get_Required_Public_get_Required_0;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeMethodInfoPtr_set_Required_Public_set_Void_Required_0;

		// Token: 0x04000831 RID: 2097
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReference_Public_get_Nullable_1_Boolean_0;

		// Token: 0x04000832 RID: 2098
		private static readonly IntPtr NativeMethodInfoPtr_set_IsReference_Public_set_Void_Nullable_1_Boolean_0;

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeMethodInfoPtr_get_NullValueHandling_Public_get_Nullable_1_NullValueHandling_0;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeMethodInfoPtr_set_NullValueHandling_Public_set_Void_Nullable_1_NullValueHandling_0;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_Nullable_1_DefaultValueHandling_0;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValueHandling_Public_set_Void_Nullable_1_DefaultValueHandling_0;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectCreationHandling_Public_get_Nullable_1_ObjectCreationHandling_0;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectCreationHandling_Public_set_Void_Nullable_1_ObjectCreationHandling_0;

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldSerialize_Public_get_Predicate_1_Object_0;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeMethodInfoPtr_set_ShouldSerialize_Public_set_Void_Predicate_1_Object_0;

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldDeserialize_Public_get_Predicate_1_Object_0;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeMethodInfoPtr_set_ShouldDeserialize_Public_set_Void_Predicate_1_Object_0;

		// Token: 0x04000841 RID: 2113
		private static readonly IntPtr NativeMethodInfoPtr_get_GetIsSpecified_Public_get_Predicate_1_Object_0;

		// Token: 0x04000842 RID: 2114
		private static readonly IntPtr NativeMethodInfoPtr_set_GetIsSpecified_Public_set_Void_Predicate_1_Object_0;

		// Token: 0x04000843 RID: 2115
		private static readonly IntPtr NativeMethodInfoPtr_get_SetIsSpecified_Public_get_Action_2_Object_Object_0;

		// Token: 0x04000844 RID: 2116
		private static readonly IntPtr NativeMethodInfoPtr_set_SetIsSpecified_Public_set_Void_Action_2_Object_Object_0;

		// Token: 0x04000845 RID: 2117
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000846 RID: 2118
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemConverter_Public_get_JsonConverter_0;

		// Token: 0x04000847 RID: 2119
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemConverter_Public_set_Void_JsonConverter_0;

		// Token: 0x04000848 RID: 2120
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemIsReference_Public_get_Nullable_1_Boolean_0;

		// Token: 0x04000849 RID: 2121
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemIsReference_Public_set_Void_Nullable_1_Boolean_0;

		// Token: 0x0400084A RID: 2122
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemTypeNameHandling_Public_get_Nullable_1_TypeNameHandling_0;

		// Token: 0x0400084B RID: 2123
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemTypeNameHandling_Public_set_Void_Nullable_1_TypeNameHandling_0;

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemReferenceLoopHandling_Public_get_Nullable_1_ReferenceLoopHandling_0;

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemReferenceLoopHandling_Public_set_Void_Nullable_1_ReferenceLoopHandling_0;

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeMethodInfoPtr_WritePropertyName_Internal_Void_JsonWriter_0;

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
