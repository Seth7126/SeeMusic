using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020003A2 RID: 930
	public class XmlWriterTraceListener : TextWriterTraceListener
	{
		// Token: 0x060033F0 RID: 13296 RVA: 0x00108860 File Offset: 0x00106A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620375, XrefRangeEnd = 620378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriterTraceListener(Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x001088C4 File Offset: 0x00106AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620378, XrefRangeEnd = 620381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriterTraceListener(Stream stream, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Stream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x00108940 File Offset: 0x00106B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620381, XrefRangeEnd = 620384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriterTraceListener(TextWriter writer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_TextWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x001089A4 File Offset: 0x00106BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620384, XrefRangeEnd = 620387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriterTraceListener(TextWriter writer, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_TextWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x00108A20 File Offset: 0x00106C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620387, XrefRangeEnd = 620395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriterTraceListener(string filename)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x00108A84 File Offset: 0x00106C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620395, XrefRangeEnd = 620398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriterTraceListener(string filename, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x00108B00 File Offset: 0x00106D00
		// Note: this type is marked as 'beforefieldinit'.
		static XmlWriterTraceListener()
		{
			Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "XmlWriterTraceListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr);
			XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr, 100669758);
			XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Stream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr, 100669759);
			XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr, 100669760);
			XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_TextWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr, 100669761);
			XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr, 100669762);
			XmlWriterTraceListener.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterTraceListener>.NativeClassPtr, 100669763);
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x00047694 File Offset: 0x00045894
		public XmlWriterTraceListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002854 RID: 10324
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_0;

		// Token: 0x04002855 RID: 10325
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_String_0;

		// Token: 0x04002856 RID: 10326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextWriter_0;

		// Token: 0x04002857 RID: 10327
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextWriter_String_0;

		// Token: 0x04002858 RID: 10328
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002859 RID: 10329
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;
	}
}
