using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.XmlConfiguration
{
	// Token: 0x0200014A RID: 330
	public sealed class XmlReaderSection : Object
	{
		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x00092220 File Offset: 0x00090420
		public unsafe static bool ProhibitDefaultUrlResolver
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReaderSection.NativeMethodInfoPtr_get_ProhibitDefaultUrlResolver_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00092264 File Offset: 0x00090464
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 521736, RefRangeEnd = 521740, XrefRangeStart = 521732, XrefRangeEnd = 521736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlResolver CreateDefaultResolver()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReaderSection.NativeMethodInfoPtr_CreateDefaultResolver_Internal_Static_XmlResolver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlResolver>(intPtr3) : null;
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001A49 RID: 6729 RVA: 0x000922AC File Offset: 0x000904AC
		public unsafe static bool CollapseWhiteSpaceIntoEmptyString
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReaderSection.NativeMethodInfoPtr_get_CollapseWhiteSpaceIntoEmptyString_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x000922F0 File Offset: 0x000904F0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlReaderSection()
		{
			Il2CppClassPointerStore<XmlReaderSection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.XmlConfiguration", "XmlReaderSection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlReaderSection>.NativeClassPtr);
			XmlReaderSection.NativeMethodInfoPtr_get_ProhibitDefaultUrlResolver_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReaderSection>.NativeClassPtr, 100666995);
			XmlReaderSection.NativeMethodInfoPtr_CreateDefaultResolver_Internal_Static_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReaderSection>.NativeClassPtr, 100666996);
			XmlReaderSection.NativeMethodInfoPtr_get_CollapseWhiteSpaceIntoEmptyString_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReaderSection>.NativeClassPtr, 100666997);
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlReaderSection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001562 RID: 5474
		private static readonly IntPtr NativeMethodInfoPtr_get_ProhibitDefaultUrlResolver_Internal_Static_get_Boolean_0;

		// Token: 0x04001563 RID: 5475
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultResolver_Internal_Static_XmlResolver_0;

		// Token: 0x04001564 RID: 5476
		private static readonly IntPtr NativeMethodInfoPtr_get_CollapseWhiteSpaceIntoEmptyString_Internal_Static_get_Boolean_0;
	}
}
