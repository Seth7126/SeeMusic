using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000A6 RID: 166
	public class XmlNodeChangedEventArgs : EventArgs
	{
		// Token: 0x0600101C RID: 4124 RVA: 0x0005B854 File Offset: 0x00059A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505868, XrefRangeEnd = 505877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeChangedEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldParent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newParent);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(oldValue);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newValue);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_XmlNode_XmlNode_XmlNode_String_String_XmlNodeChangedAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0005B92C File Offset: 0x00059B2C
		public unsafe XmlNodeChangedAction Action
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeChangedEventArgs.NativeMethodInfoPtr_get_Action_Public_get_XmlNodeChangedAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0005B97C File Offset: 0x00059B7C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlNodeChangedEventArgs()
		{
			Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlNodeChangedEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr);
			XmlNodeChangedEventArgs.NativeFieldInfoPtr_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr, "action");
			XmlNodeChangedEventArgs.NativeFieldInfoPtr_node = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr, "node");
			XmlNodeChangedEventArgs.NativeFieldInfoPtr_oldParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr, "oldParent");
			XmlNodeChangedEventArgs.NativeFieldInfoPtr_newParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr, "newParent");
			XmlNodeChangedEventArgs.NativeFieldInfoPtr_oldValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr, "oldValue");
			XmlNodeChangedEventArgs.NativeFieldInfoPtr_newValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr, "newValue");
			XmlNodeChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_XmlNode_XmlNode_XmlNode_String_String_XmlNodeChangedAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr, 100665635);
			XmlNodeChangedEventArgs.NativeMethodInfoPtr_get_Action_Public_get_XmlNodeChangedAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeChangedEventArgs>.NativeClassPtr, 100665636);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0005BA4C File Offset: 0x00059C4C
		public XmlNodeChangedEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x0005BA58 File Offset: 0x00059C58
		// (set) Token: 0x06001021 RID: 4129 RVA: 0x0005BA80 File Offset: 0x00059C80
		public unsafe XmlNodeChangedAction action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_action);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_action)) = value;
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x0005BAA4 File Offset: 0x00059CA4
		// (set) Token: 0x06001023 RID: 4131 RVA: 0x0005BAD8 File Offset: 0x00059CD8
		public unsafe XmlNode node
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_node);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_node), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x0005BB00 File Offset: 0x00059D00
		// (set) Token: 0x06001025 RID: 4133 RVA: 0x0005BB34 File Offset: 0x00059D34
		public unsafe XmlNode oldParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_oldParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_oldParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0005BB5C File Offset: 0x00059D5C
		// (set) Token: 0x06001027 RID: 4135 RVA: 0x0005BB90 File Offset: 0x00059D90
		public unsafe XmlNode newParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_newParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_newParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x0005BBB8 File Offset: 0x00059DB8
		// (set) Token: 0x06001029 RID: 4137 RVA: 0x0005BBE1 File Offset: 0x00059DE1
		public unsafe string oldValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_oldValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_oldValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0005BC08 File Offset: 0x00059E08
		// (set) Token: 0x0600102B RID: 4139 RVA: 0x0005BC31 File Offset: 0x00059E31
		public unsafe string newValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_newValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeChangedEventArgs.NativeFieldInfoPtr_newValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000DA9 RID: 3497
		private static readonly IntPtr NativeFieldInfoPtr_action;

		// Token: 0x04000DAA RID: 3498
		private static readonly IntPtr NativeFieldInfoPtr_node;

		// Token: 0x04000DAB RID: 3499
		private static readonly IntPtr NativeFieldInfoPtr_oldParent;

		// Token: 0x04000DAC RID: 3500
		private static readonly IntPtr NativeFieldInfoPtr_newParent;

		// Token: 0x04000DAD RID: 3501
		private static readonly IntPtr NativeFieldInfoPtr_oldValue;

		// Token: 0x04000DAE RID: 3502
		private static readonly IntPtr NativeFieldInfoPtr_newValue;

		// Token: 0x04000DAF RID: 3503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNode_XmlNode_XmlNode_String_String_XmlNodeChangedAction_0;

		// Token: 0x04000DB0 RID: 3504
		private static readonly IntPtr NativeMethodInfoPtr_get_Action_Public_get_XmlNodeChangedAction_0;
	}
}
