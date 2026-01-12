using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F5 RID: 245
	public class XmlElementEventArgs : EventArgs
	{
		// Token: 0x060014DB RID: 5339 RVA: 0x00076388 File Offset: 0x00074588
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514235, RefRangeEnd = 514236, XrefRangeStart = 514228, XrefRangeEnd = 514235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElementEventArgs(XmlElement elem, int lineNumber, int linePosition, Object o, string qnames)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNumber;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(qnames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlElement_Int32_Int32_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x00076440 File Offset: 0x00074640
		// Note: this type is marked as 'beforefieldinit'.
		static XmlElementEventArgs()
		{
			Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlElementEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr);
			XmlElementEventArgs.NativeFieldInfoPtr_o = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr, "o");
			XmlElementEventArgs.NativeFieldInfoPtr_elem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr, "elem");
			XmlElementEventArgs.NativeFieldInfoPtr_qnames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr, "qnames");
			XmlElementEventArgs.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr, "lineNumber");
			XmlElementEventArgs.NativeFieldInfoPtr_linePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr, "linePosition");
			XmlElementEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlElement_Int32_Int32_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementEventArgs>.NativeClassPtr, 100666349);
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0005BA4C File Offset: 0x00059C4C
		public XmlElementEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x000764E8 File Offset: 0x000746E8
		// (set) Token: 0x060014DF RID: 5343 RVA: 0x0007651C File Offset: 0x0007471C
		public unsafe Object o
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_o);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_o), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x00076544 File Offset: 0x00074744
		// (set) Token: 0x060014E1 RID: 5345 RVA: 0x00076578 File Offset: 0x00074778
		public unsafe XmlElement elem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_elem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_elem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x000765A0 File Offset: 0x000747A0
		// (set) Token: 0x060014E3 RID: 5347 RVA: 0x000765C9 File Offset: 0x000747C9
		public unsafe string qnames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_qnames);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_qnames), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x000765F0 File Offset: 0x000747F0
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x00076618 File Offset: 0x00074818
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x0007663C File Offset: 0x0007483C
		// (set) Token: 0x060014E7 RID: 5351 RVA: 0x00076664 File Offset: 0x00074864
		public unsafe int linePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_linePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementEventArgs.NativeFieldInfoPtr_linePosition)) = value;
			}
		}

		// Token: 0x040011BE RID: 4542
		private static readonly IntPtr NativeFieldInfoPtr_o;

		// Token: 0x040011BF RID: 4543
		private static readonly IntPtr NativeFieldInfoPtr_elem;

		// Token: 0x040011C0 RID: 4544
		private static readonly IntPtr NativeFieldInfoPtr_qnames;

		// Token: 0x040011C1 RID: 4545
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x040011C2 RID: 4546
		private static readonly IntPtr NativeFieldInfoPtr_linePosition;

		// Token: 0x040011C3 RID: 4547
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlElement_Int32_Int32_Object_String_0;
	}
}
