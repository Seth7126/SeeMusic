using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200022B RID: 555
	public class XmlSchemaXPath : XmlSchemaAnnotated
	{
		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x000E4A90 File Offset: 0x000E2C90
		// (set) Token: 0x06002AA3 RID: 10915 RVA: 0x000E4ADC File Offset: 0x000E2CDC
		public unsafe string XPath
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaXPath.NativeMethodInfoPtr_get_XPath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaXPath.NativeMethodInfoPtr_set_XPath_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000E4B38 File Offset: 0x000E2D38
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaXPath()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaXPath>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaXPath.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x000E4B84 File Offset: 0x000E2D84
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaXPath()
		{
			Il2CppClassPointerStore<XmlSchemaXPath>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaXPath");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaXPath>.NativeClassPtr);
			XmlSchemaXPath.NativeFieldInfoPtr_xpath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaXPath>.NativeClassPtr, "xpath");
			XmlSchemaXPath.NativeMethodInfoPtr_get_XPath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaXPath>.NativeClassPtr, 100668906);
			XmlSchemaXPath.NativeMethodInfoPtr_set_XPath_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaXPath>.NativeClassPtr, 100668907);
			XmlSchemaXPath.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaXPath>.NativeClassPtr, 100668908);
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000D7E10 File Offset: 0x000D6010
		public XmlSchemaXPath(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06002AA7 RID: 10919 RVA: 0x000E4C04 File Offset: 0x000E2E04
		// (set) Token: 0x06002AA8 RID: 10920 RVA: 0x000E4C2D File Offset: 0x000E2E2D
		public unsafe string xpath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaXPath.NativeFieldInfoPtr_xpath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaXPath.NativeFieldInfoPtr_xpath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002153 RID: 8531
		private static readonly IntPtr NativeFieldInfoPtr_xpath;

		// Token: 0x04002154 RID: 8532
		private static readonly IntPtr NativeMethodInfoPtr_get_XPath_Public_get_String_0;

		// Token: 0x04002155 RID: 8533
		private static readonly IntPtr NativeMethodInfoPtr_set_XPath_Public_set_Void_String_0;

		// Token: 0x04002156 RID: 8534
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
