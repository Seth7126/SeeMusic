using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Namotion.Reflection
{
	// Token: 0x02000044 RID: 68
	public class XmlDocsOptions : Object
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000E050 File Offset: 0x0000C250
		public unsafe static XmlDocsOptions Default
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147714, XrefRangeEnd = 1147718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsOptions.NativeMethodInfoPtr_get_Default_Public_Static_get_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlDocsOptions>(intPtr3) : null;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000E098 File Offset: 0x0000C298
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0000E0E8 File Offset: 0x0000C2E8
		public unsafe bool ResolveExternalXmlDocs
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsOptions.NativeMethodInfoPtr_get_ResolveExternalXmlDocs_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsOptions.NativeMethodInfoPtr_set_ResolveExternalXmlDocs_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000E13C File Offset: 0x0000C33C
		// (set) Token: 0x060002BE RID: 702 RVA: 0x0000E18C File Offset: 0x0000C38C
		public unsafe XmlDocsFormattingMode FormattingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsOptions.NativeMethodInfoPtr_get_FormattingMode_Public_get_XmlDocsFormattingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsOptions.NativeMethodInfoPtr_set_FormattingMode_Public_set_Void_XmlDocsFormattingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000E1E0 File Offset: 0x0000C3E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 602312, RefRangeEnd = 602313, XrefRangeStart = 602312, XrefRangeEnd = 602313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDocsOptions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000E22C File Offset: 0x0000C42C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDocsOptions()
		{
			Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "XmlDocsOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr);
			XmlDocsOptions.NativeFieldInfoPtr_field_Private_Static_XmlDocsOptions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, "<Default>k__BackingField");
			XmlDocsOptions.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, "<ResolveExternalXmlDocs>k__BackingField");
			XmlDocsOptions.NativeFieldInfoPtr_field_Private_XmlDocsFormattingMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, "<FormattingMode>k__BackingField");
			XmlDocsOptions.NativeMethodInfoPtr_get_Default_Public_Static_get_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, 100663541);
			XmlDocsOptions.NativeMethodInfoPtr_get_ResolveExternalXmlDocs_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, 100663542);
			XmlDocsOptions.NativeMethodInfoPtr_set_ResolveExternalXmlDocs_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, 100663543);
			XmlDocsOptions.NativeMethodInfoPtr_get_FormattingMode_Public_get_XmlDocsFormattingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, 100663544);
			XmlDocsOptions.NativeMethodInfoPtr_set_FormattingMode_Public_set_Void_XmlDocsFormattingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, 100663545);
			XmlDocsOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsOptions>.NativeClassPtr, 100663546);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00002BBC File Offset: 0x00000DBC
		public XmlDocsOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000E310 File Offset: 0x0000C510
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000E33B File Offset: 0x0000C53B
		public unsafe static XmlDocsOptions field_Private_Static_XmlDocsOptions_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsOptions.NativeFieldInfoPtr_field_Private_Static_XmlDocsOptions_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocsOptions>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsOptions.NativeFieldInfoPtr_field_Private_Static_XmlDocsOptions_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000E350 File Offset: 0x0000C550
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000E378 File Offset: 0x0000C578
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsOptions.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsOptions.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000E39C File Offset: 0x0000C59C
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
		public unsafe XmlDocsFormattingMode field_Private_XmlDocsFormattingMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsOptions.NativeFieldInfoPtr_field_Private_XmlDocsFormattingMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsOptions.NativeFieldInfoPtr_field_Private_XmlDocsFormattingMode_0)) = value;
			}
		}

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_XmlDocsOptions_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_XmlDocsFormattingMode_0;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_get_Default_Public_Static_get_XmlDocsOptions_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_get_ResolveExternalXmlDocs_Public_get_Boolean_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_set_ResolveExternalXmlDocs_Public_set_Void_Boolean_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_get_FormattingMode_Public_get_XmlDocsFormattingMode_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_set_FormattingMode_Public_set_Void_XmlDocsFormattingMode_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
