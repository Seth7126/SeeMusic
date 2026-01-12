using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200010C RID: 268
	public class XmlAttributeOverrides : Object
	{
		// Token: 0x060015F1 RID: 5617 RVA: 0x0007B194 File Offset: 0x00079394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 515795, XrefRangeEnd = 515802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAttributeOverrides()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributeOverrides.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700070D RID: 1805
		public unsafe XmlAttributes this[Type type]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 515802, XrefRangeEnd = 515805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributeOverrides.NativeMethodInfoPtr_get_Item_Public_get_XmlAttributes_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlAttributes>(intPtr3) : null;
				}
			}
		}

		// Token: 0x1700070E RID: 1806
		public unsafe XmlAttributes this[Type type, string member]
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 515811, RefRangeEnd = 515816, XrefRangeStart = 515805, XrefRangeEnd = 515811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributeOverrides.NativeMethodInfoPtr_get_Item_Public_get_XmlAttributes_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlAttributes>(intPtr3) : null;
			}
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0007B2D8 File Offset: 0x000794D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 515816, XrefRangeEnd = 515820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeMember GetKey(Type type, string member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributeOverrides.NativeMethodInfoPtr_GetKey_Private_TypeMember_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeMember>(intPtr3) : null;
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x0007B360 File Offset: 0x00079560
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 515863, RefRangeEnd = 515864, XrefRangeStart = 515820, XrefRangeEnd = 515863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKeyHash(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributeOverrides.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x0007B3BC File Offset: 0x000795BC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlAttributeOverrides()
		{
			Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlAttributeOverrides");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr);
			XmlAttributeOverrides.NativeFieldInfoPtr_overrides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr, "overrides");
			XmlAttributeOverrides.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr, 100666458);
			XmlAttributeOverrides.NativeMethodInfoPtr_get_Item_Public_get_XmlAttributes_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr, 100666459);
			XmlAttributeOverrides.NativeMethodInfoPtr_get_Item_Public_get_XmlAttributes_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr, 100666460);
			XmlAttributeOverrides.NativeMethodInfoPtr_GetKey_Private_TypeMember_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr, 100666461);
			XmlAttributeOverrides.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributeOverrides>.NativeClassPtr, 100666462);
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlAttributeOverrides(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060015F8 RID: 5624 RVA: 0x0007B464 File Offset: 0x00079664
		// (set) Token: 0x060015F9 RID: 5625 RVA: 0x0007B498 File Offset: 0x00079698
		public unsafe Hashtable overrides
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeOverrides.NativeFieldInfoPtr_overrides);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeOverrides.NativeFieldInfoPtr_overrides), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400126E RID: 4718
		private static readonly IntPtr NativeFieldInfoPtr_overrides;

		// Token: 0x0400126F RID: 4719
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001270 RID: 4720
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_XmlAttributes_Type_0;

		// Token: 0x04001271 RID: 4721
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_XmlAttributes_Type_String_0;

		// Token: 0x04001272 RID: 4722
		private static readonly IntPtr NativeMethodInfoPtr_GetKey_Private_TypeMember_Type_String_0;

		// Token: 0x04001273 RID: 4723
		private static readonly IntPtr NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0;
	}
}
