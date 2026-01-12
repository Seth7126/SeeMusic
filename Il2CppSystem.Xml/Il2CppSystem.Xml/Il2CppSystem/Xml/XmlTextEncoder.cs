using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000055 RID: 85
	public class XmlTextEncoder : Object
	{
		// Token: 0x0600067D RID: 1661 RVA: 0x00025BA0 File Offset: 0x00023DA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 497068, RefRangeEnd = 497071, XrefRangeStart = 497064, XrefRangeEnd = 497068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextEncoder(TextWriter textWriter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textWriter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr__ctor_Internal_Void_TextWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x00025C04 File Offset: 0x00023E04
		public unsafe char QuoteChar
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_set_QuoteChar_Internal_set_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00025C58 File Offset: 0x00023E58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 497073, RefRangeEnd = 497075, XrefRangeStart = 497071, XrefRangeEnd = 497073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartAttribute(bool cacheAttrValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cacheAttrValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_StartAttribute_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00025CAC File Offset: 0x00023EAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 497076, RefRangeEnd = 497078, XrefRangeStart = 497075, XrefRangeEnd = 497076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_EndAttribute_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00025CF0 File Offset: 0x00023EF0
		public unsafe string AttributeValue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 497080, RefRangeEnd = 497081, XrefRangeStart = 497078, XrefRangeEnd = 497080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_get_AttributeValue_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00025D3C File Offset: 0x00023F3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 497089, RefRangeEnd = 497091, XrefRangeStart = 497081, XrefRangeEnd = 497089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteSurrogateChar(char lowChar, char highChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lowChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteSurrogateChar_Internal_Void_Char_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00025DA4 File Offset: 0x00023FA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497125, RefRangeEnd = 497126, XrefRangeStart = 497091, XrefRangeEnd = 497125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(Il2CppStructArray<char> array, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_Write_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00025E24 File Offset: 0x00024024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497137, RefRangeEnd = 497138, XrefRangeStart = 497126, XrefRangeEnd = 497137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lowChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteSurrogateCharEntity_Internal_Void_Char_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00025E8C File Offset: 0x0002408C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 497186, RefRangeEnd = 497190, XrefRangeStart = 497138, XrefRangeEnd = 497186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_Write_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00025EE8 File Offset: 0x000240E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 497199, RefRangeEnd = 497203, XrefRangeStart = 497190, XrefRangeEnd = 497199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteRawWithSurrogateChecking(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteRawWithSurrogateChecking_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00025F44 File Offset: 0x00024144
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 497234, RefRangeEnd = 497236, XrefRangeStart = 497203, XrefRangeEnd = 497234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteRaw(Il2CppStructArray<char> array, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteRaw_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00025FC4 File Offset: 0x000241C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497247, RefRangeEnd = 497248, XrefRangeStart = 497236, XrefRangeEnd = 497247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteCharEntity(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteCharEntity_Internal_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00026018 File Offset: 0x00024218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497253, RefRangeEnd = 497254, XrefRangeStart = 497248, XrefRangeEnd = 497253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEntityRef(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteEntityRef_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00026074 File Offset: 0x00024274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497254, XrefRangeEnd = 497256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteStringFragment(string str, int offset, int count, Il2CppStructArray<char> helperBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(helperBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteStringFragment_Private_Void_String_Int32_Int32_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0002610C File Offset: 0x0002430C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497256, XrefRangeEnd = 497261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteCharEntityImpl(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteCharEntityImpl_Private_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00026160 File Offset: 0x00024360
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 497264, RefRangeEnd = 497268, XrefRangeStart = 497261, XrefRangeEnd = 497264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteCharEntityImpl(string strVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strVal);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteCharEntityImpl_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000261BC File Offset: 0x000243BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 497269, RefRangeEnd = 497273, XrefRangeStart = 497268, XrefRangeEnd = 497269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEntityRefImpl(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextEncoder.NativeMethodInfoPtr_WriteEntityRefImpl_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00026218 File Offset: 0x00024418
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTextEncoder()
		{
			Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlTextEncoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr);
			XmlTextEncoder.NativeFieldInfoPtr_textWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, "textWriter");
			XmlTextEncoder.NativeFieldInfoPtr_inAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, "inAttribute");
			XmlTextEncoder.NativeFieldInfoPtr_quoteChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, "quoteChar");
			XmlTextEncoder.NativeFieldInfoPtr_attrValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, "attrValue");
			XmlTextEncoder.NativeFieldInfoPtr_cacheAttrValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, "cacheAttrValue");
			XmlTextEncoder.NativeFieldInfoPtr_xmlCharType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, "xmlCharType");
			XmlTextEncoder.NativeMethodInfoPtr__ctor_Internal_Void_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664229);
			XmlTextEncoder.NativeMethodInfoPtr_set_QuoteChar_Internal_set_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664230);
			XmlTextEncoder.NativeMethodInfoPtr_StartAttribute_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664231);
			XmlTextEncoder.NativeMethodInfoPtr_EndAttribute_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664232);
			XmlTextEncoder.NativeMethodInfoPtr_get_AttributeValue_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664233);
			XmlTextEncoder.NativeMethodInfoPtr_WriteSurrogateChar_Internal_Void_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664234);
			XmlTextEncoder.NativeMethodInfoPtr_Write_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664235);
			XmlTextEncoder.NativeMethodInfoPtr_WriteSurrogateCharEntity_Internal_Void_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664236);
			XmlTextEncoder.NativeMethodInfoPtr_Write_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664237);
			XmlTextEncoder.NativeMethodInfoPtr_WriteRawWithSurrogateChecking_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664238);
			XmlTextEncoder.NativeMethodInfoPtr_WriteRaw_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664239);
			XmlTextEncoder.NativeMethodInfoPtr_WriteCharEntity_Internal_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664240);
			XmlTextEncoder.NativeMethodInfoPtr_WriteEntityRef_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664241);
			XmlTextEncoder.NativeMethodInfoPtr_WriteStringFragment_Private_Void_String_Int32_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664242);
			XmlTextEncoder.NativeMethodInfoPtr_WriteCharEntityImpl_Private_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664243);
			XmlTextEncoder.NativeMethodInfoPtr_WriteCharEntityImpl_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664244);
			XmlTextEncoder.NativeMethodInfoPtr_WriteEntityRefImpl_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextEncoder>.NativeClassPtr, 100664245);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlTextEncoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00026414 File Offset: 0x00024614
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x00026448 File Offset: 0x00024648
		public unsafe TextWriter textWriter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_textWriter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_textWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00026470 File Offset: 0x00024670
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x00026498 File Offset: 0x00024698
		public unsafe bool inAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_inAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_inAttribute)) = value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x000264BC File Offset: 0x000246BC
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x000264E4 File Offset: 0x000246E4
		public unsafe char quoteChar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_quoteChar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_quoteChar)) = value;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x00026508 File Offset: 0x00024708
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0002653C File Offset: 0x0002473C
		public unsafe StringBuilder attrValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_attrValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_attrValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x00026564 File Offset: 0x00024764
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0002658C File Offset: 0x0002478C
		public unsafe bool cacheAttrValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_cacheAttrValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_cacheAttrValue)) = value;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000265B0 File Offset: 0x000247B0
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x000265E2 File Offset: 0x000247E2
		public XmlCharType xmlCharType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_xmlCharType);
				return new XmlCharType(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextEncoder.NativeFieldInfoPtr_xmlCharType), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000576 RID: 1398
		private static readonly IntPtr NativeFieldInfoPtr_textWriter;

		// Token: 0x04000577 RID: 1399
		private static readonly IntPtr NativeFieldInfoPtr_inAttribute;

		// Token: 0x04000578 RID: 1400
		private static readonly IntPtr NativeFieldInfoPtr_quoteChar;

		// Token: 0x04000579 RID: 1401
		private static readonly IntPtr NativeFieldInfoPtr_attrValue;

		// Token: 0x0400057A RID: 1402
		private static readonly IntPtr NativeFieldInfoPtr_cacheAttrValue;

		// Token: 0x0400057B RID: 1403
		private static readonly IntPtr NativeFieldInfoPtr_xmlCharType;

		// Token: 0x0400057C RID: 1404
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TextWriter_0;

		// Token: 0x0400057D RID: 1405
		private static readonly IntPtr NativeMethodInfoPtr_set_QuoteChar_Internal_set_Void_Char_0;

		// Token: 0x0400057E RID: 1406
		private static readonly IntPtr NativeMethodInfoPtr_StartAttribute_Internal_Void_Boolean_0;

		// Token: 0x0400057F RID: 1407
		private static readonly IntPtr NativeMethodInfoPtr_EndAttribute_Internal_Void_0;

		// Token: 0x04000580 RID: 1408
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeValue_Internal_get_String_0;

		// Token: 0x04000581 RID: 1409
		private static readonly IntPtr NativeMethodInfoPtr_WriteSurrogateChar_Internal_Void_Char_Char_0;

		// Token: 0x04000582 RID: 1410
		private static readonly IntPtr NativeMethodInfoPtr_Write_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000583 RID: 1411
		private static readonly IntPtr NativeMethodInfoPtr_WriteSurrogateCharEntity_Internal_Void_Char_Char_0;

		// Token: 0x04000584 RID: 1412
		private static readonly IntPtr NativeMethodInfoPtr_Write_Internal_Void_String_0;

		// Token: 0x04000585 RID: 1413
		private static readonly IntPtr NativeMethodInfoPtr_WriteRawWithSurrogateChecking_Internal_Void_String_0;

		// Token: 0x04000586 RID: 1414
		private static readonly IntPtr NativeMethodInfoPtr_WriteRaw_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000587 RID: 1415
		private static readonly IntPtr NativeMethodInfoPtr_WriteCharEntity_Internal_Void_Char_0;

		// Token: 0x04000588 RID: 1416
		private static readonly IntPtr NativeMethodInfoPtr_WriteEntityRef_Internal_Void_String_0;

		// Token: 0x04000589 RID: 1417
		private static readonly IntPtr NativeMethodInfoPtr_WriteStringFragment_Private_Void_String_Int32_Int32_Il2CppStructArray_1_Char_0;

		// Token: 0x0400058A RID: 1418
		private static readonly IntPtr NativeMethodInfoPtr_WriteCharEntityImpl_Private_Void_Char_0;

		// Token: 0x0400058B RID: 1419
		private static readonly IntPtr NativeMethodInfoPtr_WriteCharEntityImpl_Private_Void_String_0;

		// Token: 0x0400058C RID: 1420
		private static readonly IntPtr NativeMethodInfoPtr_WriteEntityRefImpl_Private_Void_String_0;
	}
}
