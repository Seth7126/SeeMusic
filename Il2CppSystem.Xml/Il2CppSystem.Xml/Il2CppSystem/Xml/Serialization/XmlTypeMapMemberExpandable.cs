using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200013F RID: 319
	public class XmlTypeMapMemberExpandable : XmlTypeMapMemberElement
	{
		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x0008ED2C File Offset: 0x0008CF2C
		// (set) Token: 0x06001998 RID: 6552 RVA: 0x0008ED7C File Offset: 0x0008CF7C
		public unsafe int FlatArrayIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberExpandable.NativeMethodInfoPtr_get_FlatArrayIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberExpandable.NativeMethodInfoPtr_set_FlatArrayIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x0008EDD0 File Offset: 0x0008CFD0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 521118, RefRangeEnd = 521124, XrefRangeStart = 521118, XrefRangeEnd = 521124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMemberExpandable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapMemberExpandable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberExpandable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0008EE1C File Offset: 0x0008D01C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapMemberExpandable()
		{
			Il2CppClassPointerStore<XmlTypeMapMemberExpandable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapMemberExpandable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapMemberExpandable>.NativeClassPtr);
			XmlTypeMapMemberExpandable.NativeFieldInfoPtr__flatArrayIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapMemberExpandable>.NativeClassPtr, "_flatArrayIndex");
			XmlTypeMapMemberExpandable.NativeMethodInfoPtr_get_FlatArrayIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberExpandable>.NativeClassPtr, 100666921);
			XmlTypeMapMemberExpandable.NativeMethodInfoPtr_set_FlatArrayIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberExpandable>.NativeClassPtr, 100666922);
			XmlTypeMapMemberExpandable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberExpandable>.NativeClassPtr, 100666923);
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0008ED20 File Offset: 0x0008CF20
		public XmlTypeMapMemberExpandable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x0008EE9C File Offset: 0x0008D09C
		// (set) Token: 0x0600199D RID: 6557 RVA: 0x0008EEC4 File Offset: 0x0008D0C4
		public unsafe int _flatArrayIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberExpandable.NativeFieldInfoPtr__flatArrayIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberExpandable.NativeFieldInfoPtr__flatArrayIndex)) = value;
			}
		}

		// Token: 0x040014F0 RID: 5360
		private static readonly IntPtr NativeFieldInfoPtr__flatArrayIndex;

		// Token: 0x040014F1 RID: 5361
		private static readonly IntPtr NativeMethodInfoPtr_get_FlatArrayIndex_Public_get_Int32_0;

		// Token: 0x040014F2 RID: 5362
		private static readonly IntPtr NativeMethodInfoPtr_set_FlatArrayIndex_Public_set_Void_Int32_0;

		// Token: 0x040014F3 RID: 5363
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
