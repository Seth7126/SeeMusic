using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000140 RID: 320
	public class XmlTypeMapMemberFlatList : XmlTypeMapMemberExpandable
	{
		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x0008EEE8 File Offset: 0x0008D0E8
		// (set) Token: 0x0600199F RID: 6559 RVA: 0x0008EF40 File Offset: 0x0008D140
		public unsafe ListMap ListMap
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberFlatList.NativeMethodInfoPtr_get_ListMap_Public_get_ListMap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ListMap>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberFlatList.NativeMethodInfoPtr_set_ListMap_Public_set_Void_ListMap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x0008EF9C File Offset: 0x0008D19C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 521118, RefRangeEnd = 521124, XrefRangeStart = 521118, XrefRangeEnd = 521124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMemberFlatList()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapMemberFlatList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberFlatList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x0008EFE8 File Offset: 0x0008D1E8
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapMemberFlatList()
		{
			Il2CppClassPointerStore<XmlTypeMapMemberFlatList>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapMemberFlatList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapMemberFlatList>.NativeClassPtr);
			XmlTypeMapMemberFlatList.NativeFieldInfoPtr__listMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapMemberFlatList>.NativeClassPtr, "_listMap");
			XmlTypeMapMemberFlatList.NativeMethodInfoPtr_get_ListMap_Public_get_ListMap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberFlatList>.NativeClassPtr, 100666924);
			XmlTypeMapMemberFlatList.NativeMethodInfoPtr_set_ListMap_Public_set_Void_ListMap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberFlatList>.NativeClassPtr, 100666925);
			XmlTypeMapMemberFlatList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberFlatList>.NativeClassPtr, 100666926);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x0008F068 File Offset: 0x0008D268
		public XmlTypeMapMemberFlatList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x0008F074 File Offset: 0x0008D274
		// (set) Token: 0x060019A4 RID: 6564 RVA: 0x0008F0A8 File Offset: 0x0008D2A8
		public unsafe ListMap _listMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberFlatList.NativeFieldInfoPtr__listMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListMap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberFlatList.NativeFieldInfoPtr__listMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040014F4 RID: 5364
		private static readonly IntPtr NativeFieldInfoPtr__listMap;

		// Token: 0x040014F5 RID: 5365
		private static readonly IntPtr NativeMethodInfoPtr_get_ListMap_Public_get_ListMap_0;

		// Token: 0x040014F6 RID: 5366
		private static readonly IntPtr NativeMethodInfoPtr_set_ListMap_Public_set_Void_ListMap_0;

		// Token: 0x040014F7 RID: 5367
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
