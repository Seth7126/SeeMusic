using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000258 RID: 600
	public class XmlBaseConverter : XmlValueConverter
	{
		// Token: 0x06002DCA RID: 11722 RVA: 0x000F5A74 File Offset: 0x000F3C74
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 550073, RefRangeEnd = 550088, XrefRangeStart = 550052, XrefRangeEnd = 550073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlBaseConverter(XmlSchemaType schemaType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x000F5AD8 File Offset: 0x000F3CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550102, RefRangeEnd = 550103, XrefRangeStart = 550088, XrefRangeEnd = 550102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlBaseConverter(XmlTypeCode typeCode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlTypeCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x000F5B38 File Offset: 0x000F3D38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 550109, RefRangeEnd = 550113, XrefRangeStart = 550103, XrefRangeEnd = 550109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlBaseConverter(XmlBaseConverter converterAtomic)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(converterAtomic);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DCD RID: 11725 RVA: 0x000F5B9C File Offset: 0x000F3D9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550117, RefRangeEnd = 550119, XrefRangeStart = 550113, XrefRangeEnd = 550117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlBaseConverter(XmlBaseConverter converterAtomic, Type clrTypeDefault)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(converterAtomic);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clrTypeDefault);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x000F5C18 File Offset: 0x000F3E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550119, XrefRangeEnd = 550129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ToBoolean(DateTime value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x000F5C88 File Offset: 0x000F3E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550129, XrefRangeEnd = 550139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ToBoolean(double value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x000F5CF8 File Offset: 0x000F3EF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550139, XrefRangeEnd = 550149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ToBoolean(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x000F5D68 File Offset: 0x000F3F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550149, XrefRangeEnd = 550159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ToBoolean(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x000F5DD8 File Offset: 0x000F3FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550159, XrefRangeEnd = 550166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ToBoolean(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x000F5E4C File Offset: 0x000F404C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550166, XrefRangeEnd = 550173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ToBoolean(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x000F5EC0 File Offset: 0x000F40C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550173, XrefRangeEnd = 550183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTime ToDateTime(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x000F5F30 File Offset: 0x000F4130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550183, XrefRangeEnd = 550193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTime ToDateTime(DateTimeOffset value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_DateTimeOffset_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x000F5FA0 File Offset: 0x000F41A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550193, XrefRangeEnd = 550203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTime ToDateTime(double value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000F6010 File Offset: 0x000F4210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550203, XrefRangeEnd = 550213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTime ToDateTime(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x000F6080 File Offset: 0x000F4280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550213, XrefRangeEnd = 550223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTime ToDateTime(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x000F60F0 File Offset: 0x000F42F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550223, XrefRangeEnd = 550230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTime ToDateTime(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x000F6164 File Offset: 0x000F4364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550230, XrefRangeEnd = 550237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTime ToDateTime(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000F61D8 File Offset: 0x000F43D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550237, XrefRangeEnd = 550247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTimeOffset ToDateTimeOffset(DateTime value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x000F6248 File Offset: 0x000F4448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550247, XrefRangeEnd = 550254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTimeOffset ToDateTimeOffset(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000F62BC File Offset: 0x000F44BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550254, XrefRangeEnd = 550261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTimeOffset ToDateTimeOffset(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x000F6330 File Offset: 0x000F4530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550261, XrefRangeEnd = 550268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Decimal ToDecimal(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDecimal_Public_Virtual_Decimal_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x000F63A4 File Offset: 0x000F45A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550268, XrefRangeEnd = 550275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Decimal ToDecimal(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDecimal_Public_Virtual_Decimal_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x000F6418 File Offset: 0x000F4618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550275, XrefRangeEnd = 550285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double ToDouble(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x000F6488 File Offset: 0x000F4688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550285, XrefRangeEnd = 550295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double ToDouble(DateTime value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000F64F8 File Offset: 0x000F46F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550295, XrefRangeEnd = 550305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double ToDouble(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x000F6568 File Offset: 0x000F4768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550305, XrefRangeEnd = 550315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double ToDouble(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x000F65D8 File Offset: 0x000F47D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550315, XrefRangeEnd = 550322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double ToDouble(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x000F664C File Offset: 0x000F484C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550322, XrefRangeEnd = 550329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double ToDouble(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x000F66C0 File Offset: 0x000F48C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550329, XrefRangeEnd = 550339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ToInt32(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x000F6730 File Offset: 0x000F4930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550339, XrefRangeEnd = 550349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ToInt32(DateTime value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x000F67A0 File Offset: 0x000F49A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550349, XrefRangeEnd = 550359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ToInt32(double value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000F6810 File Offset: 0x000F4A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550359, XrefRangeEnd = 550369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ToInt32(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x000F6880 File Offset: 0x000F4A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550369, XrefRangeEnd = 550376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ToInt32(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x000F68F4 File Offset: 0x000F4AF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550376, XrefRangeEnd = 550383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ToInt32(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x000F6968 File Offset: 0x000F4B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550383, XrefRangeEnd = 550393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long ToInt64(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x000F69D8 File Offset: 0x000F4BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550393, XrefRangeEnd = 550403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long ToInt64(DateTime value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x000F6A48 File Offset: 0x000F4C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550403, XrefRangeEnd = 550413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long ToInt64(double value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x000F6AB8 File Offset: 0x000F4CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550413, XrefRangeEnd = 550423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long ToInt64(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000F6B28 File Offset: 0x000F4D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550423, XrefRangeEnd = 550430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long ToInt64(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x000F6B9C File Offset: 0x000F4D9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550430, XrefRangeEnd = 550437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long ToInt64(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x000F6C10 File Offset: 0x000F4E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550437, XrefRangeEnd = 550447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float ToSingle(double value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000F6C80 File Offset: 0x000F4E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550447, XrefRangeEnd = 550454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float ToSingle(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x000F6CF4 File Offset: 0x000F4EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550454, XrefRangeEnd = 550461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float ToSingle(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x000F6D68 File Offset: 0x000F4F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550461, XrefRangeEnd = 550470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000F6DD0 File Offset: 0x000F4FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550470, XrefRangeEnd = 550479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(DateTime value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x000F6E38 File Offset: 0x000F5038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550479, XrefRangeEnd = 550488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(DateTimeOffset value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_DateTimeOffset_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x000F6EA0 File Offset: 0x000F50A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550488, XrefRangeEnd = 550497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(Decimal value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Decimal_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x000F6F08 File Offset: 0x000F5108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550497, XrefRangeEnd = 550506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(double value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DFA RID: 11770 RVA: 0x000F6F70 File Offset: 0x000F5170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550506, XrefRangeEnd = 550515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000F6FD8 File Offset: 0x000F51D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550515, XrefRangeEnd = 550524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x000F7040 File Offset: 0x000F5240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550524, XrefRangeEnd = 550533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x000F70A8 File Offset: 0x000F52A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550533, XrefRangeEnd = 550539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(Object value, IXmlNamespaceResolver nsResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Object_IXmlNamespaceResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x000F7130 File Offset: 0x000F5330
		[CallerCount(0)]
		public unsafe override string ToString(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x000F71A0 File Offset: 0x000F53A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550539, XrefRangeEnd = 550542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ChangeType(bool value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Boolean_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x000F722C File Offset: 0x000F542C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550542, XrefRangeEnd = 550545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ChangeType(DateTime value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_DateTime_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x000F72B8 File Offset: 0x000F54B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550545, XrefRangeEnd = 550548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ChangeType(Decimal value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Decimal_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x000F7344 File Offset: 0x000F5544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550548, XrefRangeEnd = 550551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ChangeType(double value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Double_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x000F73D0 File Offset: 0x000F55D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550551, XrefRangeEnd = 550554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ChangeType(int value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Int32_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000F745C File Offset: 0x000F565C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550554, XrefRangeEnd = 550557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ChangeType(long value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Int64_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x000F74E8 File Offset: 0x000F56E8
		[CallerCount(0)]
		public unsafe override Object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_String_Type_IXmlNamespaceResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x000F7590 File Offset: 0x000F5790
		[CallerCount(0)]
		public unsafe override Object ChangeType(Object value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06002E07 RID: 11783 RVA: 0x000F7620 File Offset: 0x000F5820
		public unsafe XmlSchemaType SchemaType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_get_SchemaType_Protected_get_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr3) : null;
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06002E08 RID: 11784 RVA: 0x000F7678 File Offset: 0x000F5878
		public unsafe XmlTypeCode TypeCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_get_TypeCode_Protected_get_XmlTypeCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06002E09 RID: 11785 RVA: 0x000F76C8 File Offset: 0x000F58C8
		public unsafe string XmlTypeName
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 550563, RefRangeEnd = 550567, XrefRangeStart = 550557, XrefRangeEnd = 550563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_get_XmlTypeName_Protected_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06002E0A RID: 11786 RVA: 0x000F7714 File Offset: 0x000F5914
		public unsafe Type DefaultClrType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_get_DefaultClrType_Protected_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x000F776C File Offset: 0x000F596C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 550575, RefRangeEnd = 550585, XrefRangeStart = 550567, XrefRangeEnd = 550575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDerivedFrom(Type derivedType, Type baseType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(derivedType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_IsDerivedFrom_Protected_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x000F77DC File Offset: 0x000F59DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550607, RefRangeEnd = 550609, XrefRangeStart = 550585, XrefRangeEnd = 550607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_CreateInvalidClrMappingException_Protected_Exception_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000F7864 File Offset: 0x000F5A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550609, XrefRangeEnd = 550622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string QNameToString(XmlQualifiedName name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_QNameToString_Protected_Static_String_XmlQualifiedName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x000F78B8 File Offset: 0x000F5AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550622, XrefRangeEnd = 550627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ChangeListType(Object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlBaseConverter.NativeMethodInfoPtr_ChangeListType_Protected_Virtual_New_Object_Object_Type_IXmlNamespaceResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x000F7960 File Offset: 0x000F5B60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 550635, RefRangeEnd = 550638, XrefRangeStart = 550627, XrefRangeEnd = 550635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> StringToBase64Binary(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToBase64Binary_Protected_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x000F79C0 File Offset: 0x000F5BC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550643, RefRangeEnd = 550644, XrefRangeStart = 550638, XrefRangeEnd = 550643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime StringToDate(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToDate_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x000F7A18 File Offset: 0x000F5C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550649, RefRangeEnd = 550650, XrefRangeStart = 550644, XrefRangeEnd = 550649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime StringToDateTime(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToDateTime_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x000F7A70 File Offset: 0x000F5C70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550652, RefRangeEnd = 550653, XrefRangeStart = 550650, XrefRangeEnd = 550652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan StringToDayTimeDuration(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToDayTimeDuration_Protected_Static_TimeSpan_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x000F7AC8 File Offset: 0x000F5CC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 550655, RefRangeEnd = 550658, XrefRangeStart = 550653, XrefRangeEnd = 550655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan StringToDuration(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToDuration_Protected_Static_TimeSpan_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000F7B20 File Offset: 0x000F5D20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550663, RefRangeEnd = 550664, XrefRangeStart = 550658, XrefRangeEnd = 550663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime StringToGDay(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGDay_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x000F7B78 File Offset: 0x000F5D78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550669, RefRangeEnd = 550670, XrefRangeStart = 550664, XrefRangeEnd = 550669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime StringToGMonth(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGMonth_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x000F7BD0 File Offset: 0x000F5DD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550675, RefRangeEnd = 550676, XrefRangeStart = 550670, XrefRangeEnd = 550675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime StringToGMonthDay(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGMonthDay_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x000F7C28 File Offset: 0x000F5E28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550681, RefRangeEnd = 550682, XrefRangeStart = 550676, XrefRangeEnd = 550681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime StringToGYear(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGYear_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x000F7C80 File Offset: 0x000F5E80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550687, RefRangeEnd = 550688, XrefRangeStart = 550682, XrefRangeEnd = 550687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime StringToGYearMonth(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGYearMonth_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000F7CD8 File Offset: 0x000F5ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550688, XrefRangeEnd = 550693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset StringToDateOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToDateOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x000F7D30 File Offset: 0x000F5F30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550693, XrefRangeEnd = 550698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset StringToDateTimeOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToDateTimeOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x000F7D88 File Offset: 0x000F5F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550698, XrefRangeEnd = 550703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset StringToGDayOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGDayOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x000F7DE0 File Offset: 0x000F5FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550703, XrefRangeEnd = 550708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset StringToGMonthOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGMonthOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x000F7E38 File Offset: 0x000F6038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550708, XrefRangeEnd = 550713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset StringToGMonthDayOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGMonthDayOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x000F7E90 File Offset: 0x000F6090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550713, XrefRangeEnd = 550718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset StringToGYearOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGYearOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x000F7EE8 File Offset: 0x000F60E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550718, XrefRangeEnd = 550723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset StringToGYearMonthOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToGYearMonthOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x000F7F40 File Offset: 0x000F6140
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550728, RefRangeEnd = 550730, XrefRangeStart = 550723, XrefRangeEnd = 550728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> StringToHexBinary(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToHexBinary_Protected_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x000F7FA0 File Offset: 0x000F61A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 550742, RefRangeEnd = 550746, XrefRangeStart = 550730, XrefRangeEnd = 550742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName StringToQName(string value, IXmlNamespaceResolver nsResolver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToQName_Protected_Static_XmlQualifiedName_String_IXmlNamespaceResolver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x000F8018 File Offset: 0x000F6218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550751, RefRangeEnd = 550752, XrefRangeStart = 550746, XrefRangeEnd = 550751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime StringToTime(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToTime_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x000F8070 File Offset: 0x000F6270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550757, RefRangeEnd = 550758, XrefRangeStart = 550752, XrefRangeEnd = 550757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset StringToTimeOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToTimeOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x000F80C8 File Offset: 0x000F62C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550760, RefRangeEnd = 550761, XrefRangeStart = 550758, XrefRangeEnd = 550760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan StringToYearMonthDuration(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_StringToYearMonthDuration_Protected_Static_TimeSpan_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x000F8120 File Offset: 0x000F6320
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550763, RefRangeEnd = 550764, XrefRangeStart = 550761, XrefRangeEnd = 550763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AnyUriToString(Uri value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_AnyUriToString_Protected_Static_String_Uri_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x000F8174 File Offset: 0x000F6374
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550768, RefRangeEnd = 550769, XrefRangeStart = 550764, XrefRangeEnd = 550768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Base64BinaryToString(Il2CppStructArray<byte> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_Base64BinaryToString_Protected_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x000F81C8 File Offset: 0x000F63C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550774, RefRangeEnd = 550775, XrefRangeStart = 550769, XrefRangeEnd = 550774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DateToString(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DateToString_Protected_Static_String_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x000F8218 File Offset: 0x000F6418
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550780, RefRangeEnd = 550782, XrefRangeStart = 550775, XrefRangeEnd = 550780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DateTimeToString(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DateTimeToString_Protected_Static_String_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x000F8268 File Offset: 0x000F6468
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550784, RefRangeEnd = 550785, XrefRangeStart = 550782, XrefRangeEnd = 550784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DayTimeDurationToString(TimeSpan value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DayTimeDurationToString_Protected_Static_String_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x000F82B8 File Offset: 0x000F64B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550787, RefRangeEnd = 550788, XrefRangeStart = 550785, XrefRangeEnd = 550787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DurationToString(TimeSpan value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DurationToString_Protected_Static_String_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x000F8308 File Offset: 0x000F6508
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550793, RefRangeEnd = 550794, XrefRangeStart = 550788, XrefRangeEnd = 550793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GDayToString(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GDayToString_Protected_Static_String_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000F8358 File Offset: 0x000F6558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550799, RefRangeEnd = 550800, XrefRangeStart = 550794, XrefRangeEnd = 550799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GMonthToString(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GMonthToString_Protected_Static_String_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x000F83A8 File Offset: 0x000F65A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550805, RefRangeEnd = 550806, XrefRangeStart = 550800, XrefRangeEnd = 550805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GMonthDayToString(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GMonthDayToString_Protected_Static_String_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x000F83F8 File Offset: 0x000F65F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550811, RefRangeEnd = 550812, XrefRangeStart = 550806, XrefRangeEnd = 550811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GYearToString(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GYearToString_Protected_Static_String_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x000F8448 File Offset: 0x000F6648
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550817, RefRangeEnd = 550818, XrefRangeStart = 550812, XrefRangeEnd = 550817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GYearMonthToString(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GYearMonthToString_Protected_Static_String_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x000F8498 File Offset: 0x000F6698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550818, XrefRangeEnd = 550823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DateOffsetToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DateOffsetToString_Protected_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x000F84E8 File Offset: 0x000F66E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550828, RefRangeEnd = 550829, XrefRangeStart = 550823, XrefRangeEnd = 550828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DateTimeOffsetToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DateTimeOffsetToString_Protected_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x000F8538 File Offset: 0x000F6738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550829, XrefRangeEnd = 550834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GDayOffsetToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GDayOffsetToString_Protected_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x000F8588 File Offset: 0x000F6788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550834, XrefRangeEnd = 550839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GMonthOffsetToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GMonthOffsetToString_Protected_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x000F85D8 File Offset: 0x000F67D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550839, XrefRangeEnd = 550844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GMonthDayOffsetToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GMonthDayOffsetToString_Protected_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x000F8628 File Offset: 0x000F6828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550844, XrefRangeEnd = 550849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GYearOffsetToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GYearOffsetToString_Protected_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x000F8678 File Offset: 0x000F6878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550849, XrefRangeEnd = 550854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GYearMonthOffsetToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_GYearMonthOffsetToString_Protected_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x000F86C8 File Offset: 0x000F68C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550862, RefRangeEnd = 550864, XrefRangeStart = 550854, XrefRangeEnd = 550862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string QNameToString(XmlQualifiedName qname, IXmlNamespaceResolver nsResolver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_QNameToString_Protected_Static_String_XmlQualifiedName_IXmlNamespaceResolver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x000F8734 File Offset: 0x000F6934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550869, RefRangeEnd = 550870, XrefRangeStart = 550864, XrefRangeEnd = 550869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TimeToString(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_TimeToString_Protected_Static_String_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x000F8784 File Offset: 0x000F6984
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550875, RefRangeEnd = 550876, XrefRangeStart = 550870, XrefRangeEnd = 550875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TimeOffsetToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_TimeOffsetToString_Protected_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x000F87D4 File Offset: 0x000F69D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550878, RefRangeEnd = 550879, XrefRangeStart = 550876, XrefRangeEnd = 550878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string YearMonthDurationToString(TimeSpan value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_YearMonthDurationToString_Protected_Static_String_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x000F8824 File Offset: 0x000F6A24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550883, RefRangeEnd = 550884, XrefRangeStart = 550879, XrefRangeEnd = 550883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime DateTimeOffsetToDateTime(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DateTimeOffsetToDateTime_Internal_Static_DateTime_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x000F8878 File Offset: 0x000F6A78
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 550896, RefRangeEnd = 550902, XrefRangeStart = 550884, XrefRangeEnd = 550896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int DecimalToInt32(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DecimalToInt32_Internal_Static_Int32_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x000F88CC File Offset: 0x000F6ACC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550914, RefRangeEnd = 550916, XrefRangeStart = 550902, XrefRangeEnd = 550914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long DecimalToInt64(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DecimalToInt64_Protected_Static_Int64_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x000F8920 File Offset: 0x000F6B20
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 550928, RefRangeEnd = 550932, XrefRangeStart = 550916, XrefRangeEnd = 550928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong DecimalToUInt64(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_DecimalToUInt64_Protected_Static_UInt64_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x000F8974 File Offset: 0x000F6B74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550932, RefRangeEnd = 550934, XrefRangeStart = 550932, XrefRangeEnd = 550932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte Int32ToByte(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_Int32ToByte_Protected_Static_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x000F89C8 File Offset: 0x000F6BC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550934, RefRangeEnd = 550936, XrefRangeStart = 550934, XrefRangeEnd = 550934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short Int32ToInt16(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_Int32ToInt16_Protected_Static_Int16_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x000F8A1C File Offset: 0x000F6C1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550936, RefRangeEnd = 550938, XrefRangeStart = 550936, XrefRangeEnd = 550936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte Int32ToSByte(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_Int32ToSByte_Protected_Static_SByte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x000F8A70 File Offset: 0x000F6C70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550938, RefRangeEnd = 550940, XrefRangeStart = 550938, XrefRangeEnd = 550938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort Int32ToUInt16(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_Int32ToUInt16_Protected_Static_UInt16_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x000F8AC4 File Offset: 0x000F6CC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 550940, RefRangeEnd = 550941, XrefRangeStart = 550940, XrefRangeEnd = 550940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Int64ToInt32(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_Int64ToInt32_Protected_Static_Int32_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x000F8B18 File Offset: 0x000F6D18
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 550941, RefRangeEnd = 550945, XrefRangeStart = 550941, XrefRangeEnd = 550941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint Int64ToUInt32(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_Int64ToUInt32_Protected_Static_UInt32_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x000F8B6C File Offset: 0x000F6D6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550950, RefRangeEnd = 550952, XrefRangeStart = 550945, XrefRangeEnd = 550950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime UntypedAtomicToDateTime(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_UntypedAtomicToDateTime_Protected_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x000F8BC4 File Offset: 0x000F6DC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550957, RefRangeEnd = 550959, XrefRangeStart = 550952, XrefRangeEnd = 550957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset UntypedAtomicToDateTimeOffset(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlBaseConverter.NativeMethodInfoPtr_UntypedAtomicToDateTimeOffset_Protected_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x000F8C1C File Offset: 0x000F6E1C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlBaseConverter()
		{
			Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlBaseConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr);
			XmlBaseConverter.NativeFieldInfoPtr_schemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "schemaType");
			XmlBaseConverter.NativeFieldInfoPtr_typeCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "typeCode");
			XmlBaseConverter.NativeFieldInfoPtr_clrTypeDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "clrTypeDefault");
			XmlBaseConverter.NativeFieldInfoPtr_ICollectionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "ICollectionType");
			XmlBaseConverter.NativeFieldInfoPtr_IEnumerableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "IEnumerableType");
			XmlBaseConverter.NativeFieldInfoPtr_IListType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "IListType");
			XmlBaseConverter.NativeFieldInfoPtr_ObjectArrayType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "ObjectArrayType");
			XmlBaseConverter.NativeFieldInfoPtr_StringArrayType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "StringArrayType");
			XmlBaseConverter.NativeFieldInfoPtr_XmlAtomicValueArrayType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "XmlAtomicValueArrayType");
			XmlBaseConverter.NativeFieldInfoPtr_DecimalType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "DecimalType");
			XmlBaseConverter.NativeFieldInfoPtr_Int32Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "Int32Type");
			XmlBaseConverter.NativeFieldInfoPtr_Int64Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "Int64Type");
			XmlBaseConverter.NativeFieldInfoPtr_StringType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "StringType");
			XmlBaseConverter.NativeFieldInfoPtr_XmlAtomicValueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "XmlAtomicValueType");
			XmlBaseConverter.NativeFieldInfoPtr_ObjectType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "ObjectType");
			XmlBaseConverter.NativeFieldInfoPtr_ByteType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "ByteType");
			XmlBaseConverter.NativeFieldInfoPtr_Int16Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "Int16Type");
			XmlBaseConverter.NativeFieldInfoPtr_SByteType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "SByteType");
			XmlBaseConverter.NativeFieldInfoPtr_UInt16Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "UInt16Type");
			XmlBaseConverter.NativeFieldInfoPtr_UInt32Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "UInt32Type");
			XmlBaseConverter.NativeFieldInfoPtr_UInt64Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "UInt64Type");
			XmlBaseConverter.NativeFieldInfoPtr_XPathItemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "XPathItemType");
			XmlBaseConverter.NativeFieldInfoPtr_DoubleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "DoubleType");
			XmlBaseConverter.NativeFieldInfoPtr_SingleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "SingleType");
			XmlBaseConverter.NativeFieldInfoPtr_DateTimeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "DateTimeType");
			XmlBaseConverter.NativeFieldInfoPtr_DateTimeOffsetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "DateTimeOffsetType");
			XmlBaseConverter.NativeFieldInfoPtr_BooleanType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "BooleanType");
			XmlBaseConverter.NativeFieldInfoPtr_ByteArrayType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "ByteArrayType");
			XmlBaseConverter.NativeFieldInfoPtr_XmlQualifiedNameType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "XmlQualifiedNameType");
			XmlBaseConverter.NativeFieldInfoPtr_UriType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "UriType");
			XmlBaseConverter.NativeFieldInfoPtr_TimeSpanType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "TimeSpanType");
			XmlBaseConverter.NativeFieldInfoPtr_XPathNavigatorType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, "XPathNavigatorType");
			XmlBaseConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669342);
			XmlBaseConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669343);
			XmlBaseConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669344);
			XmlBaseConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669345);
			XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669346);
			XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669347);
			XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669348);
			XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669349);
			XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669350);
			XmlBaseConverter.NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669351);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669352);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669353);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669354);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669355);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669356);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669357);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669358);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669359);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669360);
			XmlBaseConverter.NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669361);
			XmlBaseConverter.NativeMethodInfoPtr_ToDecimal_Public_Virtual_Decimal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669362);
			XmlBaseConverter.NativeMethodInfoPtr_ToDecimal_Public_Virtual_Decimal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669363);
			XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669364);
			XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669365);
			XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669366);
			XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669367);
			XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669368);
			XmlBaseConverter.NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669369);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669370);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669371);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669372);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669373);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669374);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669375);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669376);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669377);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669378);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669379);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669380);
			XmlBaseConverter.NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669381);
			XmlBaseConverter.NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669382);
			XmlBaseConverter.NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669383);
			XmlBaseConverter.NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669384);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669385);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669386);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669387);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669388);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669389);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669390);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669391);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669392);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Object_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669393);
			XmlBaseConverter.NativeMethodInfoPtr_ToString_Public_Virtual_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669394);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669395);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_DateTime_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669396);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Decimal_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669397);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Double_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669398);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669399);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Int64_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669400);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_String_Type_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669401);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669402);
			XmlBaseConverter.NativeMethodInfoPtr_get_SchemaType_Protected_get_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669403);
			XmlBaseConverter.NativeMethodInfoPtr_get_TypeCode_Protected_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669404);
			XmlBaseConverter.NativeMethodInfoPtr_get_XmlTypeName_Protected_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669405);
			XmlBaseConverter.NativeMethodInfoPtr_get_DefaultClrType_Protected_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669406);
			XmlBaseConverter.NativeMethodInfoPtr_IsDerivedFrom_Protected_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669407);
			XmlBaseConverter.NativeMethodInfoPtr_CreateInvalidClrMappingException_Protected_Exception_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669408);
			XmlBaseConverter.NativeMethodInfoPtr_QNameToString_Protected_Static_String_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669409);
			XmlBaseConverter.NativeMethodInfoPtr_ChangeListType_Protected_Virtual_New_Object_Object_Type_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669410);
			XmlBaseConverter.NativeMethodInfoPtr_StringToBase64Binary_Protected_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669411);
			XmlBaseConverter.NativeMethodInfoPtr_StringToDate_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669412);
			XmlBaseConverter.NativeMethodInfoPtr_StringToDateTime_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669413);
			XmlBaseConverter.NativeMethodInfoPtr_StringToDayTimeDuration_Protected_Static_TimeSpan_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669414);
			XmlBaseConverter.NativeMethodInfoPtr_StringToDuration_Protected_Static_TimeSpan_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669415);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGDay_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669416);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGMonth_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669417);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGMonthDay_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669418);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGYear_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669419);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGYearMonth_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669420);
			XmlBaseConverter.NativeMethodInfoPtr_StringToDateOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669421);
			XmlBaseConverter.NativeMethodInfoPtr_StringToDateTimeOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669422);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGDayOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669423);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGMonthOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669424);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGMonthDayOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669425);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGYearOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669426);
			XmlBaseConverter.NativeMethodInfoPtr_StringToGYearMonthOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669427);
			XmlBaseConverter.NativeMethodInfoPtr_StringToHexBinary_Protected_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669428);
			XmlBaseConverter.NativeMethodInfoPtr_StringToQName_Protected_Static_XmlQualifiedName_String_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669429);
			XmlBaseConverter.NativeMethodInfoPtr_StringToTime_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669430);
			XmlBaseConverter.NativeMethodInfoPtr_StringToTimeOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669431);
			XmlBaseConverter.NativeMethodInfoPtr_StringToYearMonthDuration_Protected_Static_TimeSpan_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669432);
			XmlBaseConverter.NativeMethodInfoPtr_AnyUriToString_Protected_Static_String_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669433);
			XmlBaseConverter.NativeMethodInfoPtr_Base64BinaryToString_Protected_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669434);
			XmlBaseConverter.NativeMethodInfoPtr_DateToString_Protected_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669435);
			XmlBaseConverter.NativeMethodInfoPtr_DateTimeToString_Protected_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669436);
			XmlBaseConverter.NativeMethodInfoPtr_DayTimeDurationToString_Protected_Static_String_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669437);
			XmlBaseConverter.NativeMethodInfoPtr_DurationToString_Protected_Static_String_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669438);
			XmlBaseConverter.NativeMethodInfoPtr_GDayToString_Protected_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669439);
			XmlBaseConverter.NativeMethodInfoPtr_GMonthToString_Protected_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669440);
			XmlBaseConverter.NativeMethodInfoPtr_GMonthDayToString_Protected_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669441);
			XmlBaseConverter.NativeMethodInfoPtr_GYearToString_Protected_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669442);
			XmlBaseConverter.NativeMethodInfoPtr_GYearMonthToString_Protected_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669443);
			XmlBaseConverter.NativeMethodInfoPtr_DateOffsetToString_Protected_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669444);
			XmlBaseConverter.NativeMethodInfoPtr_DateTimeOffsetToString_Protected_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669445);
			XmlBaseConverter.NativeMethodInfoPtr_GDayOffsetToString_Protected_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669446);
			XmlBaseConverter.NativeMethodInfoPtr_GMonthOffsetToString_Protected_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669447);
			XmlBaseConverter.NativeMethodInfoPtr_GMonthDayOffsetToString_Protected_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669448);
			XmlBaseConverter.NativeMethodInfoPtr_GYearOffsetToString_Protected_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669449);
			XmlBaseConverter.NativeMethodInfoPtr_GYearMonthOffsetToString_Protected_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669450);
			XmlBaseConverter.NativeMethodInfoPtr_QNameToString_Protected_Static_String_XmlQualifiedName_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669451);
			XmlBaseConverter.NativeMethodInfoPtr_TimeToString_Protected_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669452);
			XmlBaseConverter.NativeMethodInfoPtr_TimeOffsetToString_Protected_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669453);
			XmlBaseConverter.NativeMethodInfoPtr_YearMonthDurationToString_Protected_Static_String_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669454);
			XmlBaseConverter.NativeMethodInfoPtr_DateTimeOffsetToDateTime_Internal_Static_DateTime_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669455);
			XmlBaseConverter.NativeMethodInfoPtr_DecimalToInt32_Internal_Static_Int32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669456);
			XmlBaseConverter.NativeMethodInfoPtr_DecimalToInt64_Protected_Static_Int64_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669457);
			XmlBaseConverter.NativeMethodInfoPtr_DecimalToUInt64_Protected_Static_UInt64_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669458);
			XmlBaseConverter.NativeMethodInfoPtr_Int32ToByte_Protected_Static_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669459);
			XmlBaseConverter.NativeMethodInfoPtr_Int32ToInt16_Protected_Static_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669460);
			XmlBaseConverter.NativeMethodInfoPtr_Int32ToSByte_Protected_Static_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669461);
			XmlBaseConverter.NativeMethodInfoPtr_Int32ToUInt16_Protected_Static_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669462);
			XmlBaseConverter.NativeMethodInfoPtr_Int64ToInt32_Protected_Static_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669463);
			XmlBaseConverter.NativeMethodInfoPtr_Int64ToUInt32_Protected_Static_UInt32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669464);
			XmlBaseConverter.NativeMethodInfoPtr_UntypedAtomicToDateTime_Protected_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669465);
			XmlBaseConverter.NativeMethodInfoPtr_UntypedAtomicToDateTimeOffset_Protected_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlBaseConverter>.NativeClassPtr, 100669466);
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x000F9890 File Offset: 0x000F7A90
		public XmlBaseConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06002E49 RID: 11849 RVA: 0x000F989C File Offset: 0x000F7A9C
		// (set) Token: 0x06002E4A RID: 11850 RVA: 0x000F98D0 File Offset: 0x000F7AD0
		public unsafe XmlSchemaType schemaType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlBaseConverter.NativeFieldInfoPtr_schemaType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlBaseConverter.NativeFieldInfoPtr_schemaType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x000F98F8 File Offset: 0x000F7AF8
		// (set) Token: 0x06002E4C RID: 11852 RVA: 0x000F9920 File Offset: 0x000F7B20
		public unsafe XmlTypeCode typeCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlBaseConverter.NativeFieldInfoPtr_typeCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlBaseConverter.NativeFieldInfoPtr_typeCode)) = value;
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06002E4D RID: 11853 RVA: 0x000F9944 File Offset: 0x000F7B44
		// (set) Token: 0x06002E4E RID: 11854 RVA: 0x000F9978 File Offset: 0x000F7B78
		public unsafe Type clrTypeDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlBaseConverter.NativeFieldInfoPtr_clrTypeDefault);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlBaseConverter.NativeFieldInfoPtr_clrTypeDefault), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06002E4F RID: 11855 RVA: 0x000F99A0 File Offset: 0x000F7BA0
		// (set) Token: 0x06002E50 RID: 11856 RVA: 0x000F99CB File Offset: 0x000F7BCB
		public unsafe static Type ICollectionType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_ICollectionType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_ICollectionType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06002E51 RID: 11857 RVA: 0x000F99E0 File Offset: 0x000F7BE0
		// (set) Token: 0x06002E52 RID: 11858 RVA: 0x000F9A0B File Offset: 0x000F7C0B
		public unsafe static Type IEnumerableType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_IEnumerableType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_IEnumerableType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06002E53 RID: 11859 RVA: 0x000F9A20 File Offset: 0x000F7C20
		// (set) Token: 0x06002E54 RID: 11860 RVA: 0x000F9A4B File Offset: 0x000F7C4B
		public unsafe static Type IListType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_IListType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_IListType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06002E55 RID: 11861 RVA: 0x000F9A60 File Offset: 0x000F7C60
		// (set) Token: 0x06002E56 RID: 11862 RVA: 0x000F9A8B File Offset: 0x000F7C8B
		public unsafe static Type ObjectArrayType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_ObjectArrayType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_ObjectArrayType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06002E57 RID: 11863 RVA: 0x000F9AA0 File Offset: 0x000F7CA0
		// (set) Token: 0x06002E58 RID: 11864 RVA: 0x000F9ACB File Offset: 0x000F7CCB
		public unsafe static Type StringArrayType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_StringArrayType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_StringArrayType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06002E59 RID: 11865 RVA: 0x000F9AE0 File Offset: 0x000F7CE0
		// (set) Token: 0x06002E5A RID: 11866 RVA: 0x000F9B0B File Offset: 0x000F7D0B
		public unsafe static Type XmlAtomicValueArrayType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_XmlAtomicValueArrayType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_XmlAtomicValueArrayType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x000F9B20 File Offset: 0x000F7D20
		// (set) Token: 0x06002E5C RID: 11868 RVA: 0x000F9B4B File Offset: 0x000F7D4B
		public unsafe static Type DecimalType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_DecimalType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_DecimalType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x000F9B60 File Offset: 0x000F7D60
		// (set) Token: 0x06002E5E RID: 11870 RVA: 0x000F9B8B File Offset: 0x000F7D8B
		public unsafe static Type Int32Type
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_Int32Type, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_Int32Type, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06002E5F RID: 11871 RVA: 0x000F9BA0 File Offset: 0x000F7DA0
		// (set) Token: 0x06002E60 RID: 11872 RVA: 0x000F9BCB File Offset: 0x000F7DCB
		public unsafe static Type Int64Type
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_Int64Type, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_Int64Type, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x000F9BE0 File Offset: 0x000F7DE0
		// (set) Token: 0x06002E62 RID: 11874 RVA: 0x000F9C0B File Offset: 0x000F7E0B
		public unsafe static Type StringType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_StringType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_StringType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06002E63 RID: 11875 RVA: 0x000F9C20 File Offset: 0x000F7E20
		// (set) Token: 0x06002E64 RID: 11876 RVA: 0x000F9C4B File Offset: 0x000F7E4B
		public unsafe static Type XmlAtomicValueType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_XmlAtomicValueType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_XmlAtomicValueType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x000F9C60 File Offset: 0x000F7E60
		// (set) Token: 0x06002E66 RID: 11878 RVA: 0x000F9C8B File Offset: 0x000F7E8B
		public unsafe static Type ObjectType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_ObjectType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_ObjectType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x000F9CA0 File Offset: 0x000F7EA0
		// (set) Token: 0x06002E68 RID: 11880 RVA: 0x000F9CCB File Offset: 0x000F7ECB
		public unsafe static Type ByteType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_ByteType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_ByteType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06002E69 RID: 11881 RVA: 0x000F9CE0 File Offset: 0x000F7EE0
		// (set) Token: 0x06002E6A RID: 11882 RVA: 0x000F9D0B File Offset: 0x000F7F0B
		public unsafe static Type Int16Type
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_Int16Type, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_Int16Type, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06002E6B RID: 11883 RVA: 0x000F9D20 File Offset: 0x000F7F20
		// (set) Token: 0x06002E6C RID: 11884 RVA: 0x000F9D4B File Offset: 0x000F7F4B
		public unsafe static Type SByteType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_SByteType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_SByteType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x000F9D60 File Offset: 0x000F7F60
		// (set) Token: 0x06002E6E RID: 11886 RVA: 0x000F9D8B File Offset: 0x000F7F8B
		public unsafe static Type UInt16Type
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_UInt16Type, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_UInt16Type, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06002E6F RID: 11887 RVA: 0x000F9DA0 File Offset: 0x000F7FA0
		// (set) Token: 0x06002E70 RID: 11888 RVA: 0x000F9DCB File Offset: 0x000F7FCB
		public unsafe static Type UInt32Type
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_UInt32Type, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_UInt32Type, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06002E71 RID: 11889 RVA: 0x000F9DE0 File Offset: 0x000F7FE0
		// (set) Token: 0x06002E72 RID: 11890 RVA: 0x000F9E0B File Offset: 0x000F800B
		public unsafe static Type UInt64Type
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_UInt64Type, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_UInt64Type, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06002E73 RID: 11891 RVA: 0x000F9E20 File Offset: 0x000F8020
		// (set) Token: 0x06002E74 RID: 11892 RVA: 0x000F9E4B File Offset: 0x000F804B
		public unsafe static Type XPathItemType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_XPathItemType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_XPathItemType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x000F9E60 File Offset: 0x000F8060
		// (set) Token: 0x06002E76 RID: 11894 RVA: 0x000F9E8B File Offset: 0x000F808B
		public unsafe static Type DoubleType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_DoubleType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_DoubleType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06002E77 RID: 11895 RVA: 0x000F9EA0 File Offset: 0x000F80A0
		// (set) Token: 0x06002E78 RID: 11896 RVA: 0x000F9ECB File Offset: 0x000F80CB
		public unsafe static Type SingleType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_SingleType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_SingleType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06002E79 RID: 11897 RVA: 0x000F9EE0 File Offset: 0x000F80E0
		// (set) Token: 0x06002E7A RID: 11898 RVA: 0x000F9F0B File Offset: 0x000F810B
		public unsafe static Type DateTimeType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_DateTimeType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_DateTimeType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06002E7B RID: 11899 RVA: 0x000F9F20 File Offset: 0x000F8120
		// (set) Token: 0x06002E7C RID: 11900 RVA: 0x000F9F4B File Offset: 0x000F814B
		public unsafe static Type DateTimeOffsetType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_DateTimeOffsetType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_DateTimeOffsetType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06002E7D RID: 11901 RVA: 0x000F9F60 File Offset: 0x000F8160
		// (set) Token: 0x06002E7E RID: 11902 RVA: 0x000F9F8B File Offset: 0x000F818B
		public unsafe static Type BooleanType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_BooleanType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_BooleanType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06002E7F RID: 11903 RVA: 0x000F9FA0 File Offset: 0x000F81A0
		// (set) Token: 0x06002E80 RID: 11904 RVA: 0x000F9FCB File Offset: 0x000F81CB
		public unsafe static Type ByteArrayType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_ByteArrayType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_ByteArrayType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x000F9FE0 File Offset: 0x000F81E0
		// (set) Token: 0x06002E82 RID: 11906 RVA: 0x000FA00B File Offset: 0x000F820B
		public unsafe static Type XmlQualifiedNameType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_XmlQualifiedNameType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_XmlQualifiedNameType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06002E83 RID: 11907 RVA: 0x000FA020 File Offset: 0x000F8220
		// (set) Token: 0x06002E84 RID: 11908 RVA: 0x000FA04B File Offset: 0x000F824B
		public unsafe static Type UriType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_UriType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_UriType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06002E85 RID: 11909 RVA: 0x000FA060 File Offset: 0x000F8260
		// (set) Token: 0x06002E86 RID: 11910 RVA: 0x000FA08B File Offset: 0x000F828B
		public unsafe static Type TimeSpanType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_TimeSpanType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_TimeSpanType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06002E87 RID: 11911 RVA: 0x000FA0A0 File Offset: 0x000F82A0
		// (set) Token: 0x06002E88 RID: 11912 RVA: 0x000FA0CB File Offset: 0x000F82CB
		public unsafe static Type XPathNavigatorType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlBaseConverter.NativeFieldInfoPtr_XPathNavigatorType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlBaseConverter.NativeFieldInfoPtr_XPathNavigatorType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040023F9 RID: 9209
		private static readonly IntPtr NativeFieldInfoPtr_schemaType;

		// Token: 0x040023FA RID: 9210
		private static readonly IntPtr NativeFieldInfoPtr_typeCode;

		// Token: 0x040023FB RID: 9211
		private static readonly IntPtr NativeFieldInfoPtr_clrTypeDefault;

		// Token: 0x040023FC RID: 9212
		private static readonly IntPtr NativeFieldInfoPtr_ICollectionType;

		// Token: 0x040023FD RID: 9213
		private static readonly IntPtr NativeFieldInfoPtr_IEnumerableType;

		// Token: 0x040023FE RID: 9214
		private static readonly IntPtr NativeFieldInfoPtr_IListType;

		// Token: 0x040023FF RID: 9215
		private static readonly IntPtr NativeFieldInfoPtr_ObjectArrayType;

		// Token: 0x04002400 RID: 9216
		private static readonly IntPtr NativeFieldInfoPtr_StringArrayType;

		// Token: 0x04002401 RID: 9217
		private static readonly IntPtr NativeFieldInfoPtr_XmlAtomicValueArrayType;

		// Token: 0x04002402 RID: 9218
		private static readonly IntPtr NativeFieldInfoPtr_DecimalType;

		// Token: 0x04002403 RID: 9219
		private static readonly IntPtr NativeFieldInfoPtr_Int32Type;

		// Token: 0x04002404 RID: 9220
		private static readonly IntPtr NativeFieldInfoPtr_Int64Type;

		// Token: 0x04002405 RID: 9221
		private static readonly IntPtr NativeFieldInfoPtr_StringType;

		// Token: 0x04002406 RID: 9222
		private static readonly IntPtr NativeFieldInfoPtr_XmlAtomicValueType;

		// Token: 0x04002407 RID: 9223
		private static readonly IntPtr NativeFieldInfoPtr_ObjectType;

		// Token: 0x04002408 RID: 9224
		private static readonly IntPtr NativeFieldInfoPtr_ByteType;

		// Token: 0x04002409 RID: 9225
		private static readonly IntPtr NativeFieldInfoPtr_Int16Type;

		// Token: 0x0400240A RID: 9226
		private static readonly IntPtr NativeFieldInfoPtr_SByteType;

		// Token: 0x0400240B RID: 9227
		private static readonly IntPtr NativeFieldInfoPtr_UInt16Type;

		// Token: 0x0400240C RID: 9228
		private static readonly IntPtr NativeFieldInfoPtr_UInt32Type;

		// Token: 0x0400240D RID: 9229
		private static readonly IntPtr NativeFieldInfoPtr_UInt64Type;

		// Token: 0x0400240E RID: 9230
		private static readonly IntPtr NativeFieldInfoPtr_XPathItemType;

		// Token: 0x0400240F RID: 9231
		private static readonly IntPtr NativeFieldInfoPtr_DoubleType;

		// Token: 0x04002410 RID: 9232
		private static readonly IntPtr NativeFieldInfoPtr_SingleType;

		// Token: 0x04002411 RID: 9233
		private static readonly IntPtr NativeFieldInfoPtr_DateTimeType;

		// Token: 0x04002412 RID: 9234
		private static readonly IntPtr NativeFieldInfoPtr_DateTimeOffsetType;

		// Token: 0x04002413 RID: 9235
		private static readonly IntPtr NativeFieldInfoPtr_BooleanType;

		// Token: 0x04002414 RID: 9236
		private static readonly IntPtr NativeFieldInfoPtr_ByteArrayType;

		// Token: 0x04002415 RID: 9237
		private static readonly IntPtr NativeFieldInfoPtr_XmlQualifiedNameType;

		// Token: 0x04002416 RID: 9238
		private static readonly IntPtr NativeFieldInfoPtr_UriType;

		// Token: 0x04002417 RID: 9239
		private static readonly IntPtr NativeFieldInfoPtr_TimeSpanType;

		// Token: 0x04002418 RID: 9240
		private static readonly IntPtr NativeFieldInfoPtr_XPathNavigatorType;

		// Token: 0x04002419 RID: 9241
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaType_0;

		// Token: 0x0400241A RID: 9242
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_XmlTypeCode_0;

		// Token: 0x0400241B RID: 9243
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_0;

		// Token: 0x0400241C RID: 9244
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_Type_0;

		// Token: 0x0400241D RID: 9245
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_DateTime_0;

		// Token: 0x0400241E RID: 9246
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Double_0;

		// Token: 0x0400241F RID: 9247
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Int32_0;

		// Token: 0x04002420 RID: 9248
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Int64_0;

		// Token: 0x04002421 RID: 9249
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_String_0;

		// Token: 0x04002422 RID: 9250
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002423 RID: 9251
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Boolean_0;

		// Token: 0x04002424 RID: 9252
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_DateTimeOffset_0;

		// Token: 0x04002425 RID: 9253
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Double_0;

		// Token: 0x04002426 RID: 9254
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Int32_0;

		// Token: 0x04002427 RID: 9255
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Int64_0;

		// Token: 0x04002428 RID: 9256
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_String_0;

		// Token: 0x04002429 RID: 9257
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Virtual_DateTime_Object_0;

		// Token: 0x0400242A RID: 9258
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_DateTime_0;

		// Token: 0x0400242B RID: 9259
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_String_0;

		// Token: 0x0400242C RID: 9260
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTimeOffset_Public_Virtual_DateTimeOffset_Object_0;

		// Token: 0x0400242D RID: 9261
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Virtual_Decimal_String_0;

		// Token: 0x0400242E RID: 9262
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Virtual_Decimal_Object_0;

		// Token: 0x0400242F RID: 9263
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Boolean_0;

		// Token: 0x04002430 RID: 9264
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_DateTime_0;

		// Token: 0x04002431 RID: 9265
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Int32_0;

		// Token: 0x04002432 RID: 9266
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Int64_0;

		// Token: 0x04002433 RID: 9267
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_String_0;

		// Token: 0x04002434 RID: 9268
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Virtual_Double_Object_0;

		// Token: 0x04002435 RID: 9269
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Boolean_0;

		// Token: 0x04002436 RID: 9270
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_DateTime_0;

		// Token: 0x04002437 RID: 9271
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Double_0;

		// Token: 0x04002438 RID: 9272
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Int64_0;

		// Token: 0x04002439 RID: 9273
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_String_0;

		// Token: 0x0400243A RID: 9274
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Virtual_Int32_Object_0;

		// Token: 0x0400243B RID: 9275
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Boolean_0;

		// Token: 0x0400243C RID: 9276
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_DateTime_0;

		// Token: 0x0400243D RID: 9277
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Double_0;

		// Token: 0x0400243E RID: 9278
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Int32_0;

		// Token: 0x0400243F RID: 9279
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_String_0;

		// Token: 0x04002440 RID: 9280
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Virtual_Int64_Object_0;

		// Token: 0x04002441 RID: 9281
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_Double_0;

		// Token: 0x04002442 RID: 9282
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_String_0;

		// Token: 0x04002443 RID: 9283
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Virtual_Single_Object_0;

		// Token: 0x04002444 RID: 9284
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Boolean_0;

		// Token: 0x04002445 RID: 9285
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_DateTime_0;

		// Token: 0x04002446 RID: 9286
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_DateTimeOffset_0;

		// Token: 0x04002447 RID: 9287
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Decimal_0;

		// Token: 0x04002448 RID: 9288
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Double_0;

		// Token: 0x04002449 RID: 9289
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Int32_0;

		// Token: 0x0400244A RID: 9290
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Int64_0;

		// Token: 0x0400244B RID: 9291
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Single_0;

		// Token: 0x0400244C RID: 9292
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Object_IXmlNamespaceResolver_0;

		// Token: 0x0400244D RID: 9293
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Object_0;

		// Token: 0x0400244E RID: 9294
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Boolean_Type_0;

		// Token: 0x0400244F RID: 9295
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_DateTime_Type_0;

		// Token: 0x04002450 RID: 9296
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Decimal_Type_0;

		// Token: 0x04002451 RID: 9297
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Double_Type_0;

		// Token: 0x04002452 RID: 9298
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Int32_Type_0;

		// Token: 0x04002453 RID: 9299
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Int64_Type_0;

		// Token: 0x04002454 RID: 9300
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_String_Type_IXmlNamespaceResolver_0;

		// Token: 0x04002455 RID: 9301
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_0;

		// Token: 0x04002456 RID: 9302
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaType_Protected_get_XmlSchemaType_0;

		// Token: 0x04002457 RID: 9303
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Protected_get_XmlTypeCode_0;

		// Token: 0x04002458 RID: 9304
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlTypeName_Protected_get_String_0;

		// Token: 0x04002459 RID: 9305
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultClrType_Protected_get_Type_0;

		// Token: 0x0400245A RID: 9306
		private static readonly IntPtr NativeMethodInfoPtr_IsDerivedFrom_Protected_Static_Boolean_Type_Type_0;

		// Token: 0x0400245B RID: 9307
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidClrMappingException_Protected_Exception_Type_Type_0;

		// Token: 0x0400245C RID: 9308
		private static readonly IntPtr NativeMethodInfoPtr_QNameToString_Protected_Static_String_XmlQualifiedName_0;

		// Token: 0x0400245D RID: 9309
		private static readonly IntPtr NativeMethodInfoPtr_ChangeListType_Protected_Virtual_New_Object_Object_Type_IXmlNamespaceResolver_0;

		// Token: 0x0400245E RID: 9310
		private static readonly IntPtr NativeMethodInfoPtr_StringToBase64Binary_Protected_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x0400245F RID: 9311
		private static readonly IntPtr NativeMethodInfoPtr_StringToDate_Protected_Static_DateTime_String_0;

		// Token: 0x04002460 RID: 9312
		private static readonly IntPtr NativeMethodInfoPtr_StringToDateTime_Protected_Static_DateTime_String_0;

		// Token: 0x04002461 RID: 9313
		private static readonly IntPtr NativeMethodInfoPtr_StringToDayTimeDuration_Protected_Static_TimeSpan_String_0;

		// Token: 0x04002462 RID: 9314
		private static readonly IntPtr NativeMethodInfoPtr_StringToDuration_Protected_Static_TimeSpan_String_0;

		// Token: 0x04002463 RID: 9315
		private static readonly IntPtr NativeMethodInfoPtr_StringToGDay_Protected_Static_DateTime_String_0;

		// Token: 0x04002464 RID: 9316
		private static readonly IntPtr NativeMethodInfoPtr_StringToGMonth_Protected_Static_DateTime_String_0;

		// Token: 0x04002465 RID: 9317
		private static readonly IntPtr NativeMethodInfoPtr_StringToGMonthDay_Protected_Static_DateTime_String_0;

		// Token: 0x04002466 RID: 9318
		private static readonly IntPtr NativeMethodInfoPtr_StringToGYear_Protected_Static_DateTime_String_0;

		// Token: 0x04002467 RID: 9319
		private static readonly IntPtr NativeMethodInfoPtr_StringToGYearMonth_Protected_Static_DateTime_String_0;

		// Token: 0x04002468 RID: 9320
		private static readonly IntPtr NativeMethodInfoPtr_StringToDateOffset_Protected_Static_DateTimeOffset_String_0;

		// Token: 0x04002469 RID: 9321
		private static readonly IntPtr NativeMethodInfoPtr_StringToDateTimeOffset_Protected_Static_DateTimeOffset_String_0;

		// Token: 0x0400246A RID: 9322
		private static readonly IntPtr NativeMethodInfoPtr_StringToGDayOffset_Protected_Static_DateTimeOffset_String_0;

		// Token: 0x0400246B RID: 9323
		private static readonly IntPtr NativeMethodInfoPtr_StringToGMonthOffset_Protected_Static_DateTimeOffset_String_0;

		// Token: 0x0400246C RID: 9324
		private static readonly IntPtr NativeMethodInfoPtr_StringToGMonthDayOffset_Protected_Static_DateTimeOffset_String_0;

		// Token: 0x0400246D RID: 9325
		private static readonly IntPtr NativeMethodInfoPtr_StringToGYearOffset_Protected_Static_DateTimeOffset_String_0;

		// Token: 0x0400246E RID: 9326
		private static readonly IntPtr NativeMethodInfoPtr_StringToGYearMonthOffset_Protected_Static_DateTimeOffset_String_0;

		// Token: 0x0400246F RID: 9327
		private static readonly IntPtr NativeMethodInfoPtr_StringToHexBinary_Protected_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04002470 RID: 9328
		private static readonly IntPtr NativeMethodInfoPtr_StringToQName_Protected_Static_XmlQualifiedName_String_IXmlNamespaceResolver_0;

		// Token: 0x04002471 RID: 9329
		private static readonly IntPtr NativeMethodInfoPtr_StringToTime_Protected_Static_DateTime_String_0;

		// Token: 0x04002472 RID: 9330
		private static readonly IntPtr NativeMethodInfoPtr_StringToTimeOffset_Protected_Static_DateTimeOffset_String_0;

		// Token: 0x04002473 RID: 9331
		private static readonly IntPtr NativeMethodInfoPtr_StringToYearMonthDuration_Protected_Static_TimeSpan_String_0;

		// Token: 0x04002474 RID: 9332
		private static readonly IntPtr NativeMethodInfoPtr_AnyUriToString_Protected_Static_String_Uri_0;

		// Token: 0x04002475 RID: 9333
		private static readonly IntPtr NativeMethodInfoPtr_Base64BinaryToString_Protected_Static_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002476 RID: 9334
		private static readonly IntPtr NativeMethodInfoPtr_DateToString_Protected_Static_String_DateTime_0;

		// Token: 0x04002477 RID: 9335
		private static readonly IntPtr NativeMethodInfoPtr_DateTimeToString_Protected_Static_String_DateTime_0;

		// Token: 0x04002478 RID: 9336
		private static readonly IntPtr NativeMethodInfoPtr_DayTimeDurationToString_Protected_Static_String_TimeSpan_0;

		// Token: 0x04002479 RID: 9337
		private static readonly IntPtr NativeMethodInfoPtr_DurationToString_Protected_Static_String_TimeSpan_0;

		// Token: 0x0400247A RID: 9338
		private static readonly IntPtr NativeMethodInfoPtr_GDayToString_Protected_Static_String_DateTime_0;

		// Token: 0x0400247B RID: 9339
		private static readonly IntPtr NativeMethodInfoPtr_GMonthToString_Protected_Static_String_DateTime_0;

		// Token: 0x0400247C RID: 9340
		private static readonly IntPtr NativeMethodInfoPtr_GMonthDayToString_Protected_Static_String_DateTime_0;

		// Token: 0x0400247D RID: 9341
		private static readonly IntPtr NativeMethodInfoPtr_GYearToString_Protected_Static_String_DateTime_0;

		// Token: 0x0400247E RID: 9342
		private static readonly IntPtr NativeMethodInfoPtr_GYearMonthToString_Protected_Static_String_DateTime_0;

		// Token: 0x0400247F RID: 9343
		private static readonly IntPtr NativeMethodInfoPtr_DateOffsetToString_Protected_Static_String_DateTimeOffset_0;

		// Token: 0x04002480 RID: 9344
		private static readonly IntPtr NativeMethodInfoPtr_DateTimeOffsetToString_Protected_Static_String_DateTimeOffset_0;

		// Token: 0x04002481 RID: 9345
		private static readonly IntPtr NativeMethodInfoPtr_GDayOffsetToString_Protected_Static_String_DateTimeOffset_0;

		// Token: 0x04002482 RID: 9346
		private static readonly IntPtr NativeMethodInfoPtr_GMonthOffsetToString_Protected_Static_String_DateTimeOffset_0;

		// Token: 0x04002483 RID: 9347
		private static readonly IntPtr NativeMethodInfoPtr_GMonthDayOffsetToString_Protected_Static_String_DateTimeOffset_0;

		// Token: 0x04002484 RID: 9348
		private static readonly IntPtr NativeMethodInfoPtr_GYearOffsetToString_Protected_Static_String_DateTimeOffset_0;

		// Token: 0x04002485 RID: 9349
		private static readonly IntPtr NativeMethodInfoPtr_GYearMonthOffsetToString_Protected_Static_String_DateTimeOffset_0;

		// Token: 0x04002486 RID: 9350
		private static readonly IntPtr NativeMethodInfoPtr_QNameToString_Protected_Static_String_XmlQualifiedName_IXmlNamespaceResolver_0;

		// Token: 0x04002487 RID: 9351
		private static readonly IntPtr NativeMethodInfoPtr_TimeToString_Protected_Static_String_DateTime_0;

		// Token: 0x04002488 RID: 9352
		private static readonly IntPtr NativeMethodInfoPtr_TimeOffsetToString_Protected_Static_String_DateTimeOffset_0;

		// Token: 0x04002489 RID: 9353
		private static readonly IntPtr NativeMethodInfoPtr_YearMonthDurationToString_Protected_Static_String_TimeSpan_0;

		// Token: 0x0400248A RID: 9354
		private static readonly IntPtr NativeMethodInfoPtr_DateTimeOffsetToDateTime_Internal_Static_DateTime_DateTimeOffset_0;

		// Token: 0x0400248B RID: 9355
		private static readonly IntPtr NativeMethodInfoPtr_DecimalToInt32_Internal_Static_Int32_Decimal_0;

		// Token: 0x0400248C RID: 9356
		private static readonly IntPtr NativeMethodInfoPtr_DecimalToInt64_Protected_Static_Int64_Decimal_0;

		// Token: 0x0400248D RID: 9357
		private static readonly IntPtr NativeMethodInfoPtr_DecimalToUInt64_Protected_Static_UInt64_Decimal_0;

		// Token: 0x0400248E RID: 9358
		private static readonly IntPtr NativeMethodInfoPtr_Int32ToByte_Protected_Static_Byte_Int32_0;

		// Token: 0x0400248F RID: 9359
		private static readonly IntPtr NativeMethodInfoPtr_Int32ToInt16_Protected_Static_Int16_Int32_0;

		// Token: 0x04002490 RID: 9360
		private static readonly IntPtr NativeMethodInfoPtr_Int32ToSByte_Protected_Static_SByte_Int32_0;

		// Token: 0x04002491 RID: 9361
		private static readonly IntPtr NativeMethodInfoPtr_Int32ToUInt16_Protected_Static_UInt16_Int32_0;

		// Token: 0x04002492 RID: 9362
		private static readonly IntPtr NativeMethodInfoPtr_Int64ToInt32_Protected_Static_Int32_Int64_0;

		// Token: 0x04002493 RID: 9363
		private static readonly IntPtr NativeMethodInfoPtr_Int64ToUInt32_Protected_Static_UInt32_Int64_0;

		// Token: 0x04002494 RID: 9364
		private static readonly IntPtr NativeMethodInfoPtr_UntypedAtomicToDateTime_Protected_Static_DateTime_String_0;

		// Token: 0x04002495 RID: 9365
		private static readonly IntPtr NativeMethodInfoPtr_UntypedAtomicToDateTimeOffset_Protected_Static_DateTimeOffset_String_0;
	}
}
