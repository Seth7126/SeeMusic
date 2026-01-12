using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200020C RID: 524
	public class XmlSchemaComplexType : XmlSchemaType
	{
		// Token: 0x06002906 RID: 10502 RVA: 0x000DC65C File Offset: 0x000DA85C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 544071, XrefRangeEnd = 544143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaComplexType CreateAnyType(XmlSchemaContentProcessing processContents)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref processContents;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_CreateAnyType_Private_Static_XmlSchemaComplexType_XmlSchemaContentProcessing_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr3) : null;
			}
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x000DC6B8 File Offset: 0x000DA8B8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 544149, RefRangeEnd = 544155, XrefRangeStart = 544143, XrefRangeEnd = 544149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaComplexType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06002908 RID: 10504 RVA: 0x000DC704 File Offset: 0x000DA904
		public unsafe static XmlSchemaComplexType AnyType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 544155, XrefRangeEnd = 544159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_AnyType_Internal_Static_get_XmlSchemaComplexType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr3) : null;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06002909 RID: 10505 RVA: 0x000DC74C File Offset: 0x000DA94C
		public unsafe static XmlSchemaComplexType UntypedAnyType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 544159, XrefRangeEnd = 544163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_UntypedAnyType_Internal_Static_get_XmlSchemaComplexType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr3) : null;
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x0600290A RID: 10506 RVA: 0x000DC794 File Offset: 0x000DA994
		public unsafe static ContentValidator AnyTypeContentValidator
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 544163, XrefRangeEnd = 544168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_AnyTypeContentValidator_Internal_Static_get_ContentValidator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContentValidator>(intPtr3) : null;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x0600290B RID: 10507 RVA: 0x000DC7DC File Offset: 0x000DA9DC
		// (set) Token: 0x0600290C RID: 10508 RVA: 0x000DC82C File Offset: 0x000DAA2C
		public unsafe bool IsAbstract
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 544168, RefRangeEnd = 544174, XrefRangeStart = 544168, XrefRangeEnd = 544168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_IsAbstract_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 544174, RefRangeEnd = 544175, XrefRangeStart = 544174, XrefRangeEnd = 544174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_set_IsAbstract_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x0600290D RID: 10509 RVA: 0x000DC880 File Offset: 0x000DAA80
		// (set) Token: 0x0600290E RID: 10510 RVA: 0x000DC8D0 File Offset: 0x000DAAD0
		public unsafe XmlSchemaDerivationMethod Block
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_Block_Public_get_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_set_Block_Public_set_Void_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x0600290F RID: 10511 RVA: 0x000DC924 File Offset: 0x000DAB24
		// (set) Token: 0x06002910 RID: 10512 RVA: 0x000DC980 File Offset: 0x000DAB80
		public unsafe override bool IsMixed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaComplexType.NativeMethodInfoPtr_get_IsMixed_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaComplexType.NativeMethodInfoPtr_set_IsMixed_Public_Virtual_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06002911 RID: 10513 RVA: 0x000DC9E0 File Offset: 0x000DABE0
		// (set) Token: 0x06002912 RID: 10514 RVA: 0x000DCA38 File Offset: 0x000DAC38
		public unsafe XmlSchemaContentModel ContentModel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_ContentModel_Public_get_XmlSchemaContentModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaContentModel>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_set_ContentModel_Public_set_Void_XmlSchemaContentModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06002913 RID: 10515 RVA: 0x000DCA94 File Offset: 0x000DAC94
		// (set) Token: 0x06002914 RID: 10516 RVA: 0x000DCAEC File Offset: 0x000DACEC
		public unsafe XmlSchemaParticle Particle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_Particle_Public_get_XmlSchemaParticle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaParticle>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_set_Particle_Public_set_Void_XmlSchemaParticle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06002915 RID: 10517 RVA: 0x000DCB48 File Offset: 0x000DAD48
		public unsafe XmlSchemaObjectCollection Attributes
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 544180, RefRangeEnd = 544202, XrefRangeStart = 544175, XrefRangeEnd = 544180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_Attributes_Public_get_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06002916 RID: 10518 RVA: 0x000DCBA0 File Offset: 0x000DADA0
		// (set) Token: 0x06002917 RID: 10519 RVA: 0x000DCBF8 File Offset: 0x000DADF8
		public unsafe XmlSchemaAnyAttribute AnyAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_AnyAttribute_Public_get_XmlSchemaAnyAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnyAttribute>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_set_AnyAttribute_Public_set_Void_XmlSchemaAnyAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06002918 RID: 10520 RVA: 0x000DCC54 File Offset: 0x000DAE54
		public unsafe XmlSchemaContentType ContentType
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x000DCCA4 File Offset: 0x000DAEA4
		public unsafe XmlSchemaParticle ContentTypeParticle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_ContentTypeParticle_Public_get_XmlSchemaParticle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaParticle>(intPtr3) : null;
			}
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x0600291A RID: 10522 RVA: 0x000DCCFC File Offset: 0x000DAEFC
		public unsafe XmlSchemaDerivationMethod BlockResolved
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_BlockResolved_Public_get_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x000DCD4C File Offset: 0x000DAF4C
		public unsafe XmlSchemaObjectTable AttributeUses
		{
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 544207, RefRangeEnd = 544241, XrefRangeStart = 544202, XrefRangeEnd = 544207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_AttributeUses_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x0600291C RID: 10524 RVA: 0x000DCDA4 File Offset: 0x000DAFA4
		public unsafe XmlSchemaAnyAttribute AttributeWildcard
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_AttributeWildcard_Public_get_XmlSchemaAnyAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnyAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x0600291D RID: 10525 RVA: 0x000DCDFC File Offset: 0x000DAFFC
		public unsafe XmlSchemaObjectTable LocalElements
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 544246, RefRangeEnd = 544255, XrefRangeStart = 544241, XrefRangeEnd = 544246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_get_LocalElements_Internal_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000DCE54 File Offset: 0x000DB054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetContentTypeParticle(XmlSchemaParticle value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_SetContentTypeParticle_Internal_Void_XmlSchemaParticle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000DCEB0 File Offset: 0x000DB0B0
		[CallerCount(0)]
		public unsafe void SetBlockResolved(XmlSchemaDerivationMethod value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_SetBlockResolved_Internal_Void_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000DCF04 File Offset: 0x000DB104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAttributeWildcard(XmlSchemaAnyAttribute value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_SetAttributeWildcard_Internal_Void_XmlSchemaAnyAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (set) Token: 0x06002921 RID: 10529 RVA: 0x000DCF60 File Offset: 0x000DB160
		public unsafe bool HasWildCard
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 544255, RefRangeEnd = 544258, XrefRangeStart = 544255, XrefRangeEnd = 544255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_set_HasWildCard_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000DCFB4 File Offset: 0x000DB1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newAttributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_SetAttributes_Internal_Void_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x000DD010 File Offset: 0x000DB210
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 544289, RefRangeEnd = 544291, XrefRangeStart = 544258, XrefRangeEnd = 544289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ContainsIdAttribute(bool findAll)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref findAll;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_ContainsIdAttribute_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x000DD074 File Offset: 0x000DB274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 544291, XrefRangeEnd = 544292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override XmlSchemaObject Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaComplexType.NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr3) : null;
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x000DD0D8 File Offset: 0x000DB2D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 544391, RefRangeEnd = 544394, XrefRangeStart = 544292, XrefRangeEnd = 544391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_Clone_Internal_XmlSchemaObject_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x000DD148 File Offset: 0x000DB348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 544394, XrefRangeEnd = 544402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearCompiledState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_ClearCompiledState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x000DD18C File Offset: 0x000DB38C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 544408, RefRangeEnd = 544414, XrefRangeStart = 544402, XrefRangeEnd = 544408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaObjectCollection CloneAttributes(XmlSchemaObjectCollection attributes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_CloneAttributes_Internal_Static_XmlSchemaObjectCollection_XmlSchemaObjectCollection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x000DD1EC File Offset: 0x000DB3EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 544414, XrefRangeEnd = 544424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaObjectCollection CloneGroupBaseParticles(XmlSchemaObjectCollection groupBaseParticles, XmlSchema parentSchema)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(groupBaseParticles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_CloneGroupBaseParticles_Private_Static_XmlSchemaObjectCollection_XmlSchemaObjectCollection_XmlSchema_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr3) : null;
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x000DD264 File Offset: 0x000DB464
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 544464, RefRangeEnd = 544470, XrefRangeStart = 544424, XrefRangeEnd = 544464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaParticle CloneParticle(XmlSchemaParticle particle, XmlSchema parentSchema)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(particle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_CloneParticle_Internal_Static_XmlSchemaParticle_XmlSchemaParticle_XmlSchema_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaParticle>(intPtr3) : null;
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x000DD2DC File Offset: 0x000DB4DC
		[CallerCount(0)]
		public unsafe static XmlSchemaForm GetResolvedElementForm(XmlSchema parentSchema, XmlSchemaElement element)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_GetResolvedElementForm_Private_Static_XmlSchemaForm_XmlSchema_XmlSchemaElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000DD34C File Offset: 0x000DB54C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 544490, RefRangeEnd = 544495, XrefRangeStart = 544470, XrefRangeEnd = 544490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasParticleRef(XmlSchemaParticle particle, XmlSchema parentSchema)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(particle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_HasParticleRef_Internal_Static_Boolean_XmlSchemaParticle_XmlSchema_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x000DD3BC File Offset: 0x000DB5BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 544503, RefRangeEnd = 544505, XrefRangeStart = 544495, XrefRangeEnd = 544503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasAttributeQNameRef(XmlSchemaObjectCollection attributes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexType.NativeMethodInfoPtr_HasAttributeQNameRef_Internal_Static_Boolean_XmlSchemaObjectCollection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x000DD414 File Offset: 0x000DB614
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaComplexType()
		{
			Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaComplexType");
			XmlSchemaComplexType.NativeFieldInfoPtr_block = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "block");
			XmlSchemaComplexType.NativeFieldInfoPtr_contentModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "contentModel");
			XmlSchemaComplexType.NativeFieldInfoPtr_particle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "particle");
			XmlSchemaComplexType.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "attributes");
			XmlSchemaComplexType.NativeFieldInfoPtr_anyAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "anyAttribute");
			XmlSchemaComplexType.NativeFieldInfoPtr_contentTypeParticle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "contentTypeParticle");
			XmlSchemaComplexType.NativeFieldInfoPtr_blockResolved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "blockResolved");
			XmlSchemaComplexType.NativeFieldInfoPtr_localElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "localElements");
			XmlSchemaComplexType.NativeFieldInfoPtr_attributeUses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "attributeUses");
			XmlSchemaComplexType.NativeFieldInfoPtr_attributeWildcard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "attributeWildcard");
			XmlSchemaComplexType.NativeFieldInfoPtr_anyTypeLax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "anyTypeLax");
			XmlSchemaComplexType.NativeFieldInfoPtr_anyTypeSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "anyTypeSkip");
			XmlSchemaComplexType.NativeFieldInfoPtr_untypedAnyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "untypedAnyType");
			XmlSchemaComplexType.NativeFieldInfoPtr_pvFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, "pvFlags");
			XmlSchemaComplexType.NativeMethodInfoPtr_CreateAnyType_Private_Static_XmlSchemaComplexType_XmlSchemaContentProcessing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668683);
			XmlSchemaComplexType.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668684);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_AnyType_Internal_Static_get_XmlSchemaComplexType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668685);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_UntypedAnyType_Internal_Static_get_XmlSchemaComplexType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668686);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_AnyTypeContentValidator_Internal_Static_get_ContentValidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668687);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_IsAbstract_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668688);
			XmlSchemaComplexType.NativeMethodInfoPtr_set_IsAbstract_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668689);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_Block_Public_get_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668690);
			XmlSchemaComplexType.NativeMethodInfoPtr_set_Block_Public_set_Void_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668691);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_IsMixed_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668692);
			XmlSchemaComplexType.NativeMethodInfoPtr_set_IsMixed_Public_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668693);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_ContentModel_Public_get_XmlSchemaContentModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668694);
			XmlSchemaComplexType.NativeMethodInfoPtr_set_ContentModel_Public_set_Void_XmlSchemaContentModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668695);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_Particle_Public_get_XmlSchemaParticle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668696);
			XmlSchemaComplexType.NativeMethodInfoPtr_set_Particle_Public_set_Void_XmlSchemaParticle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668697);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_Attributes_Public_get_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668698);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_AnyAttribute_Public_get_XmlSchemaAnyAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668699);
			XmlSchemaComplexType.NativeMethodInfoPtr_set_AnyAttribute_Public_set_Void_XmlSchemaAnyAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668700);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668701);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_ContentTypeParticle_Public_get_XmlSchemaParticle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668702);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_BlockResolved_Public_get_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668703);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_AttributeUses_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668704);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_AttributeWildcard_Public_get_XmlSchemaAnyAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668705);
			XmlSchemaComplexType.NativeMethodInfoPtr_get_LocalElements_Internal_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668706);
			XmlSchemaComplexType.NativeMethodInfoPtr_SetContentTypeParticle_Internal_Void_XmlSchemaParticle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668707);
			XmlSchemaComplexType.NativeMethodInfoPtr_SetBlockResolved_Internal_Void_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668708);
			XmlSchemaComplexType.NativeMethodInfoPtr_SetAttributeWildcard_Internal_Void_XmlSchemaAnyAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668709);
			XmlSchemaComplexType.NativeMethodInfoPtr_set_HasWildCard_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668710);
			XmlSchemaComplexType.NativeMethodInfoPtr_SetAttributes_Internal_Void_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668711);
			XmlSchemaComplexType.NativeMethodInfoPtr_ContainsIdAttribute_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668712);
			XmlSchemaComplexType.NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668713);
			XmlSchemaComplexType.NativeMethodInfoPtr_Clone_Internal_XmlSchemaObject_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668714);
			XmlSchemaComplexType.NativeMethodInfoPtr_ClearCompiledState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668715);
			XmlSchemaComplexType.NativeMethodInfoPtr_CloneAttributes_Internal_Static_XmlSchemaObjectCollection_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668716);
			XmlSchemaComplexType.NativeMethodInfoPtr_CloneGroupBaseParticles_Private_Static_XmlSchemaObjectCollection_XmlSchemaObjectCollection_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668717);
			XmlSchemaComplexType.NativeMethodInfoPtr_CloneParticle_Internal_Static_XmlSchemaParticle_XmlSchemaParticle_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668718);
			XmlSchemaComplexType.NativeMethodInfoPtr_GetResolvedElementForm_Private_Static_XmlSchemaForm_XmlSchema_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668719);
			XmlSchemaComplexType.NativeMethodInfoPtr_HasParticleRef_Internal_Static_Boolean_XmlSchemaParticle_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668720);
			XmlSchemaComplexType.NativeMethodInfoPtr_HasAttributeQNameRef_Internal_Static_Boolean_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexType>.NativeClassPtr, 100668721);
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x000DD85E File Offset: 0x000DBA5E
		public XmlSchemaComplexType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x0600292F RID: 10543 RVA: 0x000DD868 File Offset: 0x000DBA68
		// (set) Token: 0x06002930 RID: 10544 RVA: 0x000DD890 File Offset: 0x000DBA90
		public unsafe XmlSchemaDerivationMethod block
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_block);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_block)) = value;
			}
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06002931 RID: 10545 RVA: 0x000DD8B4 File Offset: 0x000DBAB4
		// (set) Token: 0x06002932 RID: 10546 RVA: 0x000DD8E8 File Offset: 0x000DBAE8
		public unsafe XmlSchemaContentModel contentModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_contentModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaContentModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_contentModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06002933 RID: 10547 RVA: 0x000DD910 File Offset: 0x000DBB10
		// (set) Token: 0x06002934 RID: 10548 RVA: 0x000DD944 File Offset: 0x000DBB44
		public unsafe XmlSchemaParticle particle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_particle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaParticle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_particle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06002935 RID: 10549 RVA: 0x000DD96C File Offset: 0x000DBB6C
		// (set) Token: 0x06002936 RID: 10550 RVA: 0x000DD9A0 File Offset: 0x000DBBA0
		public unsafe XmlSchemaObjectCollection attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06002937 RID: 10551 RVA: 0x000DD9C8 File Offset: 0x000DBBC8
		// (set) Token: 0x06002938 RID: 10552 RVA: 0x000DD9FC File Offset: 0x000DBBFC
		public unsafe XmlSchemaAnyAttribute anyAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_anyAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnyAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_anyAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06002939 RID: 10553 RVA: 0x000DDA24 File Offset: 0x000DBC24
		// (set) Token: 0x0600293A RID: 10554 RVA: 0x000DDA58 File Offset: 0x000DBC58
		public unsafe XmlSchemaParticle contentTypeParticle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_contentTypeParticle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaParticle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_contentTypeParticle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600293B RID: 10555 RVA: 0x000DDA80 File Offset: 0x000DBC80
		// (set) Token: 0x0600293C RID: 10556 RVA: 0x000DDAA8 File Offset: 0x000DBCA8
		public unsafe XmlSchemaDerivationMethod blockResolved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_blockResolved);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_blockResolved)) = value;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x0600293D RID: 10557 RVA: 0x000DDACC File Offset: 0x000DBCCC
		// (set) Token: 0x0600293E RID: 10558 RVA: 0x000DDB00 File Offset: 0x000DBD00
		public unsafe XmlSchemaObjectTable localElements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_localElements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_localElements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x0600293F RID: 10559 RVA: 0x000DDB28 File Offset: 0x000DBD28
		// (set) Token: 0x06002940 RID: 10560 RVA: 0x000DDB5C File Offset: 0x000DBD5C
		public unsafe XmlSchemaObjectTable attributeUses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_attributeUses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_attributeUses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06002941 RID: 10561 RVA: 0x000DDB84 File Offset: 0x000DBD84
		// (set) Token: 0x06002942 RID: 10562 RVA: 0x000DDBB8 File Offset: 0x000DBDB8
		public unsafe XmlSchemaAnyAttribute attributeWildcard
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_attributeWildcard);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnyAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_attributeWildcard), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06002943 RID: 10563 RVA: 0x000DDBE0 File Offset: 0x000DBDE0
		// (set) Token: 0x06002944 RID: 10564 RVA: 0x000DDC0B File Offset: 0x000DBE0B
		public unsafe static XmlSchemaComplexType anyTypeLax
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaComplexType.NativeFieldInfoPtr_anyTypeLax, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaComplexType.NativeFieldInfoPtr_anyTypeLax, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06002945 RID: 10565 RVA: 0x000DDC20 File Offset: 0x000DBE20
		// (set) Token: 0x06002946 RID: 10566 RVA: 0x000DDC4B File Offset: 0x000DBE4B
		public unsafe static XmlSchemaComplexType anyTypeSkip
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaComplexType.NativeFieldInfoPtr_anyTypeSkip, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaComplexType.NativeFieldInfoPtr_anyTypeSkip, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06002947 RID: 10567 RVA: 0x000DDC60 File Offset: 0x000DBE60
		// (set) Token: 0x06002948 RID: 10568 RVA: 0x000DDC8B File Offset: 0x000DBE8B
		public unsafe static XmlSchemaComplexType untypedAnyType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaComplexType.NativeFieldInfoPtr_untypedAnyType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaComplexType.NativeFieldInfoPtr_untypedAnyType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06002949 RID: 10569 RVA: 0x000DDCA0 File Offset: 0x000DBEA0
		// (set) Token: 0x0600294A RID: 10570 RVA: 0x000DDCC8 File Offset: 0x000DBEC8
		public unsafe byte pvFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_pvFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexType.NativeFieldInfoPtr_pvFlags)) = value;
			}
		}

		// Token: 0x0400200B RID: 8203
		private static readonly IntPtr NativeFieldInfoPtr_block;

		// Token: 0x0400200C RID: 8204
		private static readonly IntPtr NativeFieldInfoPtr_contentModel;

		// Token: 0x0400200D RID: 8205
		private static readonly IntPtr NativeFieldInfoPtr_particle;

		// Token: 0x0400200E RID: 8206
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x0400200F RID: 8207
		private static readonly IntPtr NativeFieldInfoPtr_anyAttribute;

		// Token: 0x04002010 RID: 8208
		private static readonly IntPtr NativeFieldInfoPtr_contentTypeParticle;

		// Token: 0x04002011 RID: 8209
		private static readonly IntPtr NativeFieldInfoPtr_blockResolved;

		// Token: 0x04002012 RID: 8210
		private static readonly IntPtr NativeFieldInfoPtr_localElements;

		// Token: 0x04002013 RID: 8211
		private static readonly IntPtr NativeFieldInfoPtr_attributeUses;

		// Token: 0x04002014 RID: 8212
		private static readonly IntPtr NativeFieldInfoPtr_attributeWildcard;

		// Token: 0x04002015 RID: 8213
		private static readonly IntPtr NativeFieldInfoPtr_anyTypeLax;

		// Token: 0x04002016 RID: 8214
		private static readonly IntPtr NativeFieldInfoPtr_anyTypeSkip;

		// Token: 0x04002017 RID: 8215
		private static readonly IntPtr NativeFieldInfoPtr_untypedAnyType;

		// Token: 0x04002018 RID: 8216
		private static readonly IntPtr NativeFieldInfoPtr_pvFlags;

		// Token: 0x04002019 RID: 8217
		private static readonly IntPtr NativeMethodInfoPtr_CreateAnyType_Private_Static_XmlSchemaComplexType_XmlSchemaContentProcessing_0;

		// Token: 0x0400201A RID: 8218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400201B RID: 8219
		private static readonly IntPtr NativeMethodInfoPtr_get_AnyType_Internal_Static_get_XmlSchemaComplexType_0;

		// Token: 0x0400201C RID: 8220
		private static readonly IntPtr NativeMethodInfoPtr_get_UntypedAnyType_Internal_Static_get_XmlSchemaComplexType_0;

		// Token: 0x0400201D RID: 8221
		private static readonly IntPtr NativeMethodInfoPtr_get_AnyTypeContentValidator_Internal_Static_get_ContentValidator_0;

		// Token: 0x0400201E RID: 8222
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAbstract_Public_get_Boolean_0;

		// Token: 0x0400201F RID: 8223
		private static readonly IntPtr NativeMethodInfoPtr_set_IsAbstract_Public_set_Void_Boolean_0;

		// Token: 0x04002020 RID: 8224
		private static readonly IntPtr NativeMethodInfoPtr_get_Block_Public_get_XmlSchemaDerivationMethod_0;

		// Token: 0x04002021 RID: 8225
		private static readonly IntPtr NativeMethodInfoPtr_set_Block_Public_set_Void_XmlSchemaDerivationMethod_0;

		// Token: 0x04002022 RID: 8226
		private static readonly IntPtr NativeMethodInfoPtr_get_IsMixed_Public_Virtual_get_Boolean_0;

		// Token: 0x04002023 RID: 8227
		private static readonly IntPtr NativeMethodInfoPtr_set_IsMixed_Public_Virtual_set_Void_Boolean_0;

		// Token: 0x04002024 RID: 8228
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentModel_Public_get_XmlSchemaContentModel_0;

		// Token: 0x04002025 RID: 8229
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentModel_Public_set_Void_XmlSchemaContentModel_0;

		// Token: 0x04002026 RID: 8230
		private static readonly IntPtr NativeMethodInfoPtr_get_Particle_Public_get_XmlSchemaParticle_0;

		// Token: 0x04002027 RID: 8231
		private static readonly IntPtr NativeMethodInfoPtr_set_Particle_Public_set_Void_XmlSchemaParticle_0;

		// Token: 0x04002028 RID: 8232
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_get_XmlSchemaObjectCollection_0;

		// Token: 0x04002029 RID: 8233
		private static readonly IntPtr NativeMethodInfoPtr_get_AnyAttribute_Public_get_XmlSchemaAnyAttribute_0;

		// Token: 0x0400202A RID: 8234
		private static readonly IntPtr NativeMethodInfoPtr_set_AnyAttribute_Public_set_Void_XmlSchemaAnyAttribute_0;

		// Token: 0x0400202B RID: 8235
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0;

		// Token: 0x0400202C RID: 8236
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentTypeParticle_Public_get_XmlSchemaParticle_0;

		// Token: 0x0400202D RID: 8237
		private static readonly IntPtr NativeMethodInfoPtr_get_BlockResolved_Public_get_XmlSchemaDerivationMethod_0;

		// Token: 0x0400202E RID: 8238
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeUses_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x0400202F RID: 8239
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeWildcard_Public_get_XmlSchemaAnyAttribute_0;

		// Token: 0x04002030 RID: 8240
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalElements_Internal_get_XmlSchemaObjectTable_0;

		// Token: 0x04002031 RID: 8241
		private static readonly IntPtr NativeMethodInfoPtr_SetContentTypeParticle_Internal_Void_XmlSchemaParticle_0;

		// Token: 0x04002032 RID: 8242
		private static readonly IntPtr NativeMethodInfoPtr_SetBlockResolved_Internal_Void_XmlSchemaDerivationMethod_0;

		// Token: 0x04002033 RID: 8243
		private static readonly IntPtr NativeMethodInfoPtr_SetAttributeWildcard_Internal_Void_XmlSchemaAnyAttribute_0;

		// Token: 0x04002034 RID: 8244
		private static readonly IntPtr NativeMethodInfoPtr_set_HasWildCard_Internal_set_Void_Boolean_0;

		// Token: 0x04002035 RID: 8245
		private static readonly IntPtr NativeMethodInfoPtr_SetAttributes_Internal_Void_XmlSchemaObjectCollection_0;

		// Token: 0x04002036 RID: 8246
		private static readonly IntPtr NativeMethodInfoPtr_ContainsIdAttribute_Internal_Boolean_Boolean_0;

		// Token: 0x04002037 RID: 8247
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0;

		// Token: 0x04002038 RID: 8248
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_XmlSchemaObject_XmlSchema_0;

		// Token: 0x04002039 RID: 8249
		private static readonly IntPtr NativeMethodInfoPtr_ClearCompiledState_Private_Void_0;

		// Token: 0x0400203A RID: 8250
		private static readonly IntPtr NativeMethodInfoPtr_CloneAttributes_Internal_Static_XmlSchemaObjectCollection_XmlSchemaObjectCollection_0;

		// Token: 0x0400203B RID: 8251
		private static readonly IntPtr NativeMethodInfoPtr_CloneGroupBaseParticles_Private_Static_XmlSchemaObjectCollection_XmlSchemaObjectCollection_XmlSchema_0;

		// Token: 0x0400203C RID: 8252
		private static readonly IntPtr NativeMethodInfoPtr_CloneParticle_Internal_Static_XmlSchemaParticle_XmlSchemaParticle_XmlSchema_0;

		// Token: 0x0400203D RID: 8253
		private static readonly IntPtr NativeMethodInfoPtr_GetResolvedElementForm_Private_Static_XmlSchemaForm_XmlSchema_XmlSchemaElement_0;

		// Token: 0x0400203E RID: 8254
		private static readonly IntPtr NativeMethodInfoPtr_HasParticleRef_Internal_Static_Boolean_XmlSchemaParticle_XmlSchema_0;

		// Token: 0x0400203F RID: 8255
		private static readonly IntPtr NativeMethodInfoPtr_HasAttributeQNameRef_Internal_Static_Boolean_XmlSchemaObjectCollection_0;
	}
}
