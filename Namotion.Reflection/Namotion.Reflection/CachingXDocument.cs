using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml.Linq;

namespace Namotion.Reflection
{
	// Token: 0x0200002C RID: 44
	public sealed class CachingXDocument : Object
	{
		// Token: 0x0600016B RID: 363 RVA: 0x00008C74 File Offset: 0x00006E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144630, XrefRangeEnd = 1144646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CachingXDocument(string pathToXmlFile)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pathToXmlFile);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachingXDocument.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00008CD8 File Offset: 0x00006ED8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1144660, RefRangeEnd = 1144663, XrefRangeStart = 1144646, XrefRangeEnd = 1144660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XElement GetXmlDocsElement(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachingXDocument.NativeMethodInfoPtr_GetXmlDocsElement_Internal_XElement_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XElement>(intPtr3) : null;
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00008D48 File Offset: 0x00006F48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144690, RefRangeEnd = 1144691, XrefRangeStart = 1144663, XrefRangeEnd = 1144690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XElement GetXmlDocsElement(XDocument document, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(document);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachingXDocument.NativeMethodInfoPtr_GetXmlDocsElement_Internal_Static_XElement_XDocument_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XElement>(intPtr3) : null;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00008DC0 File Offset: 0x00006FC0
		// Note: this type is marked as 'beforefieldinit'.
		static CachingXDocument()
		{
			Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "CachingXDocument");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr);
			CachingXDocument.NativeFieldInfoPtr_XNameDoc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, "XNameDoc");
			CachingXDocument.NativeFieldInfoPtr_XNameMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, "XNameMembers");
			CachingXDocument.NativeFieldInfoPtr_XNameMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, "XNameMember");
			CachingXDocument.NativeFieldInfoPtr_XNameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, "XNameName");
			CachingXDocument.NativeFieldInfoPtr__lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, "_lock");
			CachingXDocument.NativeFieldInfoPtr__elementByNameCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, "_elementByNameCache");
			CachingXDocument.NativeFieldInfoPtr__document = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, "_document");
			CachingXDocument.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, 100663453);
			CachingXDocument.NativeMethodInfoPtr_GetXmlDocsElement_Internal_XElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, 100663454);
			CachingXDocument.NativeMethodInfoPtr_GetXmlDocsElement_Internal_Static_XElement_XDocument_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachingXDocument>.NativeClassPtr, 100663455);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002BBC File Offset: 0x00000DBC
		public CachingXDocument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00008EB8 File Offset: 0x000070B8
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00008EE3 File Offset: 0x000070E3
		public unsafe static XName XNameDoc
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CachingXDocument.NativeFieldInfoPtr_XNameDoc, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CachingXDocument.NativeFieldInfoPtr_XNameDoc, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00008EF8 File Offset: 0x000070F8
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00008F23 File Offset: 0x00007123
		public unsafe static XName XNameMembers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CachingXDocument.NativeFieldInfoPtr_XNameMembers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CachingXDocument.NativeFieldInfoPtr_XNameMembers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00008F38 File Offset: 0x00007138
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00008F63 File Offset: 0x00007163
		public unsafe static XName XNameMember
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CachingXDocument.NativeFieldInfoPtr_XNameMember, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CachingXDocument.NativeFieldInfoPtr_XNameMember, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00008F78 File Offset: 0x00007178
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00008FA3 File Offset: 0x000071A3
		public unsafe static XName XNameName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CachingXDocument.NativeFieldInfoPtr_XNameName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CachingXDocument.NativeFieldInfoPtr_XNameName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00008FB8 File Offset: 0x000071B8
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00008FEC File Offset: 0x000071EC
		public unsafe Object _lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachingXDocument.NativeFieldInfoPtr__lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachingXDocument.NativeFieldInfoPtr__lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00009014 File Offset: 0x00007214
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00009048 File Offset: 0x00007248
		public unsafe Dictionary<string, XElement> _elementByNameCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachingXDocument.NativeFieldInfoPtr__elementByNameCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, XElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachingXDocument.NativeFieldInfoPtr__elementByNameCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00009070 File Offset: 0x00007270
		// (set) Token: 0x0600017D RID: 381 RVA: 0x000090A4 File Offset: 0x000072A4
		public unsafe XDocument _document
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachingXDocument.NativeFieldInfoPtr__document);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XDocument>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachingXDocument.NativeFieldInfoPtr__document), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeFieldInfoPtr_XNameDoc;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeFieldInfoPtr_XNameMembers;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeFieldInfoPtr_XNameMember;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeFieldInfoPtr_XNameName;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeFieldInfoPtr__lock;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeFieldInfoPtr__elementByNameCache;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeFieldInfoPtr__document;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsElement_Internal_XElement_String_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsElement_Internal_Static_XElement_XDocument_String_0;
	}
}
