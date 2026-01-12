using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001BD RID: 445
	public class FacetsChecker : Object
	{
		// Token: 0x06002077 RID: 8311 RVA: 0x000B106C File Offset: 0x000AF26C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 527529, XrefRangeEnd = 527542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckLexicalFacets(ref string parseString, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(parseString);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckLexicalFacets_Internal_Virtual_New_Exception_byref_String_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			parseString = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr4) : null;
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000B1114 File Offset: 0x000AF314
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(Object value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Object_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000B11A4 File Offset: 0x000AF3A4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(Decimal value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Decimal_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000B1230 File Offset: 0x000AF430
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(long value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int64_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x000B12BC File Offset: 0x000AF4BC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(int value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int32_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x000B1348 File Offset: 0x000AF548
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(short value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int16_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000B13D4 File Offset: 0x000AF5D4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_DateTime_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000B1460 File Offset: 0x000AF660
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(double value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Double_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000B14EC File Offset: 0x000AF6EC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(float value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Single_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000B1578 File Offset: 0x000AF778
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(string value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_String_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x000B1608 File Offset: 0x000AF808
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(Il2CppStructArray<byte> value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Il2CppStructArray_1_Byte_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x000B1698 File Offset: 0x000AF898
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_TimeSpan_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x000B1724 File Offset: 0x000AF924
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_XmlQualifiedName_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000B17B4 File Offset: 0x000AF9B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 527544, RefRangeEnd = 527545, XrefRangeStart = 527542, XrefRangeEnd = 527544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckWhitespaceFacets(ref string s, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(s);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.NativeMethodInfoPtr_CheckWhitespaceFacets_Internal_Void_byref_String_XmlSchemaDatatype_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			s = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000B1840 File Offset: 0x000AFA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 527545, XrefRangeEnd = 527558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception CheckPatternFacets(RestrictionFacets restriction, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(restriction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.NativeMethodInfoPtr_CheckPatternFacets_Internal_Exception_RestrictionFacets_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000B18C8 File Offset: 0x000AFAC8
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MatchEnumeration(Object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumeration);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_MatchEnumeration_Internal_Virtual_New_Boolean_Object_ArrayList_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000B196C File Offset: 0x000AFB6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 527558, XrefRangeEnd = 527654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual RestrictionFacets ConstructRestriction(DatatypeImplementation datatype, XmlSchemaObjectCollection facets, XmlNameTable nameTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(facets);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FacetsChecker.NativeMethodInfoPtr_ConstructRestriction_Internal_Virtual_New_RestrictionFacets_DatatypeImplementation_XmlSchemaObjectCollection_XmlNameTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RestrictionFacets>(intPtr3) : null;
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x000B1A14 File Offset: 0x000AFC14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 527654, XrefRangeEnd = 527664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Power(int x, int y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.NativeMethodInfoPtr_Power_Internal_Static_Decimal_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x000B1A7C File Offset: 0x000AFC7C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FacetsChecker()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x000B1AC8 File Offset: 0x000AFCC8
		// Note: this type is marked as 'beforefieldinit'.
		static FacetsChecker()
		{
			Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "FacetsChecker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr);
			FacetsChecker.NativeMethodInfoPtr_CheckLexicalFacets_Internal_Virtual_New_Exception_byref_String_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667727);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Object_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667728);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Decimal_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667729);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int64_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667730);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int32_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667731);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int16_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667732);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_DateTime_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667733);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Double_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667734);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Single_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667735);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_String_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667736);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Il2CppStructArray_1_Byte_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667737);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_TimeSpan_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667738);
			FacetsChecker.NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_XmlQualifiedName_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667739);
			FacetsChecker.NativeMethodInfoPtr_CheckWhitespaceFacets_Internal_Void_byref_String_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667740);
			FacetsChecker.NativeMethodInfoPtr_CheckPatternFacets_Internal_Exception_RestrictionFacets_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667741);
			FacetsChecker.NativeMethodInfoPtr_MatchEnumeration_Internal_Virtual_New_Boolean_Object_ArrayList_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667742);
			FacetsChecker.NativeMethodInfoPtr_ConstructRestriction_Internal_Virtual_New_RestrictionFacets_DatatypeImplementation_XmlSchemaObjectCollection_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667743);
			FacetsChecker.NativeMethodInfoPtr_Power_Internal_Static_Decimal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667744);
			FacetsChecker.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, 100667745);
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x000021EC File Offset: 0x000003EC
		public FacetsChecker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001980 RID: 6528
		private static readonly IntPtr NativeMethodInfoPtr_CheckLexicalFacets_Internal_Virtual_New_Exception_byref_String_XmlSchemaDatatype_0;

		// Token: 0x04001981 RID: 6529
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Object_XmlSchemaDatatype_0;

		// Token: 0x04001982 RID: 6530
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Decimal_XmlSchemaDatatype_0;

		// Token: 0x04001983 RID: 6531
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int64_XmlSchemaDatatype_0;

		// Token: 0x04001984 RID: 6532
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int32_XmlSchemaDatatype_0;

		// Token: 0x04001985 RID: 6533
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Int16_XmlSchemaDatatype_0;

		// Token: 0x04001986 RID: 6534
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_DateTime_XmlSchemaDatatype_0;

		// Token: 0x04001987 RID: 6535
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Double_XmlSchemaDatatype_0;

		// Token: 0x04001988 RID: 6536
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Single_XmlSchemaDatatype_0;

		// Token: 0x04001989 RID: 6537
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_String_XmlSchemaDatatype_0;

		// Token: 0x0400198A RID: 6538
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_Il2CppStructArray_1_Byte_XmlSchemaDatatype_0;

		// Token: 0x0400198B RID: 6539
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_TimeSpan_XmlSchemaDatatype_0;

		// Token: 0x0400198C RID: 6540
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueFacets_Internal_Virtual_New_Exception_XmlQualifiedName_XmlSchemaDatatype_0;

		// Token: 0x0400198D RID: 6541
		private static readonly IntPtr NativeMethodInfoPtr_CheckWhitespaceFacets_Internal_Void_byref_String_XmlSchemaDatatype_0;

		// Token: 0x0400198E RID: 6542
		private static readonly IntPtr NativeMethodInfoPtr_CheckPatternFacets_Internal_Exception_RestrictionFacets_String_0;

		// Token: 0x0400198F RID: 6543
		private static readonly IntPtr NativeMethodInfoPtr_MatchEnumeration_Internal_Virtual_New_Boolean_Object_ArrayList_XmlSchemaDatatype_0;

		// Token: 0x04001990 RID: 6544
		private static readonly IntPtr NativeMethodInfoPtr_ConstructRestriction_Internal_Virtual_New_RestrictionFacets_DatatypeImplementation_XmlSchemaObjectCollection_XmlNameTable_0;

		// Token: 0x04001991 RID: 6545
		private static readonly IntPtr NativeMethodInfoPtr_Power_Internal_Static_Decimal_Int32_Int32_0;

		// Token: 0x04001992 RID: 6546
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x020001BE RID: 446
		public sealed class FacetsCompiler : ValueType
		{
			// Token: 0x0600208C RID: 8332 RVA: 0x000B1C74 File Offset: 0x000AFE74
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527124, RefRangeEnd = 527125, XrefRangeStart = 527101, XrefRangeEnd = 527124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FacetsCompiler(DatatypeImplementation baseDatatype, RestrictionFacets restriction)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseDatatype);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(restriction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr__ctor_Public_Void_DatatypeImplementation_RestrictionFacets_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600208D RID: 8333 RVA: 0x000B1CF4 File Offset: 0x000AFEF4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527151, RefRangeEnd = 527152, XrefRangeStart = 527125, XrefRangeEnd = 527151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileLengthFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileLengthFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600208E RID: 8334 RVA: 0x000B1D54 File Offset: 0x000AFF54
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527178, RefRangeEnd = 527179, XrefRangeStart = 527152, XrefRangeEnd = 527178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileMinLengthFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMinLengthFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600208F RID: 8335 RVA: 0x000B1DB4 File Offset: 0x000AFFB4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527205, RefRangeEnd = 527206, XrefRangeStart = 527179, XrefRangeEnd = 527205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileMaxLengthFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMaxLengthFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002090 RID: 8336 RVA: 0x000B1E14 File Offset: 0x000B0014
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527229, RefRangeEnd = 527230, XrefRangeStart = 527206, XrefRangeEnd = 527229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompilePatternFacet(XmlSchemaPatternFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompilePatternFacet_Internal_Void_XmlSchemaPatternFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002091 RID: 8337 RVA: 0x000B1E74 File Offset: 0x000B0074
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527246, RefRangeEnd = 527247, XrefRangeStart = 527230, XrefRangeEnd = 527246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileEnumerationFacet(XmlSchemaFacet facet, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsmgr);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileEnumerationFacet_Internal_Void_XmlSchemaFacet_IXmlNamespaceResolver_XmlNameTable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002092 RID: 8338 RVA: 0x000B1F04 File Offset: 0x000B0104
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 527247, XrefRangeEnd = 527276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileWhitespaceFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileWhitespaceFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002093 RID: 8339 RVA: 0x000B1F64 File Offset: 0x000B0164
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527292, RefRangeEnd = 527293, XrefRangeStart = 527276, XrefRangeEnd = 527292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileMaxInclusiveFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMaxInclusiveFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002094 RID: 8340 RVA: 0x000B1FC4 File Offset: 0x000B01C4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527309, RefRangeEnd = 527310, XrefRangeStart = 527293, XrefRangeEnd = 527309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileMaxExclusiveFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMaxExclusiveFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002095 RID: 8341 RVA: 0x000B2024 File Offset: 0x000B0224
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527326, RefRangeEnd = 527327, XrefRangeStart = 527310, XrefRangeEnd = 527326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileMinInclusiveFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMinInclusiveFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002096 RID: 8342 RVA: 0x000B2084 File Offset: 0x000B0284
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527343, RefRangeEnd = 527344, XrefRangeStart = 527327, XrefRangeEnd = 527343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileMinExclusiveFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMinExclusiveFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002097 RID: 8343 RVA: 0x000B20E4 File Offset: 0x000B02E4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527377, RefRangeEnd = 527378, XrefRangeStart = 527344, XrefRangeEnd = 527377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileTotalDigitsFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileTotalDigitsFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002098 RID: 8344 RVA: 0x000B2144 File Offset: 0x000B0344
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527399, RefRangeEnd = 527400, XrefRangeStart = 527378, XrefRangeEnd = 527399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileFractionDigitsFacet(XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileFractionDigitsFacet_Internal_Void_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002099 RID: 8345 RVA: 0x000B21A4 File Offset: 0x000B03A4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527422, RefRangeEnd = 527423, XrefRangeStart = 527400, XrefRangeEnd = 527422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void FinishFacetCompile()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_FinishFacetCompile_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600209A RID: 8346 RVA: 0x000B21EC File Offset: 0x000B03EC
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 527426, RefRangeEnd = 527430, XrefRangeStart = 527423, XrefRangeEnd = 527426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CheckValue(Object value, XmlSchemaFacet facet)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(facet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CheckValue_Private_Void_Object_XmlSchemaFacet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600209B RID: 8347 RVA: 0x000B2264 File Offset: 0x000B0464
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527434, RefRangeEnd = 527435, XrefRangeStart = 527430, XrefRangeEnd = 527434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CompileFacetCombinations()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileFacetCombinations_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600209C RID: 8348 RVA: 0x000B22AC File Offset: 0x000B04AC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527467, RefRangeEnd = 527468, XrefRangeStart = 527435, XrefRangeEnd = 527467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CopyFacetsFromBaseType()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CopyFacetsFromBaseType_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600209D RID: 8349 RVA: 0x000B22F4 File Offset: 0x000B04F4
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 527468, RefRangeEnd = 527478, XrefRangeStart = 527468, XrefRangeEnd = 527468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ParseFacetValue(XmlSchemaDatatype datatype, XmlSchemaFacet facet, string code, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(datatype);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(facet);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(code);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsmgr);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_ParseFacetValue_Private_Object_XmlSchemaDatatype_XmlSchemaFacet_String_IXmlNamespaceResolver_XmlNameTable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0600209E RID: 8350 RVA: 0x000B23C8 File Offset: 0x000B05C8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 527506, RefRangeEnd = 527507, XrefRangeStart = 527478, XrefRangeEnd = 527506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static string Preprocess(string pattern)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_Preprocess_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600209F RID: 8351 RVA: 0x000B241C File Offset: 0x000B061C
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 527507, RefRangeEnd = 527519, XrefRangeStart = 527507, XrefRangeEnd = 527507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CheckProhibitedFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(errorCode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CheckProhibitedFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020A0 RID: 8352 RVA: 0x000B24A8 File Offset: 0x000B06A8
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 527519, RefRangeEnd = 527529, XrefRangeStart = 527519, XrefRangeEnd = 527519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CheckDupFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(errorCode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CheckDupFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020A1 RID: 8353 RVA: 0x000B2534 File Offset: 0x000B0734
			[CallerCount(0)]
			public unsafe void SetFlag(XmlSchemaFacet facet, RestrictionFlags flag)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(facet);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_SetFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020A2 RID: 8354 RVA: 0x000B25A8 File Offset: 0x000B07A8
			[CallerCount(0)]
			public unsafe void SetFlag(RestrictionFlags flag)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref flag;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_SetFlag_Private_Void_RestrictionFlags_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060020A3 RID: 8355 RVA: 0x000B2604 File Offset: 0x000B0804
			// Note: this type is marked as 'beforefieldinit'.
			static FacetsCompiler()
			{
				Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FacetsChecker>.NativeClassPtr, "FacetsCompiler");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr);
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_datatype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "datatype");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_derivedRestriction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "derivedRestriction");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_baseFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "baseFlags");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_baseFixedFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "baseFixedFlags");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_validRestrictionFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "validRestrictionFlags");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_nonNegativeInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "nonNegativeInt");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_builtInType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "builtInType");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_builtInEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "builtInEnum");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_firstPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "firstPattern");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_regStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "regStr");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_pattern_facet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "pattern_facet");
				FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_c_map = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "c_map");
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr__ctor_Public_Void_DatatypeImplementation_RestrictionFacets_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667746);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileLengthFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667747);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMinLengthFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667748);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMaxLengthFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667749);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompilePatternFacet_Internal_Void_XmlSchemaPatternFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667750);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileEnumerationFacet_Internal_Void_XmlSchemaFacet_IXmlNamespaceResolver_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667751);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileWhitespaceFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667752);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMaxInclusiveFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667753);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMaxExclusiveFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667754);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMinInclusiveFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667755);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileMinExclusiveFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667756);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileTotalDigitsFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667757);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileFractionDigitsFacet_Internal_Void_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667758);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_FinishFacetCompile_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667759);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CheckValue_Private_Void_Object_XmlSchemaFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667760);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CompileFacetCombinations_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667761);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CopyFacetsFromBaseType_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667762);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_ParseFacetValue_Private_Object_XmlSchemaDatatype_XmlSchemaFacet_String_IXmlNamespaceResolver_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667763);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_Preprocess_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667764);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CheckProhibitedFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667765);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_CheckDupFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667766);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_SetFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667767);
				FacetsChecker.FacetsCompiler.NativeMethodInfoPtr_SetFlag_Private_Void_RestrictionFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, 100667768);
			}

			// Token: 0x060020A4 RID: 8356 RVA: 0x0000A113 File Offset: 0x00008313
			public FacetsCompiler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060020A5 RID: 8357 RVA: 0x000B28EB File Offset: 0x000B0AEB
			public FacetsCompiler()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr))
			{
			}

			// Token: 0x17000AD0 RID: 2768
			// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000B2900 File Offset: 0x000B0B00
			// (set) Token: 0x060020A7 RID: 8359 RVA: 0x000B2934 File Offset: 0x000B0B34
			public unsafe DatatypeImplementation datatype
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_datatype);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_datatype), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD1 RID: 2769
			// (get) Token: 0x060020A8 RID: 8360 RVA: 0x000B295C File Offset: 0x000B0B5C
			// (set) Token: 0x060020A9 RID: 8361 RVA: 0x000B2990 File Offset: 0x000B0B90
			public unsafe RestrictionFacets derivedRestriction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_derivedRestriction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RestrictionFacets>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_derivedRestriction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD2 RID: 2770
			// (get) Token: 0x060020AA RID: 8362 RVA: 0x000B29B8 File Offset: 0x000B0BB8
			// (set) Token: 0x060020AB RID: 8363 RVA: 0x000B29E0 File Offset: 0x000B0BE0
			public unsafe RestrictionFlags baseFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_baseFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_baseFlags)) = value;
				}
			}

			// Token: 0x17000AD3 RID: 2771
			// (get) Token: 0x060020AC RID: 8364 RVA: 0x000B2A04 File Offset: 0x000B0C04
			// (set) Token: 0x060020AD RID: 8365 RVA: 0x000B2A2C File Offset: 0x000B0C2C
			public unsafe RestrictionFlags baseFixedFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_baseFixedFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_baseFixedFlags)) = value;
				}
			}

			// Token: 0x17000AD4 RID: 2772
			// (get) Token: 0x060020AE RID: 8366 RVA: 0x000B2A50 File Offset: 0x000B0C50
			// (set) Token: 0x060020AF RID: 8367 RVA: 0x000B2A78 File Offset: 0x000B0C78
			public unsafe RestrictionFlags validRestrictionFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_validRestrictionFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_validRestrictionFlags)) = value;
				}
			}

			// Token: 0x17000AD5 RID: 2773
			// (get) Token: 0x060020B0 RID: 8368 RVA: 0x000B2A9C File Offset: 0x000B0C9C
			// (set) Token: 0x060020B1 RID: 8369 RVA: 0x000B2AD0 File Offset: 0x000B0CD0
			public unsafe XmlSchemaDatatype nonNegativeInt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_nonNegativeInt);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_nonNegativeInt), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD6 RID: 2774
			// (get) Token: 0x060020B2 RID: 8370 RVA: 0x000B2AF8 File Offset: 0x000B0CF8
			// (set) Token: 0x060020B3 RID: 8371 RVA: 0x000B2B2C File Offset: 0x000B0D2C
			public unsafe XmlSchemaDatatype builtInType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_builtInType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_builtInType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD7 RID: 2775
			// (get) Token: 0x060020B4 RID: 8372 RVA: 0x000B2B54 File Offset: 0x000B0D54
			// (set) Token: 0x060020B5 RID: 8373 RVA: 0x000B2B7C File Offset: 0x000B0D7C
			public unsafe XmlTypeCode builtInEnum
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_builtInEnum);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_builtInEnum)) = value;
				}
			}

			// Token: 0x17000AD8 RID: 2776
			// (get) Token: 0x060020B6 RID: 8374 RVA: 0x000B2BA0 File Offset: 0x000B0DA0
			// (set) Token: 0x060020B7 RID: 8375 RVA: 0x000B2BC8 File Offset: 0x000B0DC8
			public unsafe bool firstPattern
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_firstPattern);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_firstPattern)) = value;
				}
			}

			// Token: 0x17000AD9 RID: 2777
			// (get) Token: 0x060020B8 RID: 8376 RVA: 0x000B2BEC File Offset: 0x000B0DEC
			// (set) Token: 0x060020B9 RID: 8377 RVA: 0x000B2C20 File Offset: 0x000B0E20
			public unsafe StringBuilder regStr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_regStr);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_regStr), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000ADA RID: 2778
			// (get) Token: 0x060020BA RID: 8378 RVA: 0x000B2C48 File Offset: 0x000B0E48
			// (set) Token: 0x060020BB RID: 8379 RVA: 0x000B2C7C File Offset: 0x000B0E7C
			public unsafe XmlSchemaPatternFacet pattern_facet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_pattern_facet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaPatternFacet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_pattern_facet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000ADB RID: 2779
			// (get) Token: 0x060020BC RID: 8380 RVA: 0x000B2CA4 File Offset: 0x000B0EA4
			// (set) Token: 0x060020BD RID: 8381 RVA: 0x000B2CCF File Offset: 0x000B0ECF
			public unsafe static Il2CppReferenceArray<FacetsChecker.FacetsCompiler.Map> c_map
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_c_map, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FacetsChecker.FacetsCompiler.Map>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FacetsChecker.FacetsCompiler.NativeFieldInfoPtr_c_map, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001993 RID: 6547
			private static readonly IntPtr NativeFieldInfoPtr_datatype;

			// Token: 0x04001994 RID: 6548
			private static readonly IntPtr NativeFieldInfoPtr_derivedRestriction;

			// Token: 0x04001995 RID: 6549
			private static readonly IntPtr NativeFieldInfoPtr_baseFlags;

			// Token: 0x04001996 RID: 6550
			private static readonly IntPtr NativeFieldInfoPtr_baseFixedFlags;

			// Token: 0x04001997 RID: 6551
			private static readonly IntPtr NativeFieldInfoPtr_validRestrictionFlags;

			// Token: 0x04001998 RID: 6552
			private static readonly IntPtr NativeFieldInfoPtr_nonNegativeInt;

			// Token: 0x04001999 RID: 6553
			private static readonly IntPtr NativeFieldInfoPtr_builtInType;

			// Token: 0x0400199A RID: 6554
			private static readonly IntPtr NativeFieldInfoPtr_builtInEnum;

			// Token: 0x0400199B RID: 6555
			private static readonly IntPtr NativeFieldInfoPtr_firstPattern;

			// Token: 0x0400199C RID: 6556
			private static readonly IntPtr NativeFieldInfoPtr_regStr;

			// Token: 0x0400199D RID: 6557
			private static readonly IntPtr NativeFieldInfoPtr_pattern_facet;

			// Token: 0x0400199E RID: 6558
			private static readonly IntPtr NativeFieldInfoPtr_c_map;

			// Token: 0x0400199F RID: 6559
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DatatypeImplementation_RestrictionFacets_0;

			// Token: 0x040019A0 RID: 6560
			private static readonly IntPtr NativeMethodInfoPtr_CompileLengthFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019A1 RID: 6561
			private static readonly IntPtr NativeMethodInfoPtr_CompileMinLengthFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019A2 RID: 6562
			private static readonly IntPtr NativeMethodInfoPtr_CompileMaxLengthFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019A3 RID: 6563
			private static readonly IntPtr NativeMethodInfoPtr_CompilePatternFacet_Internal_Void_XmlSchemaPatternFacet_0;

			// Token: 0x040019A4 RID: 6564
			private static readonly IntPtr NativeMethodInfoPtr_CompileEnumerationFacet_Internal_Void_XmlSchemaFacet_IXmlNamespaceResolver_XmlNameTable_0;

			// Token: 0x040019A5 RID: 6565
			private static readonly IntPtr NativeMethodInfoPtr_CompileWhitespaceFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019A6 RID: 6566
			private static readonly IntPtr NativeMethodInfoPtr_CompileMaxInclusiveFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019A7 RID: 6567
			private static readonly IntPtr NativeMethodInfoPtr_CompileMaxExclusiveFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019A8 RID: 6568
			private static readonly IntPtr NativeMethodInfoPtr_CompileMinInclusiveFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019A9 RID: 6569
			private static readonly IntPtr NativeMethodInfoPtr_CompileMinExclusiveFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019AA RID: 6570
			private static readonly IntPtr NativeMethodInfoPtr_CompileTotalDigitsFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019AB RID: 6571
			private static readonly IntPtr NativeMethodInfoPtr_CompileFractionDigitsFacet_Internal_Void_XmlSchemaFacet_0;

			// Token: 0x040019AC RID: 6572
			private static readonly IntPtr NativeMethodInfoPtr_FinishFacetCompile_Internal_Void_0;

			// Token: 0x040019AD RID: 6573
			private static readonly IntPtr NativeMethodInfoPtr_CheckValue_Private_Void_Object_XmlSchemaFacet_0;

			// Token: 0x040019AE RID: 6574
			private static readonly IntPtr NativeMethodInfoPtr_CompileFacetCombinations_Internal_Void_0;

			// Token: 0x040019AF RID: 6575
			private static readonly IntPtr NativeMethodInfoPtr_CopyFacetsFromBaseType_Private_Void_0;

			// Token: 0x040019B0 RID: 6576
			private static readonly IntPtr NativeMethodInfoPtr_ParseFacetValue_Private_Object_XmlSchemaDatatype_XmlSchemaFacet_String_IXmlNamespaceResolver_XmlNameTable_0;

			// Token: 0x040019B1 RID: 6577
			private static readonly IntPtr NativeMethodInfoPtr_Preprocess_Private_Static_String_String_0;

			// Token: 0x040019B2 RID: 6578
			private static readonly IntPtr NativeMethodInfoPtr_CheckProhibitedFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_String_0;

			// Token: 0x040019B3 RID: 6579
			private static readonly IntPtr NativeMethodInfoPtr_CheckDupFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_String_0;

			// Token: 0x040019B4 RID: 6580
			private static readonly IntPtr NativeMethodInfoPtr_SetFlag_Private_Void_XmlSchemaFacet_RestrictionFlags_0;

			// Token: 0x040019B5 RID: 6581
			private static readonly IntPtr NativeMethodInfoPtr_SetFlag_Private_Void_RestrictionFlags_0;

			// Token: 0x020001BF RID: 447
			public sealed class Map : ValueType
			{
				// Token: 0x060020BE RID: 8382 RVA: 0x000B2CE4 File Offset: 0x000B0EE4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 527100, XrefRangeEnd = 527101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Map(char m, string r)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler.Map>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref m;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(r);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FacetsChecker.FacetsCompiler.Map.NativeMethodInfoPtr__ctor_Internal_Void_Char_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060020BF RID: 8383 RVA: 0x000B2D60 File Offset: 0x000B0F60
				// Note: this type is marked as 'beforefieldinit'.
				static Map()
				{
					Il2CppClassPointerStore<FacetsChecker.FacetsCompiler.Map>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler>.NativeClassPtr, "Map");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler.Map>.NativeClassPtr);
					FacetsChecker.FacetsCompiler.Map.NativeFieldInfoPtr_match = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler.Map>.NativeClassPtr, "match");
					FacetsChecker.FacetsCompiler.Map.NativeFieldInfoPtr_replacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler.Map>.NativeClassPtr, "replacement");
					FacetsChecker.FacetsCompiler.Map.NativeMethodInfoPtr__ctor_Internal_Void_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler.Map>.NativeClassPtr, 100667770);
				}

				// Token: 0x060020C0 RID: 8384 RVA: 0x0000A113 File Offset: 0x00008313
				public Map(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x060020C1 RID: 8385 RVA: 0x000B2DC7 File Offset: 0x000B0FC7
				public Map()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FacetsChecker.FacetsCompiler.Map>.NativeClassPtr))
				{
				}

				// Token: 0x17000ADC RID: 2780
				// (get) Token: 0x060020C2 RID: 8386 RVA: 0x000B2DDC File Offset: 0x000B0FDC
				// (set) Token: 0x060020C3 RID: 8387 RVA: 0x000B2E04 File Offset: 0x000B1004
				public unsafe char match
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.Map.NativeFieldInfoPtr_match);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.Map.NativeFieldInfoPtr_match)) = value;
					}
				}

				// Token: 0x17000ADD RID: 2781
				// (get) Token: 0x060020C4 RID: 8388 RVA: 0x000B2E28 File Offset: 0x000B1028
				// (set) Token: 0x060020C5 RID: 8389 RVA: 0x000B2E51 File Offset: 0x000B1051
				public unsafe string replacement
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.Map.NativeFieldInfoPtr_replacement);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FacetsChecker.FacetsCompiler.Map.NativeFieldInfoPtr_replacement), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x040019B6 RID: 6582
				private static readonly IntPtr NativeFieldInfoPtr_match;

				// Token: 0x040019B7 RID: 6583
				private static readonly IntPtr NativeFieldInfoPtr_replacement;

				// Token: 0x040019B8 RID: 6584
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Char_String_0;
			}
		}
	}
}
