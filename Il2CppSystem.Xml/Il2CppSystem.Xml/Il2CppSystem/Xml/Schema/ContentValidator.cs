using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200016F RID: 367
	public class ContentValidator : Object
	{
		// Token: 0x06001C5E RID: 7262 RVA: 0x0009C9C4 File Offset: 0x0009ABC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524044, XrefRangeEnd = 524045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContentValidator(XmlSchemaContentType contentType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref contentType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentValidator.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x0009CA24 File Offset: 0x0009AC24
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 524046, RefRangeEnd = 524050, XrefRangeStart = 524045, XrefRangeEnd = 524046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContentValidator(XmlSchemaContentType contentType, bool isOpen, bool isEmptiable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref contentType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isOpen;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isEmptiable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentValidator.NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaContentType_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x0009CAA8 File Offset: 0x0009ACA8
		public unsafe XmlSchemaContentType ContentType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentValidator.NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x0009CAF8 File Offset: 0x0009ACF8
		public unsafe bool PreserveWhitespace
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 524050, RefRangeEnd = 524053, XrefRangeStart = 524050, XrefRangeEnd = 524050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentValidator.NativeMethodInfoPtr_get_PreserveWhitespace_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x0009CB48 File Offset: 0x0009AD48
		public unsafe virtual bool IsEmptiable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentValidator.NativeMethodInfoPtr_get_IsEmptiable_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001C63 RID: 7267 RVA: 0x0009CBA4 File Offset: 0x0009ADA4
		// (set) Token: 0x06001C64 RID: 7268 RVA: 0x0009CBF4 File Offset: 0x0009ADF4
		public unsafe bool IsOpen
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 524053, RefRangeEnd = 524059, XrefRangeStart = 524053, XrefRangeEnd = 524053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentValidator.NativeMethodInfoPtr_get_IsOpen_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentValidator.NativeMethodInfoPtr_set_IsOpen_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x0009CC48 File Offset: 0x0009AE48
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitValidation(ValidationState context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentValidator.NativeMethodInfoPtr_InitValidation_Public_Virtual_New_Void_ValidationState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x0009CCAC File Offset: 0x0009AEAC
		[CallerCount(0)]
		public unsafe virtual Object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentValidator.NativeMethodInfoPtr_ValidateElement_Public_Virtual_New_Object_XmlQualifiedName_ValidationState_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x0009CD50 File Offset: 0x0009AF50
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CompleteValidation(ValidationState context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentValidator.NativeMethodInfoPtr_CompleteValidation_Public_Virtual_New_Boolean_ValidationState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x0009CDC4 File Offset: 0x0009AFC4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRequiredOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentValidator.NativeMethodInfoPtr_ExpectedElements_Public_Virtual_New_ArrayList_ValidationState_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x0009CE50 File Offset: 0x0009B050
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRequiredOnly;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentValidator.NativeMethodInfoPtr_ExpectedParticles_Public_Virtual_New_ArrayList_ValidationState_Boolean_XmlSchemaSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x0009CEF4 File Offset: 0x0009B0F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 524063, RefRangeEnd = 524067, XrefRangeStart = 524059, XrefRangeEnd = 524063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particles);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentValidator.NativeMethodInfoPtr_AddParticleToExpected_Public_Static_Void_XmlSchemaParticle_XmlSchemaSet_ArrayList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x0009CF70 File Offset: 0x0009B170
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 524076, RefRangeEnd = 524077, XrefRangeStart = 524067, XrefRangeEnd = 524076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles, bool global)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particles);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref global;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentValidator.NativeMethodInfoPtr_AddParticleToExpected_Public_Static_Void_XmlSchemaParticle_XmlSchemaSet_ArrayList_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x0009D000 File Offset: 0x0009B200
		// Note: this type is marked as 'beforefieldinit'.
		static ContentValidator()
		{
			Il2CppClassPointerStore<ContentValidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ContentValidator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr);
			ContentValidator.NativeFieldInfoPtr_contentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, "contentType");
			ContentValidator.NativeFieldInfoPtr_isOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, "isOpen");
			ContentValidator.NativeFieldInfoPtr_isEmptiable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, "isEmptiable");
			ContentValidator.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, "Empty");
			ContentValidator.NativeFieldInfoPtr_TextOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, "TextOnly");
			ContentValidator.NativeFieldInfoPtr_Mixed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, "Mixed");
			ContentValidator.NativeFieldInfoPtr_Any = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, "Any");
			ContentValidator.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667230);
			ContentValidator.NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaContentType_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667231);
			ContentValidator.NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667232);
			ContentValidator.NativeMethodInfoPtr_get_PreserveWhitespace_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667233);
			ContentValidator.NativeMethodInfoPtr_get_IsEmptiable_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667234);
			ContentValidator.NativeMethodInfoPtr_get_IsOpen_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667235);
			ContentValidator.NativeMethodInfoPtr_set_IsOpen_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667236);
			ContentValidator.NativeMethodInfoPtr_InitValidation_Public_Virtual_New_Void_ValidationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667237);
			ContentValidator.NativeMethodInfoPtr_ValidateElement_Public_Virtual_New_Object_XmlQualifiedName_ValidationState_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667238);
			ContentValidator.NativeMethodInfoPtr_CompleteValidation_Public_Virtual_New_Boolean_ValidationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667239);
			ContentValidator.NativeMethodInfoPtr_ExpectedElements_Public_Virtual_New_ArrayList_ValidationState_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667240);
			ContentValidator.NativeMethodInfoPtr_ExpectedParticles_Public_Virtual_New_ArrayList_ValidationState_Boolean_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667241);
			ContentValidator.NativeMethodInfoPtr_AddParticleToExpected_Public_Static_Void_XmlSchemaParticle_XmlSchemaSet_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667242);
			ContentValidator.NativeMethodInfoPtr_AddParticleToExpected_Public_Static_Void_XmlSchemaParticle_XmlSchemaSet_ArrayList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentValidator>.NativeClassPtr, 100667243);
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x000021EC File Offset: 0x000003EC
		public ContentValidator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x0009D1D4 File Offset: 0x0009B3D4
		// (set) Token: 0x06001C6F RID: 7279 RVA: 0x0009D1FC File Offset: 0x0009B3FC
		public unsafe XmlSchemaContentType contentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentValidator.NativeFieldInfoPtr_contentType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentValidator.NativeFieldInfoPtr_contentType)) = value;
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x0009D220 File Offset: 0x0009B420
		// (set) Token: 0x06001C71 RID: 7281 RVA: 0x0009D248 File Offset: 0x0009B448
		public unsafe bool isOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentValidator.NativeFieldInfoPtr_isOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentValidator.NativeFieldInfoPtr_isOpen)) = value;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001C72 RID: 7282 RVA: 0x0009D26C File Offset: 0x0009B46C
		// (set) Token: 0x06001C73 RID: 7283 RVA: 0x0009D294 File Offset: 0x0009B494
		public unsafe bool isEmptiable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentValidator.NativeFieldInfoPtr_isEmptiable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentValidator.NativeFieldInfoPtr_isEmptiable)) = value;
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001C74 RID: 7284 RVA: 0x0009D2B8 File Offset: 0x0009B4B8
		// (set) Token: 0x06001C75 RID: 7285 RVA: 0x0009D2E3 File Offset: 0x0009B4E3
		public unsafe static ContentValidator Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContentValidator.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContentValidator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContentValidator.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001C76 RID: 7286 RVA: 0x0009D2F8 File Offset: 0x0009B4F8
		// (set) Token: 0x06001C77 RID: 7287 RVA: 0x0009D323 File Offset: 0x0009B523
		public unsafe static ContentValidator TextOnly
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContentValidator.NativeFieldInfoPtr_TextOnly, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContentValidator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContentValidator.NativeFieldInfoPtr_TextOnly, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x0009D338 File Offset: 0x0009B538
		// (set) Token: 0x06001C79 RID: 7289 RVA: 0x0009D363 File Offset: 0x0009B563
		public unsafe static ContentValidator Mixed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContentValidator.NativeFieldInfoPtr_Mixed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContentValidator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContentValidator.NativeFieldInfoPtr_Mixed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x0009D378 File Offset: 0x0009B578
		// (set) Token: 0x06001C7B RID: 7291 RVA: 0x0009D3A3 File Offset: 0x0009B5A3
		public unsafe static ContentValidator Any
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContentValidator.NativeFieldInfoPtr_Any, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContentValidator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContentValidator.NativeFieldInfoPtr_Any, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040016C1 RID: 5825
		private static readonly IntPtr NativeFieldInfoPtr_contentType;

		// Token: 0x040016C2 RID: 5826
		private static readonly IntPtr NativeFieldInfoPtr_isOpen;

		// Token: 0x040016C3 RID: 5827
		private static readonly IntPtr NativeFieldInfoPtr_isEmptiable;

		// Token: 0x040016C4 RID: 5828
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x040016C5 RID: 5829
		private static readonly IntPtr NativeFieldInfoPtr_TextOnly;

		// Token: 0x040016C6 RID: 5830
		private static readonly IntPtr NativeFieldInfoPtr_Mixed;

		// Token: 0x040016C7 RID: 5831
		private static readonly IntPtr NativeFieldInfoPtr_Any;

		// Token: 0x040016C8 RID: 5832
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_0;

		// Token: 0x040016C9 RID: 5833
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaContentType_Boolean_Boolean_0;

		// Token: 0x040016CA RID: 5834
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0;

		// Token: 0x040016CB RID: 5835
		private static readonly IntPtr NativeMethodInfoPtr_get_PreserveWhitespace_Public_get_Boolean_0;

		// Token: 0x040016CC RID: 5836
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmptiable_Public_Virtual_New_get_Boolean_0;

		// Token: 0x040016CD RID: 5837
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOpen_Public_get_Boolean_0;

		// Token: 0x040016CE RID: 5838
		private static readonly IntPtr NativeMethodInfoPtr_set_IsOpen_Public_set_Void_Boolean_0;

		// Token: 0x040016CF RID: 5839
		private static readonly IntPtr NativeMethodInfoPtr_InitValidation_Public_Virtual_New_Void_ValidationState_0;

		// Token: 0x040016D0 RID: 5840
		private static readonly IntPtr NativeMethodInfoPtr_ValidateElement_Public_Virtual_New_Object_XmlQualifiedName_ValidationState_byref_Int32_0;

		// Token: 0x040016D1 RID: 5841
		private static readonly IntPtr NativeMethodInfoPtr_CompleteValidation_Public_Virtual_New_Boolean_ValidationState_0;

		// Token: 0x040016D2 RID: 5842
		private static readonly IntPtr NativeMethodInfoPtr_ExpectedElements_Public_Virtual_New_ArrayList_ValidationState_Boolean_0;

		// Token: 0x040016D3 RID: 5843
		private static readonly IntPtr NativeMethodInfoPtr_ExpectedParticles_Public_Virtual_New_ArrayList_ValidationState_Boolean_XmlSchemaSet_0;

		// Token: 0x040016D4 RID: 5844
		private static readonly IntPtr NativeMethodInfoPtr_AddParticleToExpected_Public_Static_Void_XmlSchemaParticle_XmlSchemaSet_ArrayList_0;

		// Token: 0x040016D5 RID: 5845
		private static readonly IntPtr NativeMethodInfoPtr_AddParticleToExpected_Public_Static_Void_XmlSchemaParticle_XmlSchemaSet_ArrayList_Boolean_0;
	}
}
