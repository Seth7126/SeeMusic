using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000177 RID: 375
	public class XsdSimpleValue : Object
	{
		// Token: 0x06001CF3 RID: 7411 RVA: 0x0009FCAC File Offset: 0x0009DEAC
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdSimpleValue(XmlSchemaSimpleType st, Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdSimpleValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(st);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdSimpleValue.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaSimpleType_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x0009FD28 File Offset: 0x0009DF28
		public unsafe XmlSchemaSimpleType XmlType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdSimpleValue.NativeMethodInfoPtr_get_XmlType_Public_get_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x0009FD80 File Offset: 0x0009DF80
		public unsafe Object TypedValue
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdSimpleValue.NativeMethodInfoPtr_get_TypedValue_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x0009FDD8 File Offset: 0x0009DFD8
		// Note: this type is marked as 'beforefieldinit'.
		static XsdSimpleValue()
		{
			Il2CppClassPointerStore<XsdSimpleValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XsdSimpleValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XsdSimpleValue>.NativeClassPtr);
			XsdSimpleValue.NativeFieldInfoPtr_xmlType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdSimpleValue>.NativeClassPtr, "xmlType");
			XsdSimpleValue.NativeFieldInfoPtr_typedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdSimpleValue>.NativeClassPtr, "typedValue");
			XsdSimpleValue.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaSimpleType_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdSimpleValue>.NativeClassPtr, 100667297);
			XsdSimpleValue.NativeMethodInfoPtr_get_XmlType_Public_get_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdSimpleValue>.NativeClassPtr, 100667298);
			XsdSimpleValue.NativeMethodInfoPtr_get_TypedValue_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdSimpleValue>.NativeClassPtr, 100667299);
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x000021EC File Offset: 0x000003EC
		public XsdSimpleValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x0009FE6C File Offset: 0x0009E06C
		// (set) Token: 0x06001CF9 RID: 7417 RVA: 0x0009FEA0 File Offset: 0x0009E0A0
		public unsafe XmlSchemaSimpleType xmlType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdSimpleValue.NativeFieldInfoPtr_xmlType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdSimpleValue.NativeFieldInfoPtr_xmlType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06001CFA RID: 7418 RVA: 0x0009FEC8 File Offset: 0x0009E0C8
		// (set) Token: 0x06001CFB RID: 7419 RVA: 0x0009FEFC File Offset: 0x0009E0FC
		public unsafe Object typedValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdSimpleValue.NativeFieldInfoPtr_typedValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdSimpleValue.NativeFieldInfoPtr_typedValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001729 RID: 5929
		private static readonly IntPtr NativeFieldInfoPtr_xmlType;

		// Token: 0x0400172A RID: 5930
		private static readonly IntPtr NativeFieldInfoPtr_typedValue;

		// Token: 0x0400172B RID: 5931
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaSimpleType_Object_0;

		// Token: 0x0400172C RID: 5932
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlType_Public_get_XmlSchemaSimpleType_0;

		// Token: 0x0400172D RID: 5933
		private static readonly IntPtr NativeMethodInfoPtr_get_TypedValue_Public_get_Object_0;
	}
}
