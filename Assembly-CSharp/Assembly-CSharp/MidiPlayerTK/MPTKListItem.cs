using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020003D6 RID: 982
	public class MPTKListItem : Object
	{
		// Token: 0x0600B059 RID: 45145 RVA: 0x003A64B8 File Offset: 0x003A46B8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKListItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKListItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKListItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B05A RID: 45146 RVA: 0x003A6504 File Offset: 0x003A4704
		// Note: this type is marked as 'beforefieldinit'.
		static MPTKListItem()
		{
			Il2CppClassPointerStore<MPTKListItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MPTKListItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKListItem>.NativeClassPtr);
			MPTKListItem.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKListItem>.NativeClassPtr, "Index");
			MPTKListItem.NativeFieldInfoPtr_Label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKListItem>.NativeClassPtr, "Label");
			MPTKListItem.NativeFieldInfoPtr_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKListItem>.NativeClassPtr, "Position");
			MPTKListItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKListItem>.NativeClassPtr, 100691292);
		}

		// Token: 0x0600B05B RID: 45147 RVA: 0x00003C40 File Offset: 0x00001E40
		public MPTKListItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170021FE RID: 8702
		// (get) Token: 0x0600B05C RID: 45148 RVA: 0x003A6584 File Offset: 0x003A4784
		// (set) Token: 0x0600B05D RID: 45149 RVA: 0x003A65AC File Offset: 0x003A47AC
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKListItem.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKListItem.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x170021FF RID: 8703
		// (get) Token: 0x0600B05E RID: 45150 RVA: 0x003A65D0 File Offset: 0x003A47D0
		// (set) Token: 0x0600B05F RID: 45151 RVA: 0x003A65F9 File Offset: 0x003A47F9
		public unsafe string Label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKListItem.NativeFieldInfoPtr_Label);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKListItem.NativeFieldInfoPtr_Label), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17002200 RID: 8704
		// (get) Token: 0x0600B060 RID: 45152 RVA: 0x003A6620 File Offset: 0x003A4820
		// (set) Token: 0x0600B061 RID: 45153 RVA: 0x003A6648 File Offset: 0x003A4848
		public unsafe int Position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKListItem.NativeFieldInfoPtr_Position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKListItem.NativeFieldInfoPtr_Position)) = value;
			}
		}

		// Token: 0x04008F2A RID: 36650
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x04008F2B RID: 36651
		private static readonly IntPtr NativeFieldInfoPtr_Label;

		// Token: 0x04008F2C RID: 36652
		private static readonly IntPtr NativeFieldInfoPtr_Position;

		// Token: 0x04008F2D RID: 36653
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
