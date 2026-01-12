using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000074 RID: 116
	public class XmlWellFormedWriter : XmlWriter
	{
		// Token: 0x06000AF5 RID: 2805 RVA: 0x0003E5A0 File Offset: 0x0003C7A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502087, XrefRangeEnd = 502163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWellFormedWriter(XmlWriter writer, XmlWriterSettings settings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr__ctor_Internal_Void_XmlWriter_XmlWriterSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0003E61C File Offset: 0x0003C81C
		public unsafe override WriteState WriteState
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502163, XrefRangeEnd = 502164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_get_WriteState_Public_Virtual_get_WriteState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0003E678 File Offset: 0x0003C878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502164, XrefRangeEnd = 502165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteStartDocument()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartDocument_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0003E6C8 File Offset: 0x0003C8C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502165, XrefRangeEnd = 502167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteStartDocument(bool standalone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref standalone;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartDocument_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0003E728 File Offset: 0x0003C928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502167, XrefRangeEnd = 502169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteEndDocument()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteEndDocument_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0003E778 File Offset: 0x0003C978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502169, XrefRangeEnd = 502183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pubid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sysid);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(subset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteDocType_Public_Virtual_Void_String_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0003E824 File Offset: 0x0003CA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502183, XrefRangeEnd = 502202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteStartElement(string prefix, string localName, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartElement_Public_Virtual_Void_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0003E8B8 File Offset: 0x0003CAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502202, XrefRangeEnd = 502205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteEndElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteEndElement_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0003E908 File Offset: 0x0003CB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502205, XrefRangeEnd = 502208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteFullEndElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteFullEndElement_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0003E958 File Offset: 0x0003CB58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502208, XrefRangeEnd = 502268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteStartAttribute(string prefix, string localName, string namespaceName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartAttribute_Public_Virtual_Void_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0003E9EC File Offset: 0x0003CBEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502268, XrefRangeEnd = 502332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteEndAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteEndAttribute_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0003EA3C File Offset: 0x0003CC3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502332, XrefRangeEnd = 502335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteCData(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteCData_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0003EAA0 File Offset: 0x0003CCA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502335, XrefRangeEnd = 502338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteComment(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteComment_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0003EB04 File Offset: 0x0003CD04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502338, XrefRangeEnd = 502348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteProcessingInstruction(string name, string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteProcessingInstruction_Public_Virtual_Void_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0003EB80 File Offset: 0x0003CD80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502348, XrefRangeEnd = 502352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteEntityRef(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteEntityRef_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0003EBE4 File Offset: 0x0003CDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502352, XrefRangeEnd = 502359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteCharEntity(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteCharEntity_Public_Virtual_Void_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0003EC44 File Offset: 0x0003CE44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502359, XrefRangeEnd = 502366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSurrogateCharEntity(char lowChar, char highChar)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteSurrogateCharEntity_Public_Virtual_Void_Char_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0003ECB8 File Offset: 0x0003CEB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502366, XrefRangeEnd = 502373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteWhitespace(string ws)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ws);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteWhitespace_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0003ED1C File Offset: 0x0003CF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502373, XrefRangeEnd = 502377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteString(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteString_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0003ED80 File Offset: 0x0003CF80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502377, XrefRangeEnd = 502381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteChars(Il2CppStructArray<char> buffer, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteChars_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0003EE0C File Offset: 0x0003D00C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502381, XrefRangeEnd = 502385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteRaw(Il2CppStructArray<char> buffer, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteRaw_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0003EE98 File Offset: 0x0003D098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502385, XrefRangeEnd = 502389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteRaw(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteRaw_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0003EEFC File Offset: 0x0003D0FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502389, XrefRangeEnd = 502391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteBase64(Il2CppStructArray<byte> buffer, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteBase64_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0003EF88 File Offset: 0x0003D188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502391, XrefRangeEnd = 502396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_Close_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0003EFD8 File Offset: 0x0003D1D8
		[CallerCount(0)]
		public unsafe override void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0003F028 File Offset: 0x0003D228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502396, XrefRangeEnd = 502404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string LookupPrefix(string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_LookupPrefix_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0003F098 File Offset: 0x0003D298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502404, XrefRangeEnd = 502409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteValue(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteValue_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0003F0FC File Offset: 0x0003D2FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502409, XrefRangeEnd = 502411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteBinHex(Il2CppStructArray<byte> buffer, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlWellFormedWriter.NativeMethodInfoPtr_WriteBinHex_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0003F188 File Offset: 0x0003D388
		public unsafe XmlRawWriter RawWriter
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_get_RawWriter_Internal_get_XmlRawWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlRawWriter>(intPtr3) : null;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x0003F1E0 File Offset: 0x0003D3E0
		public unsafe bool SaveAttrValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_get_SaveAttrValue_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x0003F230 File Offset: 0x0003D430
		public unsafe bool InBase64
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_get_InBase64_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0003F280 File Offset: 0x0003D480
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 502417, RefRangeEnd = 502421, XrefRangeStart = 502411, XrefRangeEnd = 502417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute special)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref special;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_SetSpecialAttribute_Private_Void_SpecialAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0003F2D4 File Offset: 0x0003D4D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 502429, RefRangeEnd = 502431, XrefRangeStart = 502421, XrefRangeEnd = 502429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteStartDocumentImpl(XmlStandalone standalone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref standalone;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartDocumentImpl_Private_Void_XmlStandalone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0003F328 File Offset: 0x0003D528
		[CallerCount(0)]
		public unsafe void StartFragment()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_StartFragment_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0003F36C File Offset: 0x0003D56C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 502456, RefRangeEnd = 502458, XrefRangeStart = 502431, XrefRangeEnd = 502456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushNamespaceImplicit(string prefix, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_PushNamespaceImplicit_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0003F3E0 File Offset: 0x0003D5E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 502486, RefRangeEnd = 502488, XrefRangeStart = 502458, XrefRangeEnd = 502486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PushNamespaceExplicit(string prefix, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_PushNamespaceExplicit_Private_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0003F460 File Offset: 0x0003D660
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 502503, RefRangeEnd = 502505, XrefRangeStart = 502488, XrefRangeEnd = 502503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNamespace(string prefix, string ns, XmlWellFormedWriter.NamespaceKind kind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_AddNamespace_Private_Void_String_String_NamespaceKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0003F4E4 File Offset: 0x0003D6E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 502511, RefRangeEnd = 502512, XrefRangeStart = 502505, XrefRangeEnd = 502511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToNamespaceHashtable(int namespaceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref namespaceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_AddToNamespaceHashtable_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0003F538 File Offset: 0x0003D738
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 502514, RefRangeEnd = 502516, XrefRangeStart = 502512, XrefRangeEnd = 502514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LookupNamespaceIndex(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_LookupNamespaceIndex_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0003F5A0 File Offset: 0x0003D7A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 502523, RefRangeEnd = 502525, XrefRangeStart = 502516, XrefRangeEnd = 502523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopNamespaces(int indexFrom, int indexTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref indexFrom;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexTo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_PopNamespaces_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0003F608 File Offset: 0x0003D808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502525, XrefRangeEnd = 502538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlException DupAttrException(string prefix, string localName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_DupAttrException_Private_Static_XmlException_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlException>(intPtr3) : null;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0003F680 File Offset: 0x0003D880
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 502542, RefRangeEnd = 502567, XrefRangeStart = 502538, XrefRangeEnd = 502542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdvanceState(XmlWellFormedWriter.Token token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_AdvanceState_Private_Void_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0003F6D4 File Offset: 0x0003D8D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 502576, RefRangeEnd = 502577, XrefRangeStart = 502567, XrefRangeEnd = 502576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartElementContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_StartElementContent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0003F718 File Offset: 0x0003D918
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 502582, RefRangeEnd = 502583, XrefRangeStart = 502577, XrefRangeEnd = 502582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetStateName(XmlWellFormedWriter.State state)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_GetStateName_Private_Static_String_State_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0003F768 File Offset: 0x0003D968
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 502587, RefRangeEnd = 502593, XrefRangeStart = 502583, XrefRangeEnd = 502587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string LookupNamespace(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_LookupNamespace_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0003F7CC File Offset: 0x0003D9CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502593, XrefRangeEnd = 502595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string LookupLocalNamespace(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_LookupLocalNamespace_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0003F830 File Offset: 0x0003DA30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 502612, RefRangeEnd = 502614, XrefRangeStart = 502595, XrefRangeEnd = 502612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GeneratePrefix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_GeneratePrefix_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0003F87C File Offset: 0x0003DA7C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 502616, RefRangeEnd = 502622, XrefRangeStart = 502614, XrefRangeEnd = 502616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNCName(string ncname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ncname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_CheckNCName_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0003F8D8 File Offset: 0x0003DAD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502622, XrefRangeEnd = 502639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception InvalidCharsException(string name, int badCharIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref badCharIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_InvalidCharsException_Private_Static_Exception_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0003F94C File Offset: 0x0003DB4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502639, XrefRangeEnd = 502673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowInvalidStateTransition(XmlWellFormedWriter.Token token, XmlWellFormedWriter.State currentState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_ThrowInvalidStateTransition_Private_Void_Token_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0003F9B4 File Offset: 0x0003DBB4
		public unsafe bool IsClosedOrErrorState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_get_IsClosedOrErrorState_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0003FA04 File Offset: 0x0003DC04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 502689, RefRangeEnd = 502690, XrefRangeStart = 502673, XrefRangeEnd = 502689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAttribute(string prefix, string localName, string namespaceName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_AddAttribute_Private_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0003FA90 File Offset: 0x0003DC90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 502699, RefRangeEnd = 502701, XrefRangeStart = 502690, XrefRangeEnd = 502699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToAttrHashTable(int attributeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attributeIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NativeMethodInfoPtr_AddToAttrHashTable_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0003FAE4 File Offset: 0x0003DCE4
		// Note: this type is marked as 'beforefieldinit'.
		static XmlWellFormedWriter()
		{
			Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlWellFormedWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr);
			XmlWellFormedWriter.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "writer");
			XmlWellFormedWriter.NativeFieldInfoPtr_rawWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "rawWriter");
			XmlWellFormedWriter.NativeFieldInfoPtr_predefinedNamespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "predefinedNamespaces");
			XmlWellFormedWriter.NativeFieldInfoPtr_nsStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "nsStack");
			XmlWellFormedWriter.NativeFieldInfoPtr_nsTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "nsTop");
			XmlWellFormedWriter.NativeFieldInfoPtr_nsHashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "nsHashtable");
			XmlWellFormedWriter.NativeFieldInfoPtr_useNsHashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "useNsHashtable");
			XmlWellFormedWriter.NativeFieldInfoPtr_elemScopeStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "elemScopeStack");
			XmlWellFormedWriter.NativeFieldInfoPtr_elemTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "elemTop");
			XmlWellFormedWriter.NativeFieldInfoPtr_attrStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "attrStack");
			XmlWellFormedWriter.NativeFieldInfoPtr_attrCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "attrCount");
			XmlWellFormedWriter.NativeFieldInfoPtr_attrHashTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "attrHashTable");
			XmlWellFormedWriter.NativeFieldInfoPtr_specAttr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "specAttr");
			XmlWellFormedWriter.NativeFieldInfoPtr_attrValueCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "attrValueCache");
			XmlWellFormedWriter.NativeFieldInfoPtr_curDeclPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "curDeclPrefix");
			XmlWellFormedWriter.NativeFieldInfoPtr_stateTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "stateTable");
			XmlWellFormedWriter.NativeFieldInfoPtr_currentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "currentState");
			XmlWellFormedWriter.NativeFieldInfoPtr_checkCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "checkCharacters");
			XmlWellFormedWriter.NativeFieldInfoPtr_omitDuplNamespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "omitDuplNamespaces");
			XmlWellFormedWriter.NativeFieldInfoPtr_writeEndDocumentOnClose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "writeEndDocumentOnClose");
			XmlWellFormedWriter.NativeFieldInfoPtr_conformanceLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "conformanceLevel");
			XmlWellFormedWriter.NativeFieldInfoPtr_dtdWritten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "dtdWritten");
			XmlWellFormedWriter.NativeFieldInfoPtr_xmlDeclFollows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "xmlDeclFollows");
			XmlWellFormedWriter.NativeFieldInfoPtr_xmlCharType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "xmlCharType");
			XmlWellFormedWriter.NativeFieldInfoPtr_hasher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "hasher");
			XmlWellFormedWriter.NativeFieldInfoPtr_stateName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "stateName");
			XmlWellFormedWriter.NativeFieldInfoPtr_tokenName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "tokenName");
			XmlWellFormedWriter.NativeFieldInfoPtr_state2WriteState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "state2WriteState");
			XmlWellFormedWriter.NativeFieldInfoPtr_StateTableDocument = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "StateTableDocument");
			XmlWellFormedWriter.NativeFieldInfoPtr_StateTableAuto = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "StateTableAuto");
			XmlWellFormedWriter.NativeMethodInfoPtr__ctor_Internal_Void_XmlWriter_XmlWriterSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664877);
			XmlWellFormedWriter.NativeMethodInfoPtr_get_WriteState_Public_Virtual_get_WriteState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664878);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartDocument_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664879);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartDocument_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664880);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteEndDocument_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664881);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteDocType_Public_Virtual_Void_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664882);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartElement_Public_Virtual_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664883);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteEndElement_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664884);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteFullEndElement_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664885);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartAttribute_Public_Virtual_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664886);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteEndAttribute_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664887);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteCData_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664888);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteComment_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664889);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteProcessingInstruction_Public_Virtual_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664890);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteEntityRef_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664891);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteCharEntity_Public_Virtual_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664892);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteSurrogateCharEntity_Public_Virtual_Void_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664893);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteWhitespace_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664894);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteString_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664895);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteChars_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664896);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteRaw_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664897);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteRaw_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664898);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteBase64_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664899);
			XmlWellFormedWriter.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664900);
			XmlWellFormedWriter.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664901);
			XmlWellFormedWriter.NativeMethodInfoPtr_LookupPrefix_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664902);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteValue_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664903);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteBinHex_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664904);
			XmlWellFormedWriter.NativeMethodInfoPtr_get_RawWriter_Internal_get_XmlRawWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664905);
			XmlWellFormedWriter.NativeMethodInfoPtr_get_SaveAttrValue_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664906);
			XmlWellFormedWriter.NativeMethodInfoPtr_get_InBase64_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664907);
			XmlWellFormedWriter.NativeMethodInfoPtr_SetSpecialAttribute_Private_Void_SpecialAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664908);
			XmlWellFormedWriter.NativeMethodInfoPtr_WriteStartDocumentImpl_Private_Void_XmlStandalone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664909);
			XmlWellFormedWriter.NativeMethodInfoPtr_StartFragment_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664910);
			XmlWellFormedWriter.NativeMethodInfoPtr_PushNamespaceImplicit_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664911);
			XmlWellFormedWriter.NativeMethodInfoPtr_PushNamespaceExplicit_Private_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664912);
			XmlWellFormedWriter.NativeMethodInfoPtr_AddNamespace_Private_Void_String_String_NamespaceKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664913);
			XmlWellFormedWriter.NativeMethodInfoPtr_AddToNamespaceHashtable_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664914);
			XmlWellFormedWriter.NativeMethodInfoPtr_LookupNamespaceIndex_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664915);
			XmlWellFormedWriter.NativeMethodInfoPtr_PopNamespaces_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664916);
			XmlWellFormedWriter.NativeMethodInfoPtr_DupAttrException_Private_Static_XmlException_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664917);
			XmlWellFormedWriter.NativeMethodInfoPtr_AdvanceState_Private_Void_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664918);
			XmlWellFormedWriter.NativeMethodInfoPtr_StartElementContent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664919);
			XmlWellFormedWriter.NativeMethodInfoPtr_GetStateName_Private_Static_String_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664920);
			XmlWellFormedWriter.NativeMethodInfoPtr_LookupNamespace_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664921);
			XmlWellFormedWriter.NativeMethodInfoPtr_LookupLocalNamespace_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664922);
			XmlWellFormedWriter.NativeMethodInfoPtr_GeneratePrefix_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664923);
			XmlWellFormedWriter.NativeMethodInfoPtr_CheckNCName_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664924);
			XmlWellFormedWriter.NativeMethodInfoPtr_InvalidCharsException_Private_Static_Exception_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664925);
			XmlWellFormedWriter.NativeMethodInfoPtr_ThrowInvalidStateTransition_Private_Void_Token_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664926);
			XmlWellFormedWriter.NativeMethodInfoPtr_get_IsClosedOrErrorState_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664927);
			XmlWellFormedWriter.NativeMethodInfoPtr_AddAttribute_Private_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664928);
			XmlWellFormedWriter.NativeMethodInfoPtr_AddToAttrHashTable_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, 100664929);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00019638 File Offset: 0x00017838
		public XmlWellFormedWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00040190 File Offset: 0x0003E390
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x000401C4 File Offset: 0x0003E3C4
		public unsafe XmlWriter writer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_writer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x000401EC File Offset: 0x0003E3EC
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x00040220 File Offset: 0x0003E420
		public unsafe XmlRawWriter rawWriter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_rawWriter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlRawWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_rawWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00040248 File Offset: 0x0003E448
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x0004027C File Offset: 0x0003E47C
		public unsafe IXmlNamespaceResolver predefinedNamespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_predefinedNamespaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IXmlNamespaceResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_predefinedNamespaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x000402A4 File Offset: 0x0003E4A4
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x000402D8 File Offset: 0x0003E4D8
		public unsafe Il2CppReferenceArray<XmlWellFormedWriter.Namespace> nsStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_nsStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlWellFormedWriter.Namespace>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_nsStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00040300 File Offset: 0x0003E500
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x00040328 File Offset: 0x0003E528
		public unsafe int nsTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_nsTop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_nsTop)) = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x0004034C File Offset: 0x0003E54C
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00040380 File Offset: 0x0003E580
		public unsafe Dictionary<string, int> nsHashtable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_nsHashtable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_nsHashtable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x000403A8 File Offset: 0x0003E5A8
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x000403D0 File Offset: 0x0003E5D0
		public unsafe bool useNsHashtable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_useNsHashtable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_useNsHashtable)) = value;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x000403F4 File Offset: 0x0003E5F4
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x00040428 File Offset: 0x0003E628
		public unsafe Il2CppReferenceArray<XmlWellFormedWriter.ElementScope> elemScopeStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_elemScopeStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlWellFormedWriter.ElementScope>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_elemScopeStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00040450 File Offset: 0x0003E650
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x00040478 File Offset: 0x0003E678
		public unsafe int elemTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_elemTop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_elemTop)) = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x0004049C File Offset: 0x0003E69C
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x000404D0 File Offset: 0x0003E6D0
		public unsafe Il2CppReferenceArray<XmlWellFormedWriter.AttrName> attrStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_attrStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlWellFormedWriter.AttrName>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_attrStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x000404F8 File Offset: 0x0003E6F8
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00040520 File Offset: 0x0003E720
		public unsafe int attrCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_attrCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_attrCount)) = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00040544 File Offset: 0x0003E744
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00040578 File Offset: 0x0003E778
		public unsafe Dictionary<string, int> attrHashTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_attrHashTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_attrHashTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x000405A0 File Offset: 0x0003E7A0
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x000405C8 File Offset: 0x0003E7C8
		public unsafe XmlWellFormedWriter.SpecialAttribute specAttr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_specAttr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_specAttr)) = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x000405EC File Offset: 0x0003E7EC
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x00040620 File Offset: 0x0003E820
		public unsafe XmlWellFormedWriter.AttributeValueCache attrValueCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_attrValueCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlWellFormedWriter.AttributeValueCache>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_attrValueCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00040648 File Offset: 0x0003E848
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00040671 File Offset: 0x0003E871
		public unsafe string curDeclPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_curDeclPrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_curDeclPrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00040698 File Offset: 0x0003E898
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x000406CC File Offset: 0x0003E8CC
		public unsafe Il2CppStructArray<XmlWellFormedWriter.State> stateTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_stateTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XmlWellFormedWriter.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_stateTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x000406F4 File Offset: 0x0003E8F4
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x0004071C File Offset: 0x0003E91C
		public unsafe XmlWellFormedWriter.State currentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_currentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_currentState)) = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x00040740 File Offset: 0x0003E940
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x00040768 File Offset: 0x0003E968
		public unsafe bool checkCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_checkCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_checkCharacters)) = value;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0004078C File Offset: 0x0003E98C
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x000407B4 File Offset: 0x0003E9B4
		public unsafe bool omitDuplNamespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_omitDuplNamespaces);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_omitDuplNamespaces)) = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x000407D8 File Offset: 0x0003E9D8
		// (set) Token: 0x06000B53 RID: 2899 RVA: 0x00040800 File Offset: 0x0003EA00
		public unsafe bool writeEndDocumentOnClose
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_writeEndDocumentOnClose);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_writeEndDocumentOnClose)) = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00040824 File Offset: 0x0003EA24
		// (set) Token: 0x06000B55 RID: 2901 RVA: 0x0004084C File Offset: 0x0003EA4C
		public unsafe ConformanceLevel conformanceLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_conformanceLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_conformanceLevel)) = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00040870 File Offset: 0x0003EA70
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x00040898 File Offset: 0x0003EA98
		public unsafe bool dtdWritten
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_dtdWritten);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_dtdWritten)) = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x000408BC File Offset: 0x0003EABC
		// (set) Token: 0x06000B59 RID: 2905 RVA: 0x000408E4 File Offset: 0x0003EAE4
		public unsafe bool xmlDeclFollows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_xmlDeclFollows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_xmlDeclFollows)) = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x00040908 File Offset: 0x0003EB08
		// (set) Token: 0x06000B5B RID: 2907 RVA: 0x0004093A File Offset: 0x0003EB3A
		public XmlCharType xmlCharType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_xmlCharType);
				return new XmlCharType(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_xmlCharType), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x00040970 File Offset: 0x0003EB70
		// (set) Token: 0x06000B5D RID: 2909 RVA: 0x000409A4 File Offset: 0x0003EBA4
		public unsafe SecureStringHasher hasher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_hasher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecureStringHasher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NativeFieldInfoPtr_hasher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x000409CC File Offset: 0x0003EBCC
		// (set) Token: 0x06000B5F RID: 2911 RVA: 0x000409F7 File Offset: 0x0003EBF7
		public unsafe static Il2CppStringArray stateName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlWellFormedWriter.NativeFieldInfoPtr_stateName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlWellFormedWriter.NativeFieldInfoPtr_stateName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x00040A0C File Offset: 0x0003EC0C
		// (set) Token: 0x06000B61 RID: 2913 RVA: 0x00040A37 File Offset: 0x0003EC37
		public unsafe static Il2CppStringArray tokenName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlWellFormedWriter.NativeFieldInfoPtr_tokenName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlWellFormedWriter.NativeFieldInfoPtr_tokenName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x00040A4C File Offset: 0x0003EC4C
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x00040A77 File Offset: 0x0003EC77
		public unsafe static Il2CppStructArray<WriteState> state2WriteState
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlWellFormedWriter.NativeFieldInfoPtr_state2WriteState, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<WriteState>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlWellFormedWriter.NativeFieldInfoPtr_state2WriteState, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00040A8C File Offset: 0x0003EC8C
		// (set) Token: 0x06000B65 RID: 2917 RVA: 0x00040AB7 File Offset: 0x0003ECB7
		public unsafe static Il2CppStructArray<XmlWellFormedWriter.State> StateTableDocument
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlWellFormedWriter.NativeFieldInfoPtr_StateTableDocument, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XmlWellFormedWriter.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlWellFormedWriter.NativeFieldInfoPtr_StateTableDocument, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x00040ACC File Offset: 0x0003ECCC
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x00040AF7 File Offset: 0x0003ECF7
		public unsafe static Il2CppStructArray<XmlWellFormedWriter.State> StateTableAuto
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlWellFormedWriter.NativeFieldInfoPtr_StateTableAuto, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XmlWellFormedWriter.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlWellFormedWriter.NativeFieldInfoPtr_StateTableAuto, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000950 RID: 2384
		private static readonly IntPtr NativeFieldInfoPtr_writer;

		// Token: 0x04000951 RID: 2385
		private static readonly IntPtr NativeFieldInfoPtr_rawWriter;

		// Token: 0x04000952 RID: 2386
		private static readonly IntPtr NativeFieldInfoPtr_predefinedNamespaces;

		// Token: 0x04000953 RID: 2387
		private static readonly IntPtr NativeFieldInfoPtr_nsStack;

		// Token: 0x04000954 RID: 2388
		private static readonly IntPtr NativeFieldInfoPtr_nsTop;

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeFieldInfoPtr_nsHashtable;

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeFieldInfoPtr_useNsHashtable;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeFieldInfoPtr_elemScopeStack;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeFieldInfoPtr_elemTop;

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeFieldInfoPtr_attrStack;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeFieldInfoPtr_attrCount;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeFieldInfoPtr_attrHashTable;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeFieldInfoPtr_specAttr;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeFieldInfoPtr_attrValueCache;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeFieldInfoPtr_curDeclPrefix;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeFieldInfoPtr_stateTable;

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeFieldInfoPtr_currentState;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeFieldInfoPtr_checkCharacters;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeFieldInfoPtr_omitDuplNamespaces;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeFieldInfoPtr_writeEndDocumentOnClose;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeFieldInfoPtr_conformanceLevel;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeFieldInfoPtr_dtdWritten;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeFieldInfoPtr_xmlDeclFollows;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeFieldInfoPtr_xmlCharType;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeFieldInfoPtr_hasher;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeFieldInfoPtr_stateName;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeFieldInfoPtr_tokenName;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeFieldInfoPtr_state2WriteState;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeFieldInfoPtr_StateTableDocument;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeFieldInfoPtr_StateTableAuto;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlWriter_XmlWriterSettings_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_get_WriteState_Public_Virtual_get_WriteState_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_WriteStartDocument_Public_Virtual_Void_0;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeMethodInfoPtr_WriteStartDocument_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeMethodInfoPtr_WriteEndDocument_Public_Virtual_Void_0;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeMethodInfoPtr_WriteDocType_Public_Virtual_Void_String_String_String_String_0;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr_WriteStartElement_Public_Virtual_Void_String_String_String_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr_WriteEndElement_Public_Virtual_Void_0;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeMethodInfoPtr_WriteFullEndElement_Public_Virtual_Void_0;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeMethodInfoPtr_WriteStartAttribute_Public_Virtual_Void_String_String_String_0;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeMethodInfoPtr_WriteEndAttribute_Public_Virtual_Void_0;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeMethodInfoPtr_WriteCData_Public_Virtual_Void_String_0;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeMethodInfoPtr_WriteComment_Public_Virtual_Void_String_0;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeMethodInfoPtr_WriteProcessingInstruction_Public_Virtual_Void_String_String_0;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeMethodInfoPtr_WriteEntityRef_Public_Virtual_Void_String_0;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeMethodInfoPtr_WriteCharEntity_Public_Virtual_Void_Char_0;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeMethodInfoPtr_WriteSurrogateCharEntity_Public_Virtual_Void_Char_Char_0;

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeMethodInfoPtr_WriteWhitespace_Public_Virtual_Void_String_0;

		// Token: 0x04000980 RID: 2432
		private static readonly IntPtr NativeMethodInfoPtr_WriteString_Public_Virtual_Void_String_0;

		// Token: 0x04000981 RID: 2433
		private static readonly IntPtr NativeMethodInfoPtr_WriteChars_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000982 RID: 2434
		private static readonly IntPtr NativeMethodInfoPtr_WriteRaw_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000983 RID: 2435
		private static readonly IntPtr NativeMethodInfoPtr_WriteRaw_Public_Virtual_Void_String_0;

		// Token: 0x04000984 RID: 2436
		private static readonly IntPtr NativeMethodInfoPtr_WriteBase64_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000985 RID: 2437
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

		// Token: 0x04000986 RID: 2438
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_Void_0;

		// Token: 0x04000987 RID: 2439
		private static readonly IntPtr NativeMethodInfoPtr_LookupPrefix_Public_Virtual_String_String_0;

		// Token: 0x04000988 RID: 2440
		private static readonly IntPtr NativeMethodInfoPtr_WriteValue_Public_Virtual_Void_String_0;

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeMethodInfoPtr_WriteBinHex_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeMethodInfoPtr_get_RawWriter_Internal_get_XmlRawWriter_0;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeMethodInfoPtr_get_SaveAttrValue_Private_get_Boolean_0;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeMethodInfoPtr_get_InBase64_Private_get_Boolean_0;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeMethodInfoPtr_SetSpecialAttribute_Private_Void_SpecialAttribute_0;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeMethodInfoPtr_WriteStartDocumentImpl_Private_Void_XmlStandalone_0;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeMethodInfoPtr_StartFragment_Private_Void_0;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeMethodInfoPtr_PushNamespaceImplicit_Private_Void_String_String_0;

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeMethodInfoPtr_PushNamespaceExplicit_Private_Boolean_String_String_0;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeMethodInfoPtr_AddNamespace_Private_Void_String_String_NamespaceKind_0;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeMethodInfoPtr_AddToNamespaceHashtable_Private_Void_Int32_0;

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeMethodInfoPtr_LookupNamespaceIndex_Private_Int32_String_0;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeMethodInfoPtr_PopNamespaces_Private_Void_Int32_Int32_0;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeMethodInfoPtr_DupAttrException_Private_Static_XmlException_String_String_0;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeMethodInfoPtr_AdvanceState_Private_Void_Token_0;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeMethodInfoPtr_StartElementContent_Private_Void_0;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeMethodInfoPtr_GetStateName_Private_Static_String_State_0;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeMethodInfoPtr_LookupNamespace_Internal_String_String_0;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeMethodInfoPtr_LookupLocalNamespace_Private_String_String_0;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeMethodInfoPtr_GeneratePrefix_Private_String_0;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeMethodInfoPtr_CheckNCName_Private_Void_String_0;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeMethodInfoPtr_InvalidCharsException_Private_Static_Exception_String_Int32_0;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidStateTransition_Private_Void_Token_State_0;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeMethodInfoPtr_get_IsClosedOrErrorState_Private_get_Boolean_0;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeMethodInfoPtr_AddAttribute_Private_Void_String_String_String_0;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeMethodInfoPtr_AddToAttrHashTable_Private_Void_Int32_0;

		// Token: 0x02000075 RID: 117
		public enum State
		{
			// Token: 0x040009A4 RID: 2468
			Start,
			// Token: 0x040009A5 RID: 2469
			TopLevel,
			// Token: 0x040009A6 RID: 2470
			Document,
			// Token: 0x040009A7 RID: 2471
			Element,
			// Token: 0x040009A8 RID: 2472
			Content,
			// Token: 0x040009A9 RID: 2473
			B64Content,
			// Token: 0x040009AA RID: 2474
			B64Attribute,
			// Token: 0x040009AB RID: 2475
			AfterRootEle,
			// Token: 0x040009AC RID: 2476
			Attribute,
			// Token: 0x040009AD RID: 2477
			SpecialAttr,
			// Token: 0x040009AE RID: 2478
			EndDocument,
			// Token: 0x040009AF RID: 2479
			RootLevelAttr,
			// Token: 0x040009B0 RID: 2480
			RootLevelSpecAttr,
			// Token: 0x040009B1 RID: 2481
			RootLevelB64Attr,
			// Token: 0x040009B2 RID: 2482
			AfterRootLevelAttr,
			// Token: 0x040009B3 RID: 2483
			Closed,
			// Token: 0x040009B4 RID: 2484
			Error,
			// Token: 0x040009B5 RID: 2485
			StartContent = 101,
			// Token: 0x040009B6 RID: 2486
			StartContentEle,
			// Token: 0x040009B7 RID: 2487
			StartContentB64,
			// Token: 0x040009B8 RID: 2488
			StartDoc,
			// Token: 0x040009B9 RID: 2489
			StartDocEle = 106,
			// Token: 0x040009BA RID: 2490
			EndAttrSEle,
			// Token: 0x040009BB RID: 2491
			EndAttrEEle,
			// Token: 0x040009BC RID: 2492
			EndAttrSCont,
			// Token: 0x040009BD RID: 2493
			EndAttrSAttr = 111,
			// Token: 0x040009BE RID: 2494
			PostB64Cont,
			// Token: 0x040009BF RID: 2495
			PostB64Attr,
			// Token: 0x040009C0 RID: 2496
			PostB64RootAttr,
			// Token: 0x040009C1 RID: 2497
			StartFragEle,
			// Token: 0x040009C2 RID: 2498
			StartFragCont,
			// Token: 0x040009C3 RID: 2499
			StartFragB64,
			// Token: 0x040009C4 RID: 2500
			StartRootLevelAttr
		}

		// Token: 0x02000076 RID: 118
		public enum Token
		{
			// Token: 0x040009C6 RID: 2502
			StartDocument,
			// Token: 0x040009C7 RID: 2503
			EndDocument,
			// Token: 0x040009C8 RID: 2504
			PI,
			// Token: 0x040009C9 RID: 2505
			Comment,
			// Token: 0x040009CA RID: 2506
			Dtd,
			// Token: 0x040009CB RID: 2507
			StartElement,
			// Token: 0x040009CC RID: 2508
			EndElement,
			// Token: 0x040009CD RID: 2509
			StartAttribute,
			// Token: 0x040009CE RID: 2510
			EndAttribute,
			// Token: 0x040009CF RID: 2511
			Text,
			// Token: 0x040009D0 RID: 2512
			CData,
			// Token: 0x040009D1 RID: 2513
			AtomicValue,
			// Token: 0x040009D2 RID: 2514
			Base64,
			// Token: 0x040009D3 RID: 2515
			RawData,
			// Token: 0x040009D4 RID: 2516
			Whitespace
		}

		// Token: 0x02000077 RID: 119
		public class NamespaceResolverProxy : Object
		{
			// Token: 0x06000B68 RID: 2920 RVA: 0x00040B0C File Offset: 0x0003ED0C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NamespaceResolverProxy(XmlWellFormedWriter wfWriter)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWellFormedWriter.NamespaceResolverProxy>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(wfWriter);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NamespaceResolverProxy.NativeMethodInfoPtr__ctor_Internal_Void_XmlWellFormedWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B69 RID: 2921 RVA: 0x00040B70 File Offset: 0x0003ED70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 501827, XrefRangeEnd = 501833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IDictionary<string, string> System_Xml_IXmlNamespaceResolver_GetNamespacesInScope(XmlNamespaceScope scope)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref scope;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NamespaceResolverProxy.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
				}
			}

			// Token: 0x06000B6A RID: 2922 RVA: 0x00040BD8 File Offset: 0x0003EDD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 501833, XrefRangeEnd = 501835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual string System_Xml_IXmlNamespaceResolver_LookupNamespace(string prefix)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NamespaceResolverProxy.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupNamespace_Private_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000B6B RID: 2923 RVA: 0x00040C3C File Offset: 0x0003EE3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 501835, XrefRangeEnd = 501836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual string System_Xml_IXmlNamespaceResolver_LookupPrefix(string namespaceName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.NamespaceResolverProxy.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000B6C RID: 2924 RVA: 0x00040CA0 File Offset: 0x0003EEA0
			// Note: this type is marked as 'beforefieldinit'.
			static NamespaceResolverProxy()
			{
				Il2CppClassPointerStore<XmlWellFormedWriter.NamespaceResolverProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "NamespaceResolverProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWellFormedWriter.NamespaceResolverProxy>.NativeClassPtr);
				XmlWellFormedWriter.NamespaceResolverProxy.NativeFieldInfoPtr_wfWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.NamespaceResolverProxy>.NativeClassPtr, "wfWriter");
				XmlWellFormedWriter.NamespaceResolverProxy.NativeMethodInfoPtr__ctor_Internal_Void_XmlWellFormedWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.NamespaceResolverProxy>.NativeClassPtr, 100664931);
				XmlWellFormedWriter.NamespaceResolverProxy.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.NamespaceResolverProxy>.NativeClassPtr, 100664932);
				XmlWellFormedWriter.NamespaceResolverProxy.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupNamespace_Private_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.NamespaceResolverProxy>.NativeClassPtr, 100664933);
				XmlWellFormedWriter.NamespaceResolverProxy.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.NamespaceResolverProxy>.NativeClassPtr, 100664934);
			}

			// Token: 0x06000B6D RID: 2925 RVA: 0x000021EC File Offset: 0x000003EC
			public NamespaceResolverProxy(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700038E RID: 910
			// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00040D30 File Offset: 0x0003EF30
			// (set) Token: 0x06000B6F RID: 2927 RVA: 0x00040D64 File Offset: 0x0003EF64
			public unsafe XmlWellFormedWriter wfWriter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NamespaceResolverProxy.NativeFieldInfoPtr_wfWriter);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlWellFormedWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.NamespaceResolverProxy.NativeFieldInfoPtr_wfWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040009D5 RID: 2517
			private static readonly IntPtr NativeFieldInfoPtr_wfWriter;

			// Token: 0x040009D6 RID: 2518
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlWellFormedWriter_0;

			// Token: 0x040009D7 RID: 2519
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0;

			// Token: 0x040009D8 RID: 2520
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupNamespace_Private_Virtual_Final_New_String_String_0;

			// Token: 0x040009D9 RID: 2521
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0;
		}

		// Token: 0x02000078 RID: 120
		public sealed class ElementScope : ValueType
		{
			// Token: 0x06000B70 RID: 2928 RVA: 0x00040D8C File Offset: 0x0003EF8C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501840, RefRangeEnd = 501841, XrefRangeStart = 501836, XrefRangeEnd = 501840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Set(string prefix, string localName, string namespaceUri, int prevNSTop)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prevNSTop;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.ElementScope.NativeMethodInfoPtr_Set_Internal_Void_String_String_String_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B71 RID: 2929 RVA: 0x00040E30 File Offset: 0x0003F030
			[CallerCount(0)]
			public unsafe void WriteEndElement(XmlRawWriter rawWriter)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawWriter);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.ElementScope.NativeMethodInfoPtr_WriteEndElement_Internal_Void_XmlRawWriter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B72 RID: 2930 RVA: 0x00040E90 File Offset: 0x0003F090
			[CallerCount(0)]
			public unsafe void WriteFullEndElement(XmlRawWriter rawWriter)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawWriter);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.ElementScope.NativeMethodInfoPtr_WriteFullEndElement_Internal_Void_XmlRawWriter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B73 RID: 2931 RVA: 0x00040EF0 File Offset: 0x0003F0F0
			// Note: this type is marked as 'beforefieldinit'.
			static ElementScope()
			{
				Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "ElementScope");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr);
				XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_prevNSTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, "prevNSTop");
				XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, "prefix");
				XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_localName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, "localName");
				XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_namespaceUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, "namespaceUri");
				XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_xmlSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, "xmlSpace");
				XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_xmlLang = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, "xmlLang");
				XmlWellFormedWriter.ElementScope.NativeMethodInfoPtr_Set_Internal_Void_String_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, 100664935);
				XmlWellFormedWriter.ElementScope.NativeMethodInfoPtr_WriteEndElement_Internal_Void_XmlRawWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, 100664936);
				XmlWellFormedWriter.ElementScope.NativeMethodInfoPtr_WriteFullEndElement_Internal_Void_XmlRawWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr, 100664937);
			}

			// Token: 0x06000B74 RID: 2932 RVA: 0x0000A113 File Offset: 0x00008313
			public ElementScope(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000B75 RID: 2933 RVA: 0x00040FCF File Offset: 0x0003F1CF
			public ElementScope()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWellFormedWriter.ElementScope>.NativeClassPtr))
			{
			}

			// Token: 0x1700038F RID: 911
			// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00040FE4 File Offset: 0x0003F1E4
			// (set) Token: 0x06000B77 RID: 2935 RVA: 0x0004100C File Offset: 0x0003F20C
			public unsafe int prevNSTop
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_prevNSTop);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_prevNSTop)) = value;
				}
			}

			// Token: 0x17000390 RID: 912
			// (get) Token: 0x06000B78 RID: 2936 RVA: 0x00041030 File Offset: 0x0003F230
			// (set) Token: 0x06000B79 RID: 2937 RVA: 0x00041059 File Offset: 0x0003F259
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000391 RID: 913
			// (get) Token: 0x06000B7A RID: 2938 RVA: 0x00041080 File Offset: 0x0003F280
			// (set) Token: 0x06000B7B RID: 2939 RVA: 0x000410A9 File Offset: 0x0003F2A9
			public unsafe string localName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_localName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_localName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000392 RID: 914
			// (get) Token: 0x06000B7C RID: 2940 RVA: 0x000410D0 File Offset: 0x0003F2D0
			// (set) Token: 0x06000B7D RID: 2941 RVA: 0x000410F9 File Offset: 0x0003F2F9
			public unsafe string namespaceUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_namespaceUri);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_namespaceUri), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000393 RID: 915
			// (get) Token: 0x06000B7E RID: 2942 RVA: 0x00041120 File Offset: 0x0003F320
			// (set) Token: 0x06000B7F RID: 2943 RVA: 0x00041148 File Offset: 0x0003F348
			public unsafe XmlSpace xmlSpace
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_xmlSpace);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_xmlSpace)) = value;
				}
			}

			// Token: 0x17000394 RID: 916
			// (get) Token: 0x06000B80 RID: 2944 RVA: 0x0004116C File Offset: 0x0003F36C
			// (set) Token: 0x06000B81 RID: 2945 RVA: 0x00041195 File Offset: 0x0003F395
			public unsafe string xmlLang
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_xmlLang);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.ElementScope.NativeFieldInfoPtr_xmlLang), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040009DA RID: 2522
			private static readonly IntPtr NativeFieldInfoPtr_prevNSTop;

			// Token: 0x040009DB RID: 2523
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x040009DC RID: 2524
			private static readonly IntPtr NativeFieldInfoPtr_localName;

			// Token: 0x040009DD RID: 2525
			private static readonly IntPtr NativeFieldInfoPtr_namespaceUri;

			// Token: 0x040009DE RID: 2526
			private static readonly IntPtr NativeFieldInfoPtr_xmlSpace;

			// Token: 0x040009DF RID: 2527
			private static readonly IntPtr NativeFieldInfoPtr_xmlLang;

			// Token: 0x040009E0 RID: 2528
			private static readonly IntPtr NativeMethodInfoPtr_Set_Internal_Void_String_String_String_Int32_0;

			// Token: 0x040009E1 RID: 2529
			private static readonly IntPtr NativeMethodInfoPtr_WriteEndElement_Internal_Void_XmlRawWriter_0;

			// Token: 0x040009E2 RID: 2530
			private static readonly IntPtr NativeMethodInfoPtr_WriteFullEndElement_Internal_Void_XmlRawWriter_0;
		}

		// Token: 0x02000079 RID: 121
		public enum NamespaceKind
		{
			// Token: 0x040009E4 RID: 2532
			Written,
			// Token: 0x040009E5 RID: 2533
			NeedToWrite,
			// Token: 0x040009E6 RID: 2534
			Implied,
			// Token: 0x040009E7 RID: 2535
			Special
		}

		// Token: 0x0200007A RID: 122
		public sealed class Namespace : ValueType
		{
			// Token: 0x06000B82 RID: 2946 RVA: 0x000411BC File Offset: 0x0003F3BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 501841, XrefRangeEnd = 501843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Set(string prefix, string namespaceUri, XmlWellFormedWriter.NamespaceKind kind)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.Namespace.NativeMethodInfoPtr_Set_Internal_Void_String_String_NamespaceKind_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B83 RID: 2947 RVA: 0x00041248 File Offset: 0x0003F448
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 501843, XrefRangeEnd = 501852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteDecl(XmlWriter writer, XmlRawWriter rawWriter)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rawWriter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.Namespace.NativeMethodInfoPtr_WriteDecl_Internal_Void_XmlWriter_XmlRawWriter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B84 RID: 2948 RVA: 0x000412C0 File Offset: 0x0003F4C0
			// Note: this type is marked as 'beforefieldinit'.
			static Namespace()
			{
				Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "Namespace");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr);
				XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr, "prefix");
				XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_namespaceUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr, "namespaceUri");
				XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_kind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr, "kind");
				XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_prevNsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr, "prevNsIndex");
				XmlWellFormedWriter.Namespace.NativeMethodInfoPtr_Set_Internal_Void_String_String_NamespaceKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr, 100664938);
				XmlWellFormedWriter.Namespace.NativeMethodInfoPtr_WriteDecl_Internal_Void_XmlWriter_XmlRawWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr, 100664939);
			}

			// Token: 0x06000B85 RID: 2949 RVA: 0x0000A113 File Offset: 0x00008313
			public Namespace(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000B86 RID: 2950 RVA: 0x00041363 File Offset: 0x0003F563
			public Namespace()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWellFormedWriter.Namespace>.NativeClassPtr))
			{
			}

			// Token: 0x17000395 RID: 917
			// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00041378 File Offset: 0x0003F578
			// (set) Token: 0x06000B88 RID: 2952 RVA: 0x000413A1 File Offset: 0x0003F5A1
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000396 RID: 918
			// (get) Token: 0x06000B89 RID: 2953 RVA: 0x000413C8 File Offset: 0x0003F5C8
			// (set) Token: 0x06000B8A RID: 2954 RVA: 0x000413F1 File Offset: 0x0003F5F1
			public unsafe string namespaceUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_namespaceUri);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_namespaceUri), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000397 RID: 919
			// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00041418 File Offset: 0x0003F618
			// (set) Token: 0x06000B8C RID: 2956 RVA: 0x00041440 File Offset: 0x0003F640
			public unsafe XmlWellFormedWriter.NamespaceKind kind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_kind);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_kind)) = value;
				}
			}

			// Token: 0x17000398 RID: 920
			// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00041464 File Offset: 0x0003F664
			// (set) Token: 0x06000B8E RID: 2958 RVA: 0x0004148C File Offset: 0x0003F68C
			public unsafe int prevNsIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_prevNsIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.Namespace.NativeFieldInfoPtr_prevNsIndex)) = value;
				}
			}

			// Token: 0x040009E8 RID: 2536
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x040009E9 RID: 2537
			private static readonly IntPtr NativeFieldInfoPtr_namespaceUri;

			// Token: 0x040009EA RID: 2538
			private static readonly IntPtr NativeFieldInfoPtr_kind;

			// Token: 0x040009EB RID: 2539
			private static readonly IntPtr NativeFieldInfoPtr_prevNsIndex;

			// Token: 0x040009EC RID: 2540
			private static readonly IntPtr NativeMethodInfoPtr_Set_Internal_Void_String_String_NamespaceKind_0;

			// Token: 0x040009ED RID: 2541
			private static readonly IntPtr NativeMethodInfoPtr_WriteDecl_Internal_Void_XmlWriter_XmlRawWriter_0;
		}

		// Token: 0x0200007B RID: 123
		public sealed class AttrName : ValueType
		{
			// Token: 0x06000B8F RID: 2959 RVA: 0x000414B0 File Offset: 0x0003F6B0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501855, RefRangeEnd = 501856, XrefRangeStart = 501852, XrefRangeEnd = 501855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Set(string prefix, string localName, string namespaceUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttrName.NativeMethodInfoPtr_Set_Internal_Void_String_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B90 RID: 2960 RVA: 0x00041540 File Offset: 0x0003F740
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501857, RefRangeEnd = 501858, XrefRangeStart = 501856, XrefRangeEnd = 501857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsDuplicate(string prefix, string localName, string namespaceUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttrName.NativeMethodInfoPtr_IsDuplicate_Internal_Boolean_String_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B91 RID: 2961 RVA: 0x000415DC File Offset: 0x0003F7DC
			// Note: this type is marked as 'beforefieldinit'.
			static AttrName()
			{
				Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "AttrName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr);
				XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr, "prefix");
				XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_namespaceUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr, "namespaceUri");
				XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_localName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr, "localName");
				XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr, "prev");
				XmlWellFormedWriter.AttrName.NativeMethodInfoPtr_Set_Internal_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr, 100664940);
				XmlWellFormedWriter.AttrName.NativeMethodInfoPtr_IsDuplicate_Internal_Boolean_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr, 100664941);
			}

			// Token: 0x06000B92 RID: 2962 RVA: 0x0000A113 File Offset: 0x00008313
			public AttrName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000B93 RID: 2963 RVA: 0x0004167F File Offset: 0x0003F87F
			public AttrName()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWellFormedWriter.AttrName>.NativeClassPtr))
			{
			}

			// Token: 0x17000399 RID: 921
			// (get) Token: 0x06000B94 RID: 2964 RVA: 0x00041694 File Offset: 0x0003F894
			// (set) Token: 0x06000B95 RID: 2965 RVA: 0x000416BD File Offset: 0x0003F8BD
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700039A RID: 922
			// (get) Token: 0x06000B96 RID: 2966 RVA: 0x000416E4 File Offset: 0x0003F8E4
			// (set) Token: 0x06000B97 RID: 2967 RVA: 0x0004170D File Offset: 0x0003F90D
			public unsafe string namespaceUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_namespaceUri);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_namespaceUri), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700039B RID: 923
			// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00041734 File Offset: 0x0003F934
			// (set) Token: 0x06000B99 RID: 2969 RVA: 0x0004175D File Offset: 0x0003F95D
			public unsafe string localName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_localName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_localName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700039C RID: 924
			// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00041784 File Offset: 0x0003F984
			// (set) Token: 0x06000B9B RID: 2971 RVA: 0x000417AC File Offset: 0x0003F9AC
			public unsafe int prev
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_prev);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttrName.NativeFieldInfoPtr_prev)) = value;
				}
			}

			// Token: 0x040009EE RID: 2542
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x040009EF RID: 2543
			private static readonly IntPtr NativeFieldInfoPtr_namespaceUri;

			// Token: 0x040009F0 RID: 2544
			private static readonly IntPtr NativeFieldInfoPtr_localName;

			// Token: 0x040009F1 RID: 2545
			private static readonly IntPtr NativeFieldInfoPtr_prev;

			// Token: 0x040009F2 RID: 2546
			private static readonly IntPtr NativeMethodInfoPtr_Set_Internal_Void_String_String_String_0;

			// Token: 0x040009F3 RID: 2547
			private static readonly IntPtr NativeMethodInfoPtr_IsDuplicate_Internal_Boolean_String_String_String_0;
		}

		// Token: 0x0200007C RID: 124
		public enum SpecialAttribute
		{
			// Token: 0x040009F5 RID: 2549
			No,
			// Token: 0x040009F6 RID: 2550
			DefaultXmlns,
			// Token: 0x040009F7 RID: 2551
			PrefixedXmlns,
			// Token: 0x040009F8 RID: 2552
			XmlSpace,
			// Token: 0x040009F9 RID: 2553
			XmlLang
		}

		// Token: 0x0200007D RID: 125
		public class AttributeValueCache : Object
		{
			// Token: 0x170003A2 RID: 930
			// (get) Token: 0x06000B9C RID: 2972 RVA: 0x000417D0 File Offset: 0x0003F9D0
			public unsafe string StringValue
			{
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 501866, RefRangeEnd = 501870, XrefRangeStart = 501866, XrefRangeEnd = 501866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_get_StringValue_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000B9D RID: 2973 RVA: 0x0004181C File Offset: 0x0003FA1C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501898, RefRangeEnd = 501899, XrefRangeStart = 501870, XrefRangeEnd = 501898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteEntityRef(string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteEntityRef_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B9E RID: 2974 RVA: 0x00041878 File Offset: 0x0003FA78
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501907, RefRangeEnd = 501908, XrefRangeStart = 501899, XrefRangeEnd = 501907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteCharEntity(char ch)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ch;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteCharEntity_Internal_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B9F RID: 2975 RVA: 0x000418CC File Offset: 0x0003FACC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501919, RefRangeEnd = 501920, XrefRangeStart = 501908, XrefRangeEnd = 501919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteSurrogateCharEntity_Internal_Void_Char_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BA0 RID: 2976 RVA: 0x00041934 File Offset: 0x0003FB34
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501926, RefRangeEnd = 501927, XrefRangeStart = 501920, XrefRangeEnd = 501926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteWhitespace(string ws)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(ws);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteWhitespace_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000BA1 RID: 2977 RVA: 0x00041990 File Offset: 0x0003FB90
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501934, RefRangeEnd = 501935, XrefRangeStart = 501927, XrefRangeEnd = 501934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteString(string text)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteString_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000BA2 RID: 2978 RVA: 0x000419EC File Offset: 0x0003FBEC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501946, RefRangeEnd = 501947, XrefRangeStart = 501935, XrefRangeEnd = 501946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteChars(Il2CppStructArray<char> buffer, int index, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteChars_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BA3 RID: 2979 RVA: 0x00041A6C File Offset: 0x0003FC6C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501958, RefRangeEnd = 501959, XrefRangeStart = 501947, XrefRangeEnd = 501958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteRaw(Il2CppStructArray<char> buffer, int index, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteRaw_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BA4 RID: 2980 RVA: 0x00041AEC File Offset: 0x0003FCEC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501965, RefRangeEnd = 501966, XrefRangeStart = 501959, XrefRangeEnd = 501965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteRaw(string data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteRaw_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000BA5 RID: 2981 RVA: 0x00041B48 File Offset: 0x0003FD48
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501972, RefRangeEnd = 501973, XrefRangeStart = 501966, XrefRangeEnd = 501972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteValue(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteValue_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000BA6 RID: 2982 RVA: 0x00041BA4 File Offset: 0x0003FDA4
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 501997, RefRangeEnd = 502003, XrefRangeStart = 501973, XrefRangeEnd = 501997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Replay(XmlWriter writer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_Replay_Internal_Void_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000BA7 RID: 2983 RVA: 0x00041C00 File Offset: 0x0003FE00
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 502036, RefRangeEnd = 502037, XrefRangeStart = 502003, XrefRangeEnd = 502036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Trim()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_Trim_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BA8 RID: 2984 RVA: 0x00041C44 File Offset: 0x0003FE44
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 502040, RefRangeEnd = 502041, XrefRangeStart = 502037, XrefRangeEnd = 502040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BA9 RID: 2985 RVA: 0x00041C88 File Offset: 0x0003FE88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502041, XrefRangeEnd = 502045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void StartComplexValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_StartComplexValue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BAA RID: 2986 RVA: 0x00041CCC File Offset: 0x0003FECC
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 502060, RefRangeEnd = 502079, XrefRangeStart = 502045, XrefRangeEnd = 502060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType type, Object data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_AddItem_Private_Void_ItemType_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BAB RID: 2987 RVA: 0x00041D38 File Offset: 0x0003FF38
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 502086, RefRangeEnd = 502087, XrefRangeStart = 502079, XrefRangeEnd = 502086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttributeValueCache()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BAC RID: 2988 RVA: 0x00041D84 File Offset: 0x0003FF84
			// Note: this type is marked as 'beforefieldinit'.
			static AttributeValueCache()
			{
				Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlWellFormedWriter>.NativeClassPtr, "AttributeValueCache");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr);
				XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_stringValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, "stringValue");
				XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_singleStringValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, "singleStringValue");
				XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, "items");
				XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_firstItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, "firstItem");
				XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_lastItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, "lastItem");
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_get_StringValue_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664942);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteEntityRef_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664943);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteCharEntity_Internal_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664944);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteSurrogateCharEntity_Internal_Void_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664945);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteWhitespace_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664946);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteString_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664947);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteChars_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664948);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteRaw_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664949);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteRaw_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664950);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_WriteValue_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664951);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_Replay_Internal_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664952);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_Trim_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664953);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664954);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_StartComplexValue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664955);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr_AddItem_Private_Void_ItemType_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664956);
				XmlWellFormedWriter.AttributeValueCache.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, 100664957);
			}

			// Token: 0x06000BAD RID: 2989 RVA: 0x000021EC File Offset: 0x000003EC
			public AttributeValueCache(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700039D RID: 925
			// (get) Token: 0x06000BAE RID: 2990 RVA: 0x00041F54 File Offset: 0x00040154
			// (set) Token: 0x06000BAF RID: 2991 RVA: 0x00041F88 File Offset: 0x00040188
			public unsafe StringBuilder stringValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_stringValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_stringValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700039E RID: 926
			// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00041FB0 File Offset: 0x000401B0
			// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x00041FD9 File Offset: 0x000401D9
			public unsafe string singleStringValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_singleStringValue);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_singleStringValue), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700039F RID: 927
			// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x00042000 File Offset: 0x00040200
			// (set) Token: 0x06000BB3 RID: 2995 RVA: 0x00042034 File Offset: 0x00040234
			public unsafe Il2CppReferenceArray<XmlWellFormedWriter.AttributeValueCache.Item> items
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_items);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlWellFormedWriter.AttributeValueCache.Item>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_items), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003A0 RID: 928
			// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0004205C File Offset: 0x0004025C
			// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x00042084 File Offset: 0x00040284
			public unsafe int firstItem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_firstItem);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_firstItem)) = value;
				}
			}

			// Token: 0x170003A1 RID: 929
			// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x000420A8 File Offset: 0x000402A8
			// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x000420D0 File Offset: 0x000402D0
			public unsafe int lastItem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_lastItem);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.NativeFieldInfoPtr_lastItem)) = value;
				}
			}

			// Token: 0x040009FA RID: 2554
			private static readonly IntPtr NativeFieldInfoPtr_stringValue;

			// Token: 0x040009FB RID: 2555
			private static readonly IntPtr NativeFieldInfoPtr_singleStringValue;

			// Token: 0x040009FC RID: 2556
			private static readonly IntPtr NativeFieldInfoPtr_items;

			// Token: 0x040009FD RID: 2557
			private static readonly IntPtr NativeFieldInfoPtr_firstItem;

			// Token: 0x040009FE RID: 2558
			private static readonly IntPtr NativeFieldInfoPtr_lastItem;

			// Token: 0x040009FF RID: 2559
			private static readonly IntPtr NativeMethodInfoPtr_get_StringValue_Internal_get_String_0;

			// Token: 0x04000A00 RID: 2560
			private static readonly IntPtr NativeMethodInfoPtr_WriteEntityRef_Internal_Void_String_0;

			// Token: 0x04000A01 RID: 2561
			private static readonly IntPtr NativeMethodInfoPtr_WriteCharEntity_Internal_Void_Char_0;

			// Token: 0x04000A02 RID: 2562
			private static readonly IntPtr NativeMethodInfoPtr_WriteSurrogateCharEntity_Internal_Void_Char_Char_0;

			// Token: 0x04000A03 RID: 2563
			private static readonly IntPtr NativeMethodInfoPtr_WriteWhitespace_Internal_Void_String_0;

			// Token: 0x04000A04 RID: 2564
			private static readonly IntPtr NativeMethodInfoPtr_WriteString_Internal_Void_String_0;

			// Token: 0x04000A05 RID: 2565
			private static readonly IntPtr NativeMethodInfoPtr_WriteChars_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x04000A06 RID: 2566
			private static readonly IntPtr NativeMethodInfoPtr_WriteRaw_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x04000A07 RID: 2567
			private static readonly IntPtr NativeMethodInfoPtr_WriteRaw_Internal_Void_String_0;

			// Token: 0x04000A08 RID: 2568
			private static readonly IntPtr NativeMethodInfoPtr_WriteValue_Internal_Void_String_0;

			// Token: 0x04000A09 RID: 2569
			private static readonly IntPtr NativeMethodInfoPtr_Replay_Internal_Void_XmlWriter_0;

			// Token: 0x04000A0A RID: 2570
			private static readonly IntPtr NativeMethodInfoPtr_Trim_Internal_Void_0;

			// Token: 0x04000A0B RID: 2571
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

			// Token: 0x04000A0C RID: 2572
			private static readonly IntPtr NativeMethodInfoPtr_StartComplexValue_Private_Void_0;

			// Token: 0x04000A0D RID: 2573
			private static readonly IntPtr NativeMethodInfoPtr_AddItem_Private_Void_ItemType_Object_0;

			// Token: 0x04000A0E RID: 2574
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200007E RID: 126
			public enum ItemType
			{
				// Token: 0x04000A10 RID: 2576
				EntityRef,
				// Token: 0x04000A11 RID: 2577
				CharEntity,
				// Token: 0x04000A12 RID: 2578
				SurrogateCharEntity,
				// Token: 0x04000A13 RID: 2579
				Whitespace,
				// Token: 0x04000A14 RID: 2580
				String,
				// Token: 0x04000A15 RID: 2581
				StringChars,
				// Token: 0x04000A16 RID: 2582
				Raw,
				// Token: 0x04000A17 RID: 2583
				RawChars,
				// Token: 0x04000A18 RID: 2584
				ValueString
			}

			// Token: 0x0200007F RID: 127
			public class Item : Object
			{
				// Token: 0x06000BB8 RID: 3000 RVA: 0x000420F4 File Offset: 0x000402F4
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Item()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.Item>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.Item.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000BB9 RID: 3001 RVA: 0x00042140 File Offset: 0x00040340
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 501859, RefRangeEnd = 501863, XrefRangeStart = 501858, XrefRangeEnd = 501859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void Set(XmlWellFormedWriter.AttributeValueCache.ItemType type, Object data)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref type;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.Item.NativeMethodInfoPtr_Set_Internal_Void_ItemType_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000BBA RID: 3002 RVA: 0x000421AC File Offset: 0x000403AC
				// Note: this type is marked as 'beforefieldinit'.
				static Item()
				{
					Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.Item>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, "Item");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.Item>.NativeClassPtr);
					XmlWellFormedWriter.AttributeValueCache.Item.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.Item>.NativeClassPtr, "type");
					XmlWellFormedWriter.AttributeValueCache.Item.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.Item>.NativeClassPtr, "data");
					XmlWellFormedWriter.AttributeValueCache.Item.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.Item>.NativeClassPtr, 100664958);
					XmlWellFormedWriter.AttributeValueCache.Item.NativeMethodInfoPtr_Set_Internal_Void_ItemType_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.Item>.NativeClassPtr, 100664959);
				}

				// Token: 0x06000BBB RID: 3003 RVA: 0x000021EC File Offset: 0x000003EC
				public Item(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170003A3 RID: 931
				// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00042228 File Offset: 0x00040428
				// (set) Token: 0x06000BBD RID: 3005 RVA: 0x00042250 File Offset: 0x00040450
				public unsafe XmlWellFormedWriter.AttributeValueCache.ItemType type
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.Item.NativeFieldInfoPtr_type);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.Item.NativeFieldInfoPtr_type)) = value;
					}
				}

				// Token: 0x170003A4 RID: 932
				// (get) Token: 0x06000BBE RID: 3006 RVA: 0x00042274 File Offset: 0x00040474
				// (set) Token: 0x06000BBF RID: 3007 RVA: 0x000422A8 File Offset: 0x000404A8
				public unsafe Object data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.Item.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.Item.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000A19 RID: 2585
				private static readonly IntPtr NativeFieldInfoPtr_type;

				// Token: 0x04000A1A RID: 2586
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000A1B RID: 2587
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

				// Token: 0x04000A1C RID: 2588
				private static readonly IntPtr NativeMethodInfoPtr_Set_Internal_Void_ItemType_Object_0;
			}

			// Token: 0x02000080 RID: 128
			public class BufferChunk : Object
			{
				// Token: 0x06000BC0 RID: 3008 RVA: 0x000422D0 File Offset: 0x000404D0
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 501865, RefRangeEnd = 501866, XrefRangeStart = 501863, XrefRangeEnd = 501865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe BufferChunk(Il2CppStructArray<char> buffer, int index, int count)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.BufferChunk>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000BC1 RID: 3009 RVA: 0x00042358 File Offset: 0x00040558
				// Note: this type is marked as 'beforefieldinit'.
				static BufferChunk()
				{
					Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.BufferChunk>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache>.NativeClassPtr, "BufferChunk");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.BufferChunk>.NativeClassPtr);
					XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.BufferChunk>.NativeClassPtr, "buffer");
					XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.BufferChunk>.NativeClassPtr, "index");
					XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.BufferChunk>.NativeClassPtr, "count");
					XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWellFormedWriter.AttributeValueCache.BufferChunk>.NativeClassPtr, 100664960);
				}

				// Token: 0x06000BC2 RID: 3010 RVA: 0x000021EC File Offset: 0x000003EC
				public BufferChunk(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170003A5 RID: 933
				// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x000423D4 File Offset: 0x000405D4
				// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x00042408 File Offset: 0x00040608
				public unsafe Il2CppStructArray<char> buffer
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_buffer);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170003A6 RID: 934
				// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00042430 File Offset: 0x00040630
				// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x00042458 File Offset: 0x00040658
				public unsafe int index
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_index);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_index)) = value;
					}
				}

				// Token: 0x170003A7 RID: 935
				// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x0004247C File Offset: 0x0004067C
				// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x000424A4 File Offset: 0x000406A4
				public unsafe int count
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_count);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWellFormedWriter.AttributeValueCache.BufferChunk.NativeFieldInfoPtr_count)) = value;
					}
				}

				// Token: 0x04000A1D RID: 2589
				private static readonly IntPtr NativeFieldInfoPtr_buffer;

				// Token: 0x04000A1E RID: 2590
				private static readonly IntPtr NativeFieldInfoPtr_index;

				// Token: 0x04000A1F RID: 2591
				private static readonly IntPtr NativeFieldInfoPtr_count;

				// Token: 0x04000A20 RID: 2592
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0;
			}
		}
	}
}
