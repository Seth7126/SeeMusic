using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Xml;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000285 RID: 645
	public sealed class XPathScanner : Object
	{
		// Token: 0x0600326F RID: 12911 RVA: 0x0010E2B4 File Offset: 0x0010C4B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559823, XrefRangeEnd = 559837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XPathScanner(string xpathExpr)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xpathExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06003270 RID: 12912 RVA: 0x0010E318 File Offset: 0x0010C518
		public unsafe string SourceText
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_get_SourceText_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x0010E364 File Offset: 0x0010C564
		public unsafe char CurrentChar
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_get_CurrentChar_Private_get_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003272 RID: 12914 RVA: 0x0010E3B4 File Offset: 0x0010C5B4
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 559837, RefRangeEnd = 559851, XrefRangeStart = 559837, XrefRangeEnd = 559837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool NextChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_NextChar_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06003273 RID: 12915 RVA: 0x0010E404 File Offset: 0x0010C604
		public unsafe XPathScanner.LexKind Kind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_get_Kind_Public_get_LexKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x0010E454 File Offset: 0x0010C654
		public unsafe string Name
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x06003275 RID: 12917 RVA: 0x0010E4A0 File Offset: 0x0010C6A0
		public unsafe string Prefix
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x06003276 RID: 12918 RVA: 0x0010E4EC File Offset: 0x0010C6EC
		public unsafe string StringValue
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_get_StringValue_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x0010E538 File Offset: 0x0010C738
		public unsafe double NumberValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_get_NumberValue_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x06003278 RID: 12920 RVA: 0x0010E588 File Offset: 0x0010C788
		public unsafe bool CanBeFunction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_get_CanBeFunction_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x0010E5D8 File Offset: 0x0010C7D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559851, XrefRangeEnd = 559854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipSpace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_SkipSpace_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x0010E61C File Offset: 0x0010C81C
		[CallerCount(37)]
		[CachedScanResults(RefRangeStart = 559931, RefRangeEnd = 559968, XrefRangeStart = 559854, XrefRangeEnd = 559931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool NextLex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_NextLex_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x0010E66C File Offset: 0x0010C86C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 559984, RefRangeEnd = 559985, XrefRangeStart = 559968, XrefRangeEnd = 559984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double ScanNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_ScanNumber_Private_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x0010E6BC File Offset: 0x0010C8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559985, XrefRangeEnd = 559995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double ScanFraction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_ScanFraction_Private_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x0010E70C File Offset: 0x0010C90C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 560005, RefRangeEnd = 560006, XrefRangeStart = 559995, XrefRangeEnd = 560005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ScanString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_ScanString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x0010E758 File Offset: 0x0010C958
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 560012, RefRangeEnd = 560014, XrefRangeStart = 560006, XrefRangeEnd = 560012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ScanName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathScanner.NativeMethodInfoPtr_ScanName_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x0010E7A4 File Offset: 0x0010C9A4
		// Note: this type is marked as 'beforefieldinit'.
		static XPathScanner()
		{
			Il2CppClassPointerStore<XPathScanner>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "XPathScanner");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr);
			XPathScanner.NativeFieldInfoPtr__xpathExpr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_xpathExpr");
			XPathScanner.NativeFieldInfoPtr__xpathExprIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_xpathExprIndex");
			XPathScanner.NativeFieldInfoPtr__kind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_kind");
			XPathScanner.NativeFieldInfoPtr__currentChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_currentChar");
			XPathScanner.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_name");
			XPathScanner.NativeFieldInfoPtr__prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_prefix");
			XPathScanner.NativeFieldInfoPtr__stringValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_stringValue");
			XPathScanner.NativeFieldInfoPtr__numberValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_numberValue");
			XPathScanner.NativeFieldInfoPtr__canBeFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_canBeFunction");
			XPathScanner.NativeFieldInfoPtr__xmlCharType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, "_xmlCharType");
			XPathScanner.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669939);
			XPathScanner.NativeMethodInfoPtr_get_SourceText_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669940);
			XPathScanner.NativeMethodInfoPtr_get_CurrentChar_Private_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669941);
			XPathScanner.NativeMethodInfoPtr_NextChar_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669942);
			XPathScanner.NativeMethodInfoPtr_get_Kind_Public_get_LexKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669943);
			XPathScanner.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669944);
			XPathScanner.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669945);
			XPathScanner.NativeMethodInfoPtr_get_StringValue_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669946);
			XPathScanner.NativeMethodInfoPtr_get_NumberValue_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669947);
			XPathScanner.NativeMethodInfoPtr_get_CanBeFunction_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669948);
			XPathScanner.NativeMethodInfoPtr_SkipSpace_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669949);
			XPathScanner.NativeMethodInfoPtr_NextLex_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669950);
			XPathScanner.NativeMethodInfoPtr_ScanNumber_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669951);
			XPathScanner.NativeMethodInfoPtr_ScanFraction_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669952);
			XPathScanner.NativeMethodInfoPtr_ScanString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669953);
			XPathScanner.NativeMethodInfoPtr_ScanName_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathScanner>.NativeClassPtr, 100669954);
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x000021EC File Offset: 0x000003EC
		public XPathScanner(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06003281 RID: 12929 RVA: 0x0010E9DC File Offset: 0x0010CBDC
		// (set) Token: 0x06003282 RID: 12930 RVA: 0x0010EA05 File Offset: 0x0010CC05
		public unsafe string _xpathExpr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__xpathExpr);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__xpathExpr), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06003283 RID: 12931 RVA: 0x0010EA2C File Offset: 0x0010CC2C
		// (set) Token: 0x06003284 RID: 12932 RVA: 0x0010EA54 File Offset: 0x0010CC54
		public unsafe int _xpathExprIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__xpathExprIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__xpathExprIndex)) = value;
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06003285 RID: 12933 RVA: 0x0010EA78 File Offset: 0x0010CC78
		// (set) Token: 0x06003286 RID: 12934 RVA: 0x0010EAA0 File Offset: 0x0010CCA0
		public unsafe XPathScanner.LexKind _kind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__kind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__kind)) = value;
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06003287 RID: 12935 RVA: 0x0010EAC4 File Offset: 0x0010CCC4
		// (set) Token: 0x06003288 RID: 12936 RVA: 0x0010EAEC File Offset: 0x0010CCEC
		public unsafe char _currentChar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__currentChar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__currentChar)) = value;
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06003289 RID: 12937 RVA: 0x0010EB10 File Offset: 0x0010CD10
		// (set) Token: 0x0600328A RID: 12938 RVA: 0x0010EB39 File Offset: 0x0010CD39
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x0600328B RID: 12939 RVA: 0x0010EB60 File Offset: 0x0010CD60
		// (set) Token: 0x0600328C RID: 12940 RVA: 0x0010EB89 File Offset: 0x0010CD89
		public unsafe string _prefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__prefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__prefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x0600328D RID: 12941 RVA: 0x0010EBB0 File Offset: 0x0010CDB0
		// (set) Token: 0x0600328E RID: 12942 RVA: 0x0010EBD9 File Offset: 0x0010CDD9
		public unsafe string _stringValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__stringValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__stringValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x0600328F RID: 12943 RVA: 0x0010EC00 File Offset: 0x0010CE00
		// (set) Token: 0x06003290 RID: 12944 RVA: 0x0010EC28 File Offset: 0x0010CE28
		public unsafe double _numberValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__numberValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__numberValue)) = value;
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06003291 RID: 12945 RVA: 0x0010EC4C File Offset: 0x0010CE4C
		// (set) Token: 0x06003292 RID: 12946 RVA: 0x0010EC74 File Offset: 0x0010CE74
		public unsafe bool _canBeFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__canBeFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__canBeFunction)) = value;
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06003293 RID: 12947 RVA: 0x0010EC98 File Offset: 0x0010CE98
		// (set) Token: 0x06003294 RID: 12948 RVA: 0x0010ECCA File Offset: 0x0010CECA
		public XmlCharType _xmlCharType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__xmlCharType);
				return new XmlCharType(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathScanner.NativeFieldInfoPtr__xmlCharType), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040027FB RID: 10235
		private static readonly IntPtr NativeFieldInfoPtr__xpathExpr;

		// Token: 0x040027FC RID: 10236
		private static readonly IntPtr NativeFieldInfoPtr__xpathExprIndex;

		// Token: 0x040027FD RID: 10237
		private static readonly IntPtr NativeFieldInfoPtr__kind;

		// Token: 0x040027FE RID: 10238
		private static readonly IntPtr NativeFieldInfoPtr__currentChar;

		// Token: 0x040027FF RID: 10239
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04002800 RID: 10240
		private static readonly IntPtr NativeFieldInfoPtr__prefix;

		// Token: 0x04002801 RID: 10241
		private static readonly IntPtr NativeFieldInfoPtr__stringValue;

		// Token: 0x04002802 RID: 10242
		private static readonly IntPtr NativeFieldInfoPtr__numberValue;

		// Token: 0x04002803 RID: 10243
		private static readonly IntPtr NativeFieldInfoPtr__canBeFunction;

		// Token: 0x04002804 RID: 10244
		private static readonly IntPtr NativeFieldInfoPtr__xmlCharType;

		// Token: 0x04002805 RID: 10245
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002806 RID: 10246
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceText_Public_get_String_0;

		// Token: 0x04002807 RID: 10247
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentChar_Private_get_Char_0;

		// Token: 0x04002808 RID: 10248
		private static readonly IntPtr NativeMethodInfoPtr_NextChar_Private_Boolean_0;

		// Token: 0x04002809 RID: 10249
		private static readonly IntPtr NativeMethodInfoPtr_get_Kind_Public_get_LexKind_0;

		// Token: 0x0400280A RID: 10250
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x0400280B RID: 10251
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x0400280C RID: 10252
		private static readonly IntPtr NativeMethodInfoPtr_get_StringValue_Public_get_String_0;

		// Token: 0x0400280D RID: 10253
		private static readonly IntPtr NativeMethodInfoPtr_get_NumberValue_Public_get_Double_0;

		// Token: 0x0400280E RID: 10254
		private static readonly IntPtr NativeMethodInfoPtr_get_CanBeFunction_Public_get_Boolean_0;

		// Token: 0x0400280F RID: 10255
		private static readonly IntPtr NativeMethodInfoPtr_SkipSpace_Private_Void_0;

		// Token: 0x04002810 RID: 10256
		private static readonly IntPtr NativeMethodInfoPtr_NextLex_Public_Boolean_0;

		// Token: 0x04002811 RID: 10257
		private static readonly IntPtr NativeMethodInfoPtr_ScanNumber_Private_Double_0;

		// Token: 0x04002812 RID: 10258
		private static readonly IntPtr NativeMethodInfoPtr_ScanFraction_Private_Double_0;

		// Token: 0x04002813 RID: 10259
		private static readonly IntPtr NativeMethodInfoPtr_ScanString_Private_String_0;

		// Token: 0x04002814 RID: 10260
		private static readonly IntPtr NativeMethodInfoPtr_ScanName_Private_String_0;

		// Token: 0x02000286 RID: 646
		public enum LexKind
		{
			// Token: 0x04002816 RID: 10262
			Comma = 44,
			// Token: 0x04002817 RID: 10263
			Slash = 47,
			// Token: 0x04002818 RID: 10264
			At = 64,
			// Token: 0x04002819 RID: 10265
			Dot = 46,
			// Token: 0x0400281A RID: 10266
			LParens = 40,
			// Token: 0x0400281B RID: 10267
			RParens,
			// Token: 0x0400281C RID: 10268
			LBracket = 91,
			// Token: 0x0400281D RID: 10269
			RBracket = 93,
			// Token: 0x0400281E RID: 10270
			Star = 42,
			// Token: 0x0400281F RID: 10271
			Plus,
			// Token: 0x04002820 RID: 10272
			Minus = 45,
			// Token: 0x04002821 RID: 10273
			Eq = 61,
			// Token: 0x04002822 RID: 10274
			Lt = 60,
			// Token: 0x04002823 RID: 10275
			Gt = 62,
			// Token: 0x04002824 RID: 10276
			Bang = 33,
			// Token: 0x04002825 RID: 10277
			Dollar = 36,
			// Token: 0x04002826 RID: 10278
			Apos = 39,
			// Token: 0x04002827 RID: 10279
			Quote = 34,
			// Token: 0x04002828 RID: 10280
			Union = 124,
			// Token: 0x04002829 RID: 10281
			Ne = 78,
			// Token: 0x0400282A RID: 10282
			Le = 76,
			// Token: 0x0400282B RID: 10283
			Ge = 71,
			// Token: 0x0400282C RID: 10284
			And = 65,
			// Token: 0x0400282D RID: 10285
			Or = 79,
			// Token: 0x0400282E RID: 10286
			DotDot = 68,
			// Token: 0x0400282F RID: 10287
			SlashSlash = 83,
			// Token: 0x04002830 RID: 10288
			Name = 110,
			// Token: 0x04002831 RID: 10289
			String = 115,
			// Token: 0x04002832 RID: 10290
			Number = 100,
			// Token: 0x04002833 RID: 10291
			Axe = 97,
			// Token: 0x04002834 RID: 10292
			Eof = 69
		}
	}
}
