using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F3 RID: 243
	public class XmlAttributeEventArgs : EventArgs
	{
		// Token: 0x060014C7 RID: 5319 RVA: 0x00075F24 File Offset: 0x00074124
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 514226, RefRangeEnd = 514228, XrefRangeStart = 514219, XrefRangeEnd = 514226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAttributeEventArgs(XmlAttribute attr, int lineNumber, int linePosition, Object o, string qnames)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNumber;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(qnames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributeEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlAttribute_Int32_Int32_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x00075FDC File Offset: 0x000741DC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlAttributeEventArgs()
		{
			Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlAttributeEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr);
			XmlAttributeEventArgs.NativeFieldInfoPtr_o = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr, "o");
			XmlAttributeEventArgs.NativeFieldInfoPtr_attr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr, "attr");
			XmlAttributeEventArgs.NativeFieldInfoPtr_qnames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr, "qnames");
			XmlAttributeEventArgs.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr, "lineNumber");
			XmlAttributeEventArgs.NativeFieldInfoPtr_linePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr, "linePosition");
			XmlAttributeEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlAttribute_Int32_Int32_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributeEventArgs>.NativeClassPtr, 100666346);
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0005BA4C File Offset: 0x00059C4C
		public XmlAttributeEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x00076084 File Offset: 0x00074284
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x000760B8 File Offset: 0x000742B8
		public unsafe Object o
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_o);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_o), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x000760E0 File Offset: 0x000742E0
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x00076114 File Offset: 0x00074314
		public unsafe XmlAttribute attr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_attr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_attr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x0007613C File Offset: 0x0007433C
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x00076165 File Offset: 0x00074365
		public unsafe string qnames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_qnames);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_qnames), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x0007618C File Offset: 0x0007438C
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x000761B4 File Offset: 0x000743B4
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x000761D8 File Offset: 0x000743D8
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x00076200 File Offset: 0x00074400
		public unsafe int linePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_linePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributeEventArgs.NativeFieldInfoPtr_linePosition)) = value;
			}
		}

		// Token: 0x040011B6 RID: 4534
		private static readonly IntPtr NativeFieldInfoPtr_o;

		// Token: 0x040011B7 RID: 4535
		private static readonly IntPtr NativeFieldInfoPtr_attr;

		// Token: 0x040011B8 RID: 4536
		private static readonly IntPtr NativeFieldInfoPtr_qnames;

		// Token: 0x040011B9 RID: 4537
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x040011BA RID: 4538
		private static readonly IntPtr NativeFieldInfoPtr_linePosition;

		// Token: 0x040011BB RID: 4539
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlAttribute_Int32_Int32_Object_String_0;
	}
}
