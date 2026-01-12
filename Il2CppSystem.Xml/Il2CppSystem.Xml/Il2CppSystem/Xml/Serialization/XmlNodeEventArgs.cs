using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F7 RID: 247
	public class XmlNodeEventArgs : EventArgs
	{
		// Token: 0x060014EF RID: 5359 RVA: 0x000767EC File Offset: 0x000749EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514236, XrefRangeEnd = 514242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeEventArgs(XmlNode xmlNode, int lineNumber, int linePosition, Object o)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNodeEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNumber;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlNode_Int32_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x0007688C File Offset: 0x00074A8C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlNodeEventArgs()
		{
			Il2CppClassPointerStore<XmlNodeEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlNodeEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNodeEventArgs>.NativeClassPtr);
			XmlNodeEventArgs.NativeFieldInfoPtr_o = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeEventArgs>.NativeClassPtr, "o");
			XmlNodeEventArgs.NativeFieldInfoPtr_xmlNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeEventArgs>.NativeClassPtr, "xmlNode");
			XmlNodeEventArgs.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeEventArgs>.NativeClassPtr, "lineNumber");
			XmlNodeEventArgs.NativeFieldInfoPtr_linePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeEventArgs>.NativeClassPtr, "linePosition");
			XmlNodeEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlNode_Int32_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeEventArgs>.NativeClassPtr, 100666352);
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x0005BA4C File Offset: 0x00059C4C
		public XmlNodeEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x00076920 File Offset: 0x00074B20
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x00076954 File Offset: 0x00074B54
		public unsafe Object o
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeEventArgs.NativeFieldInfoPtr_o);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeEventArgs.NativeFieldInfoPtr_o), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x0007697C File Offset: 0x00074B7C
		// (set) Token: 0x060014F5 RID: 5365 RVA: 0x000769B0 File Offset: 0x00074BB0
		public unsafe XmlNode xmlNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeEventArgs.NativeFieldInfoPtr_xmlNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeEventArgs.NativeFieldInfoPtr_xmlNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x000769D8 File Offset: 0x00074BD8
		// (set) Token: 0x060014F7 RID: 5367 RVA: 0x00076A00 File Offset: 0x00074C00
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeEventArgs.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeEventArgs.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x00076A24 File Offset: 0x00074C24
		// (set) Token: 0x060014F9 RID: 5369 RVA: 0x00076A4C File Offset: 0x00074C4C
		public unsafe int linePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeEventArgs.NativeFieldInfoPtr_linePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeEventArgs.NativeFieldInfoPtr_linePosition)) = value;
			}
		}

		// Token: 0x040011C6 RID: 4550
		private static readonly IntPtr NativeFieldInfoPtr_o;

		// Token: 0x040011C7 RID: 4551
		private static readonly IntPtr NativeFieldInfoPtr_xmlNode;

		// Token: 0x040011C8 RID: 4552
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x040011C9 RID: 4553
		private static readonly IntPtr NativeFieldInfoPtr_linePosition;

		// Token: 0x040011CA RID: 4554
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlNode_Int32_Int32_Object_0;
	}
}
