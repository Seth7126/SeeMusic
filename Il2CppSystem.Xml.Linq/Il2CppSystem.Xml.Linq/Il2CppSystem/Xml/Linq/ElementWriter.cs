using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000019 RID: 25
	public sealed class ElementWriter : ValueType
	{
		// Token: 0x06000140 RID: 320 RVA: 0x00008870 File Offset: 0x00006A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154830, XrefRangeEnd = 1154831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ElementWriter(XmlWriter writer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementWriter.NativeMethodInfoPtr__ctor_Public_Void_XmlWriter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000088D8 File Offset: 0x00006AD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154847, RefRangeEnd = 1154848, XrefRangeStart = 1154831, XrefRangeEnd = 1154847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteElement(XElement e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementWriter.NativeMethodInfoPtr_WriteElement_Public_Void_XElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00008938 File Offset: 0x00006B38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154855, RefRangeEnd = 1154856, XrefRangeStart = 1154848, XrefRangeEnd = 1154855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowDefaultNamespace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementWriter.NativeMethodInfoPtr_GetPrefixOfNamespace_Private_String_XNamespace_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000089B4 File Offset: 0x00006BB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154869, RefRangeEnd = 1154870, XrefRangeStart = 1154856, XrefRangeEnd = 1154869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushAncestors(XElement e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementWriter.NativeMethodInfoPtr_PushAncestors_Private_Void_XElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00008A14 File Offset: 0x00006C14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154880, RefRangeEnd = 1154881, XrefRangeStart = 1154870, XrefRangeEnd = 1154880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushElement(XElement e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementWriter.NativeMethodInfoPtr_PushElement_Private_Void_XElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00008A74 File Offset: 0x00006C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154881, XrefRangeEnd = 1154883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEndElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementWriter.NativeMethodInfoPtr_WriteEndElement_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00008ABC File Offset: 0x00006CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154883, XrefRangeEnd = 1154885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteFullEndElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementWriter.NativeMethodInfoPtr_WriteFullEndElement_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00008B04 File Offset: 0x00006D04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154907, RefRangeEnd = 1154908, XrefRangeStart = 1154885, XrefRangeEnd = 1154907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteStartElement(XElement e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementWriter.NativeMethodInfoPtr_WriteStartElement_Private_Void_XElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00008B64 File Offset: 0x00006D64
		// Note: this type is marked as 'beforefieldinit'.
		static ElementWriter()
		{
			Il2CppClassPointerStore<ElementWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "ElementWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr);
			ElementWriter.NativeFieldInfoPtr__writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, "_writer");
			ElementWriter.NativeFieldInfoPtr__resolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, "_resolver");
			ElementWriter.NativeMethodInfoPtr__ctor_Public_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, 100663455);
			ElementWriter.NativeMethodInfoPtr_WriteElement_Public_Void_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, 100663456);
			ElementWriter.NativeMethodInfoPtr_GetPrefixOfNamespace_Private_String_XNamespace_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, 100663457);
			ElementWriter.NativeMethodInfoPtr_PushAncestors_Private_Void_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, 100663458);
			ElementWriter.NativeMethodInfoPtr_PushElement_Private_Void_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, 100663459);
			ElementWriter.NativeMethodInfoPtr_WriteEndElement_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, 100663460);
			ElementWriter.NativeMethodInfoPtr_WriteFullEndElement_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, 100663461);
			ElementWriter.NativeMethodInfoPtr_WriteStartElement_Private_Void_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr, 100663462);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000080D2 File Offset: 0x000062D2
		public ElementWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00008C5C File Offset: 0x00006E5C
		public ElementWriter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ElementWriter>.NativeClassPtr))
		{
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00008C70 File Offset: 0x00006E70
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00008CA4 File Offset: 0x00006EA4
		public unsafe XmlWriter _writer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementWriter.NativeFieldInfoPtr__writer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementWriter.NativeFieldInfoPtr__writer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00008CCC File Offset: 0x00006ECC
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00008CFE File Offset: 0x00006EFE
		public NamespaceResolver _resolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementWriter.NativeFieldInfoPtr__resolver);
				return new NamespaceResolver(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementWriter.NativeFieldInfoPtr__resolver), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeFieldInfoPtr__writer;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeFieldInfoPtr__resolver;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlWriter_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_WriteElement_Public_Void_XElement_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefixOfNamespace_Private_String_XNamespace_Boolean_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_PushAncestors_Private_Void_XElement_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_PushElement_Private_Void_XElement_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_WriteEndElement_Private_Void_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_WriteFullEndElement_Private_Void_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_WriteStartElement_Private_Void_XElement_0;
	}
}
