using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000693 RID: 1683
	public sealed class InternalEncodingDataItem : ValueType
	{
		// Token: 0x06005188 RID: 20872 RVA: 0x001B9AE0 File Offset: 0x001B7CE0
		// Note: this type is marked as 'beforefieldinit'.
		static InternalEncodingDataItem()
		{
			Il2CppClassPointerStore<InternalEncodingDataItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "InternalEncodingDataItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalEncodingDataItem>.NativeClassPtr);
			InternalEncodingDataItem.NativeFieldInfoPtr_webName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalEncodingDataItem>.NativeClassPtr, "webName");
			InternalEncodingDataItem.NativeFieldInfoPtr_codePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalEncodingDataItem>.NativeClassPtr, "codePage");
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x00007B0B File Offset: 0x00005D0B
		public InternalEncodingDataItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x001B9B38 File Offset: 0x001B7D38
		public InternalEncodingDataItem()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalEncodingDataItem>.NativeClassPtr))
		{
		}

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x0600518B RID: 20875 RVA: 0x001B9B4C File Offset: 0x001B7D4C
		// (set) Token: 0x0600518C RID: 20876 RVA: 0x001B9B75 File Offset: 0x001B7D75
		public unsafe string webName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalEncodingDataItem.NativeFieldInfoPtr_webName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalEncodingDataItem.NativeFieldInfoPtr_webName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x0600518D RID: 20877 RVA: 0x001B9B9C File Offset: 0x001B7D9C
		// (set) Token: 0x0600518E RID: 20878 RVA: 0x001B9BC4 File Offset: 0x001B7DC4
		public unsafe ushort codePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalEncodingDataItem.NativeFieldInfoPtr_codePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalEncodingDataItem.NativeFieldInfoPtr_codePage)) = value;
			}
		}

		// Token: 0x04004530 RID: 17712
		private static readonly IntPtr NativeFieldInfoPtr_webName;

		// Token: 0x04004531 RID: 17713
		private static readonly IntPtr NativeFieldInfoPtr_codePage;
	}
}
