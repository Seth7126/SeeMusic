using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000694 RID: 1684
	public sealed class InternalCodePageDataItem : ValueType
	{
		// Token: 0x0600518F RID: 20879 RVA: 0x001B9BE8 File Offset: 0x001B7DE8
		// Note: this type is marked as 'beforefieldinit'.
		static InternalCodePageDataItem()
		{
			Il2CppClassPointerStore<InternalCodePageDataItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "InternalCodePageDataItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalCodePageDataItem>.NativeClassPtr);
			InternalCodePageDataItem.NativeFieldInfoPtr_codePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalCodePageDataItem>.NativeClassPtr, "codePage");
			InternalCodePageDataItem.NativeFieldInfoPtr_uiFamilyCodePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalCodePageDataItem>.NativeClassPtr, "uiFamilyCodePage");
			InternalCodePageDataItem.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalCodePageDataItem>.NativeClassPtr, "flags");
			InternalCodePageDataItem.NativeFieldInfoPtr_Names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalCodePageDataItem>.NativeClassPtr, "Names");
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x00007B0B File Offset: 0x00005D0B
		public InternalCodePageDataItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x001B9C68 File Offset: 0x001B7E68
		public InternalCodePageDataItem()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalCodePageDataItem>.NativeClassPtr))
		{
		}

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x06005192 RID: 20882 RVA: 0x001B9C7C File Offset: 0x001B7E7C
		// (set) Token: 0x06005193 RID: 20883 RVA: 0x001B9CA4 File Offset: 0x001B7EA4
		public unsafe ushort codePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalCodePageDataItem.NativeFieldInfoPtr_codePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalCodePageDataItem.NativeFieldInfoPtr_codePage)) = value;
			}
		}

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x06005194 RID: 20884 RVA: 0x001B9CC8 File Offset: 0x001B7EC8
		// (set) Token: 0x06005195 RID: 20885 RVA: 0x001B9CF0 File Offset: 0x001B7EF0
		public unsafe ushort uiFamilyCodePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalCodePageDataItem.NativeFieldInfoPtr_uiFamilyCodePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalCodePageDataItem.NativeFieldInfoPtr_uiFamilyCodePage)) = value;
			}
		}

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x06005196 RID: 20886 RVA: 0x001B9D14 File Offset: 0x001B7F14
		// (set) Token: 0x06005197 RID: 20887 RVA: 0x001B9D3C File Offset: 0x001B7F3C
		public unsafe uint flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalCodePageDataItem.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalCodePageDataItem.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x06005198 RID: 20888 RVA: 0x001B9D60 File Offset: 0x001B7F60
		// (set) Token: 0x06005199 RID: 20889 RVA: 0x001B9D89 File Offset: 0x001B7F89
		public unsafe string Names
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalCodePageDataItem.NativeFieldInfoPtr_Names);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalCodePageDataItem.NativeFieldInfoPtr_Names), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04004532 RID: 17714
		private static readonly IntPtr NativeFieldInfoPtr_codePage;

		// Token: 0x04004533 RID: 17715
		private static readonly IntPtr NativeFieldInfoPtr_uiFamilyCodePage;

		// Token: 0x04004534 RID: 17716
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04004535 RID: 17717
		private static readonly IntPtr NativeFieldInfoPtr_Names;
	}
}
