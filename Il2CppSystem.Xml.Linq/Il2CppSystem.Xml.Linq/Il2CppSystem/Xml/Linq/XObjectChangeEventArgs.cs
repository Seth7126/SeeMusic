using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000025 RID: 37
	public class XObjectChangeEventArgs : EventArgs
	{
		// Token: 0x060001CE RID: 462 RVA: 0x0000B584 File Offset: 0x00009784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1155386, XrefRangeEnd = 1155390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XObjectChangeEventArgs(XObjectChange objectChange)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectChange;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XObjectChangeEventArgs.NativeMethodInfoPtr__ctor_Public_Void_XObjectChange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000B5E4 File Offset: 0x000097E4
		// Note: this type is marked as 'beforefieldinit'.
		static XObjectChangeEventArgs()
		{
			Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "XObjectChangeEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr);
			XObjectChangeEventArgs.NativeFieldInfoPtr__objectChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr, "_objectChange");
			XObjectChangeEventArgs.NativeFieldInfoPtr_Add = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr, "Add");
			XObjectChangeEventArgs.NativeFieldInfoPtr_Remove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr, "Remove");
			XObjectChangeEventArgs.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr, "Name");
			XObjectChangeEventArgs.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr, "Value");
			XObjectChangeEventArgs.NativeMethodInfoPtr__ctor_Public_Void_XObjectChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XObjectChangeEventArgs>.NativeClassPtr, 100663529);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000B68C File Offset: 0x0000988C
		public XObjectChangeEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000B698 File Offset: 0x00009898
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000B6C0 File Offset: 0x000098C0
		public unsafe XObjectChange _objectChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XObjectChangeEventArgs.NativeFieldInfoPtr__objectChange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XObjectChangeEventArgs.NativeFieldInfoPtr__objectChange)) = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000B6E4 File Offset: 0x000098E4
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000B70F File Offset: 0x0000990F
		public unsafe static XObjectChangeEventArgs Add
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XObjectChangeEventArgs.NativeFieldInfoPtr_Add, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XObjectChangeEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XObjectChangeEventArgs.NativeFieldInfoPtr_Add, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000B724 File Offset: 0x00009924
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000B74F File Offset: 0x0000994F
		public unsafe static XObjectChangeEventArgs Remove
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XObjectChangeEventArgs.NativeFieldInfoPtr_Remove, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XObjectChangeEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XObjectChangeEventArgs.NativeFieldInfoPtr_Remove, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000B764 File Offset: 0x00009964
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000B78F File Offset: 0x0000998F
		public unsafe static XObjectChangeEventArgs Name
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XObjectChangeEventArgs.NativeFieldInfoPtr_Name, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XObjectChangeEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XObjectChangeEventArgs.NativeFieldInfoPtr_Name, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000B7A4 File Offset: 0x000099A4
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000B7CF File Offset: 0x000099CF
		public unsafe static XObjectChangeEventArgs Value
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XObjectChangeEventArgs.NativeFieldInfoPtr_Value, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XObjectChangeEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XObjectChangeEventArgs.NativeFieldInfoPtr_Value, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr__objectChange;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeFieldInfoPtr_Add;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeFieldInfoPtr_Remove;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XObjectChange_0;
	}
}
