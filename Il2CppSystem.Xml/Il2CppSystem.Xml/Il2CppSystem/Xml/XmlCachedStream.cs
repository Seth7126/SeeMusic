using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000CE RID: 206
	public class XmlCachedStream : MemoryStream
	{
		// Token: 0x06001343 RID: 4931 RVA: 0x0006D59C File Offset: 0x0006B79C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 512294, RefRangeEnd = 512296, XrefRangeStart = 512286, XrefRangeEnd = 512294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlCachedStream(Uri uri, Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlCachedStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCachedStream.NativeMethodInfoPtr__ctor_Internal_Void_Uri_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0006D618 File Offset: 0x0006B818
		// Note: this type is marked as 'beforefieldinit'.
		static XmlCachedStream()
		{
			Il2CppClassPointerStore<XmlCachedStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlCachedStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlCachedStream>.NativeClassPtr);
			XmlCachedStream.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlCachedStream>.NativeClassPtr, "uri");
			XmlCachedStream.NativeMethodInfoPtr__ctor_Internal_Void_Uri_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCachedStream>.NativeClassPtr, 100666134);
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x0006D670 File Offset: 0x0006B870
		public XmlCachedStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x0006D67C File Offset: 0x0006B87C
		// (set) Token: 0x06001347 RID: 4935 RVA: 0x0006D6B0 File Offset: 0x0006B8B0
		public unsafe Uri uri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlCachedStream.NativeFieldInfoPtr_uri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlCachedStream.NativeFieldInfoPtr_uri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001082 RID: 4226
		private static readonly IntPtr NativeFieldInfoPtr_uri;

		// Token: 0x04001083 RID: 4227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Uri_Stream_0;
	}
}
