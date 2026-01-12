using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml.XPath;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001F7 RID: 503
	public sealed class XmlAtomicValue : XPathItem
	{
		// Token: 0x0600272D RID: 10029 RVA: 0x000D31B4 File Offset: 0x000D13B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543142, XrefRangeEnd = 543144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, bool value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x000D322C File Offset: 0x000D142C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 543146, RefRangeEnd = 543148, XrefRangeStart = 543144, XrefRangeEnd = 543146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, DateTime value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x000D32A4 File Offset: 0x000D14A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 543150, RefRangeEnd = 543152, XrefRangeStart = 543148, XrefRangeEnd = 543150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, double value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x000D331C File Offset: 0x000D151C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 543154, RefRangeEnd = 543156, XrefRangeStart = 543152, XrefRangeEnd = 543154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, int value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x000D3394 File Offset: 0x000D1594
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 543158, RefRangeEnd = 543160, XrefRangeStart = 543156, XrefRangeEnd = 543158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, long value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x000D340C File Offset: 0x000D160C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 543177, RefRangeEnd = 543187, XrefRangeStart = 543160, XrefRangeEnd = 543177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, string value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x000D3488 File Offset: 0x000D1688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 543208, RefRangeEnd = 543209, XrefRangeStart = 543187, XrefRangeEnd = 543208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, string value, IXmlNamespaceResolver nsResolver)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_String_IXmlNamespaceResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x000D351C File Offset: 0x000D171C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 543226, RefRangeEnd = 543232, XrefRangeStart = 543209, XrefRangeEnd = 543226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x000D3598 File Offset: 0x000D1798
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 543247, RefRangeEnd = 543250, XrefRangeStart = 543232, XrefRangeEnd = 543247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAtomicValue(XmlSchemaType xmlType, Object value, IXmlNamespaceResolver nsResolver)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Object_IXmlNamespaceResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x000D362C File Offset: 0x000D182C
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object System_ICloneable_Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06002737 RID: 10039 RVA: 0x000D3684 File Offset: 0x000D1884
		public unsafe override XmlSchemaType XmlType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_XmlType_Public_Virtual_get_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr3) : null;
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06002738 RID: 10040 RVA: 0x000D36DC File Offset: 0x000D18DC
		public unsafe override Type ValueType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543250, XrefRangeEnd = 543251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06002739 RID: 10041 RVA: 0x000D3734 File Offset: 0x000D1934
		public unsafe override Object TypedValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543251, XrefRangeEnd = 543252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_TypedValue_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x0600273A RID: 10042 RVA: 0x000D378C File Offset: 0x000D198C
		public unsafe override bool ValueAsBoolean
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543252, XrefRangeEnd = 543253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsBoolean_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x000D37DC File Offset: 0x000D19DC
		public unsafe override DateTime ValueAsDateTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543253, XrefRangeEnd = 543254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsDateTime_Public_Virtual_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x000D382C File Offset: 0x000D1A2C
		public unsafe override double ValueAsDouble
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543254, XrefRangeEnd = 543255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsDouble_Public_Virtual_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x000D387C File Offset: 0x000D1A7C
		public unsafe override int ValueAsInt
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543255, XrefRangeEnd = 543256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsInt_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x000D38CC File Offset: 0x000D1ACC
		public unsafe override long ValueAsLong
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543256, XrefRangeEnd = 543257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsLong_Public_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x000D391C File Offset: 0x000D1B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543257, XrefRangeEnd = 543271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ValueAs(Type type, IXmlNamespaceResolver nsResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_ValueAs_Public_Virtual_Object_Type_IXmlNamespaceResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06002740 RID: 10048 RVA: 0x000D39A4 File Offset: 0x000D1BA4
		public unsafe override string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543271, XrefRangeEnd = 543273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x000D39F0 File Offset: 0x000D1BF0
		[CallerCount(0)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002742 RID: 10050 RVA: 0x000D3A3C File Offset: 0x000D1C3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543273, XrefRangeEnd = 543279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetPrefixFromQName(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NativeMethodInfoPtr_GetPrefixFromQName_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x000D3AA0 File Offset: 0x000D1CA0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlAtomicValue()
		{
			Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlAtomicValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr);
			XmlAtomicValue.NativeFieldInfoPtr_xmlType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, "xmlType");
			XmlAtomicValue.NativeFieldInfoPtr_objVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, "objVal");
			XmlAtomicValue.NativeFieldInfoPtr_clrType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, "clrType");
			XmlAtomicValue.NativeFieldInfoPtr_unionVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, "unionVal");
			XmlAtomicValue.NativeFieldInfoPtr_nsPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, "nsPrefix");
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668444);
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668445);
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668446);
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668447);
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668448);
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668449);
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_String_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668450);
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668451);
			XmlAtomicValue.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Object_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668452);
			XmlAtomicValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668453);
			XmlAtomicValue.NativeMethodInfoPtr_get_XmlType_Public_Virtual_get_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668454);
			XmlAtomicValue.NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668455);
			XmlAtomicValue.NativeMethodInfoPtr_get_TypedValue_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668456);
			XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsBoolean_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668457);
			XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsDateTime_Public_Virtual_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668458);
			XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsDouble_Public_Virtual_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668459);
			XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsInt_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668460);
			XmlAtomicValue.NativeMethodInfoPtr_get_ValueAsLong_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668461);
			XmlAtomicValue.NativeMethodInfoPtr_ValueAs_Public_Virtual_Object_Type_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668462);
			XmlAtomicValue.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668463);
			XmlAtomicValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668464);
			XmlAtomicValue.NativeMethodInfoPtr_GetPrefixFromQName_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, 100668465);
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x000754C8 File Offset: 0x000736C8
		public XmlAtomicValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x000D3CEC File Offset: 0x000D1EEC
		// (set) Token: 0x06002746 RID: 10054 RVA: 0x000D3D20 File Offset: 0x000D1F20
		public unsafe XmlSchemaType xmlType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_xmlType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_xmlType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x000D3D48 File Offset: 0x000D1F48
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x000D3D7C File Offset: 0x000D1F7C
		public unsafe Object objVal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_objVal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_objVal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06002749 RID: 10057 RVA: 0x000D3DA4 File Offset: 0x000D1FA4
		// (set) Token: 0x0600274A RID: 10058 RVA: 0x000D3DCC File Offset: 0x000D1FCC
		public unsafe TypeCode clrType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_clrType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_clrType)) = value;
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x0600274B RID: 10059 RVA: 0x000D3DF0 File Offset: 0x000D1FF0
		// (set) Token: 0x0600274C RID: 10060 RVA: 0x000D3E18 File Offset: 0x000D2018
		public unsafe XmlAtomicValue.Union unionVal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_unionVal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_unionVal)) = value;
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x000D3E3C File Offset: 0x000D203C
		// (set) Token: 0x0600274E RID: 10062 RVA: 0x000D3E70 File Offset: 0x000D2070
		public unsafe XmlAtomicValue.NamespacePrefixForQName nsPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_nsPrefix);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAtomicValue.NamespacePrefixForQName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NativeFieldInfoPtr_nsPrefix), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001EB3 RID: 7859
		private static readonly IntPtr NativeFieldInfoPtr_xmlType;

		// Token: 0x04001EB4 RID: 7860
		private static readonly IntPtr NativeFieldInfoPtr_objVal;

		// Token: 0x04001EB5 RID: 7861
		private static readonly IntPtr NativeFieldInfoPtr_clrType;

		// Token: 0x04001EB6 RID: 7862
		private static readonly IntPtr NativeFieldInfoPtr_unionVal;

		// Token: 0x04001EB7 RID: 7863
		private static readonly IntPtr NativeFieldInfoPtr_nsPrefix;

		// Token: 0x04001EB8 RID: 7864
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Boolean_0;

		// Token: 0x04001EB9 RID: 7865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_DateTime_0;

		// Token: 0x04001EBA RID: 7866
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Double_0;

		// Token: 0x04001EBB RID: 7867
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Int32_0;

		// Token: 0x04001EBC RID: 7868
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Int64_0;

		// Token: 0x04001EBD RID: 7869
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_String_0;

		// Token: 0x04001EBE RID: 7870
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_String_IXmlNamespaceResolver_0;

		// Token: 0x04001EBF RID: 7871
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Object_0;

		// Token: 0x04001EC0 RID: 7872
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaType_Object_IXmlNamespaceResolver_0;

		// Token: 0x04001EC1 RID: 7873
		private static readonly IntPtr NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0;

		// Token: 0x04001EC2 RID: 7874
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlType_Public_Virtual_get_XmlSchemaType_0;

		// Token: 0x04001EC3 RID: 7875
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0;

		// Token: 0x04001EC4 RID: 7876
		private static readonly IntPtr NativeMethodInfoPtr_get_TypedValue_Public_Virtual_get_Object_0;

		// Token: 0x04001EC5 RID: 7877
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueAsBoolean_Public_Virtual_get_Boolean_0;

		// Token: 0x04001EC6 RID: 7878
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueAsDateTime_Public_Virtual_get_DateTime_0;

		// Token: 0x04001EC7 RID: 7879
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueAsDouble_Public_Virtual_get_Double_0;

		// Token: 0x04001EC8 RID: 7880
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueAsInt_Public_Virtual_get_Int32_0;

		// Token: 0x04001EC9 RID: 7881
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueAsLong_Public_Virtual_get_Int64_0;

		// Token: 0x04001ECA RID: 7882
		private static readonly IntPtr NativeMethodInfoPtr_ValueAs_Public_Virtual_Object_Type_IXmlNamespaceResolver_0;

		// Token: 0x04001ECB RID: 7883
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0;

		// Token: 0x04001ECC RID: 7884
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001ECD RID: 7885
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefixFromQName_Private_String_String_0;

		// Token: 0x020001F8 RID: 504
		[StructLayout(2)]
		public struct Union
		{
			// Token: 0x0600274F RID: 10063 RVA: 0x000D3E98 File Offset: 0x000D2098
			// Note: this type is marked as 'beforefieldinit'.
			static Union()
			{
				Il2CppClassPointerStore<XmlAtomicValue.Union>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, "Union");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlAtomicValue.Union>.NativeClassPtr);
				XmlAtomicValue.Union.NativeFieldInfoPtr_boolVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue.Union>.NativeClassPtr, "boolVal");
				XmlAtomicValue.Union.NativeFieldInfoPtr_dblVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue.Union>.NativeClassPtr, "dblVal");
				XmlAtomicValue.Union.NativeFieldInfoPtr_i64Val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue.Union>.NativeClassPtr, "i64Val");
				XmlAtomicValue.Union.NativeFieldInfoPtr_i32Val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue.Union>.NativeClassPtr, "i32Val");
				XmlAtomicValue.Union.NativeFieldInfoPtr_dtVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue.Union>.NativeClassPtr, "dtVal");
			}

			// Token: 0x06002750 RID: 10064 RVA: 0x000D3F27 File Offset: 0x000D2127
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlAtomicValue.Union>.NativeClassPtr, ref this));
			}

			// Token: 0x04001ECE RID: 7886
			private static readonly IntPtr NativeFieldInfoPtr_boolVal;

			// Token: 0x04001ECF RID: 7887
			private static readonly IntPtr NativeFieldInfoPtr_dblVal;

			// Token: 0x04001ED0 RID: 7888
			private static readonly IntPtr NativeFieldInfoPtr_i64Val;

			// Token: 0x04001ED1 RID: 7889
			private static readonly IntPtr NativeFieldInfoPtr_i32Val;

			// Token: 0x04001ED2 RID: 7890
			private static readonly IntPtr NativeFieldInfoPtr_dtVal;

			// Token: 0x04001ED3 RID: 7891
			[FieldOffset(0)]
			[MarshalAs(4)]
			public bool boolVal;

			// Token: 0x04001ED4 RID: 7892
			[FieldOffset(0)]
			public double dblVal;

			// Token: 0x04001ED5 RID: 7893
			[FieldOffset(0)]
			public long i64Val;

			// Token: 0x04001ED6 RID: 7894
			[FieldOffset(0)]
			public int i32Val;

			// Token: 0x04001ED7 RID: 7895
			[FieldOffset(0)]
			public DateTime dtVal;
		}

		// Token: 0x020001F9 RID: 505
		public class NamespacePrefixForQName : Object
		{
			// Token: 0x06002751 RID: 10065 RVA: 0x000D3F3C File Offset: 0x000D213C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 543128, RefRangeEnd = 543131, XrefRangeStart = 543125, XrefRangeEnd = 543128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NamespacePrefixForQName(string prefix, string ns)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NamespacePrefixForQName.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002752 RID: 10066 RVA: 0x000D3FB8 File Offset: 0x000D21B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543131, XrefRangeEnd = 543132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual string LookupNamespace(string prefix)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NamespacePrefixForQName.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06002753 RID: 10067 RVA: 0x000D401C File Offset: 0x000D221C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543132, XrefRangeEnd = 543133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual string LookupPrefix(string namespaceName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NamespacePrefixForQName.NativeMethodInfoPtr_LookupPrefix_Public_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06002754 RID: 10068 RVA: 0x000D4080 File Offset: 0x000D2280
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543133, XrefRangeEnd = 543142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref scope;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAtomicValue.NamespacePrefixForQName.NativeMethodInfoPtr_GetNamespacesInScope_Public_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
				}
			}

			// Token: 0x06002755 RID: 10069 RVA: 0x000D40E8 File Offset: 0x000D22E8
			// Note: this type is marked as 'beforefieldinit'.
			static NamespacePrefixForQName()
			{
				Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlAtomicValue>.NativeClassPtr, "NamespacePrefixForQName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr);
				XmlAtomicValue.NamespacePrefixForQName.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr, "prefix");
				XmlAtomicValue.NamespacePrefixForQName.NativeFieldInfoPtr_ns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr, "ns");
				XmlAtomicValue.NamespacePrefixForQName.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr, 100668466);
				XmlAtomicValue.NamespacePrefixForQName.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr, 100668467);
				XmlAtomicValue.NamespacePrefixForQName.NativeMethodInfoPtr_LookupPrefix_Public_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr, 100668468);
				XmlAtomicValue.NamespacePrefixForQName.NativeMethodInfoPtr_GetNamespacesInScope_Public_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAtomicValue.NamespacePrefixForQName>.NativeClassPtr, 100668469);
			}

			// Token: 0x06002756 RID: 10070 RVA: 0x000021EC File Offset: 0x000003EC
			public NamespacePrefixForQName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D12 RID: 3346
			// (get) Token: 0x06002757 RID: 10071 RVA: 0x000D418C File Offset: 0x000D238C
			// (set) Token: 0x06002758 RID: 10072 RVA: 0x000D41B5 File Offset: 0x000D23B5
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NamespacePrefixForQName.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NamespacePrefixForQName.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000D13 RID: 3347
			// (get) Token: 0x06002759 RID: 10073 RVA: 0x000D41DC File Offset: 0x000D23DC
			// (set) Token: 0x0600275A RID: 10074 RVA: 0x000D4205 File Offset: 0x000D2405
			public unsafe string ns
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NamespacePrefixForQName.NativeFieldInfoPtr_ns);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAtomicValue.NamespacePrefixForQName.NativeFieldInfoPtr_ns), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04001ED8 RID: 7896
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x04001ED9 RID: 7897
			private static readonly IntPtr NativeFieldInfoPtr_ns;

			// Token: 0x04001EDA RID: 7898
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

			// Token: 0x04001EDB RID: 7899
			private static readonly IntPtr NativeMethodInfoPtr_LookupNamespace_Public_Virtual_Final_New_String_String_0;

			// Token: 0x04001EDC RID: 7900
			private static readonly IntPtr NativeMethodInfoPtr_LookupPrefix_Public_Virtual_Final_New_String_String_0;

			// Token: 0x04001EDD RID: 7901
			private static readonly IntPtr NativeMethodInfoPtr_GetNamespacesInScope_Public_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0;
		}
	}
}
