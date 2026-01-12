using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000141 RID: 321
	public class XmlTypeMapMemberAnyElement : XmlTypeMapMemberExpandable
	{
		// Token: 0x060019A5 RID: 6565 RVA: 0x0008F0D0 File Offset: 0x0008D2D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521200, RefRangeEnd = 521201, XrefRangeStart = 521177, XrefRangeEnd = 521200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsElementDefined(string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberAnyElement.NativeMethodInfoPtr_IsElementDefined_Public_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x0008F150 File Offset: 0x0008D350
		public unsafe bool IsDefaultAny
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521201, XrefRangeEnd = 521217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberAnyElement.NativeMethodInfoPtr_get_IsDefaultAny_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x0008F1A0 File Offset: 0x0008D3A0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 521118, RefRangeEnd = 521124, XrefRangeStart = 521118, XrefRangeEnd = 521124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMemberAnyElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapMemberAnyElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberAnyElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x0008F1EC File Offset: 0x0008D3EC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapMemberAnyElement()
		{
			Il2CppClassPointerStore<XmlTypeMapMemberAnyElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapMemberAnyElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapMemberAnyElement>.NativeClassPtr);
			XmlTypeMapMemberAnyElement.NativeMethodInfoPtr_IsElementDefined_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberAnyElement>.NativeClassPtr, 100666927);
			XmlTypeMapMemberAnyElement.NativeMethodInfoPtr_get_IsDefaultAny_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberAnyElement>.NativeClassPtr, 100666928);
			XmlTypeMapMemberAnyElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberAnyElement>.NativeClassPtr, 100666929);
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0008F068 File Offset: 0x0008D268
		public XmlTypeMapMemberAnyElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040014F8 RID: 5368
		private static readonly IntPtr NativeMethodInfoPtr_IsElementDefined_Public_Boolean_String_String_0;

		// Token: 0x040014F9 RID: 5369
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDefaultAny_Public_get_Boolean_0;

		// Token: 0x040014FA RID: 5370
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
