using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection.Emit
{
	// Token: 0x0200064B RID: 1611
	public sealed class LocalBuilder : LocalVariableInfo
	{
		// Token: 0x06004BA6 RID: 19366 RVA: 0x0019A6B4 File Offset: 0x001988B4
		// Note: this type is marked as 'beforefieldinit'.
		static LocalBuilder()
		{
			Il2CppClassPointerStore<LocalBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection.Emit", "LocalBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalBuilder>.NativeClassPtr);
			LocalBuilder.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalBuilder>.NativeClassPtr, "name");
			LocalBuilder.NativeFieldInfoPtr_ilgen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalBuilder>.NativeClassPtr, "ilgen");
			LocalBuilder.NativeFieldInfoPtr_startOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalBuilder>.NativeClassPtr, "startOffset");
			LocalBuilder.NativeFieldInfoPtr_endOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalBuilder>.NativeClassPtr, "endOffset");
		}

		// Token: 0x06004BA7 RID: 19367 RVA: 0x0019A734 File Offset: 0x00198934
		public LocalBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x06004BA8 RID: 19368 RVA: 0x0019A740 File Offset: 0x00198940
		// (set) Token: 0x06004BA9 RID: 19369 RVA: 0x0019A769 File Offset: 0x00198969
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalBuilder.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalBuilder.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x06004BAA RID: 19370 RVA: 0x0019A790 File Offset: 0x00198990
		// (set) Token: 0x06004BAB RID: 19371 RVA: 0x0019A7C4 File Offset: 0x001989C4
		public unsafe ILGenerator ilgen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalBuilder.NativeFieldInfoPtr_ilgen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILGenerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalBuilder.NativeFieldInfoPtr_ilgen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06004BAC RID: 19372 RVA: 0x0019A7EC File Offset: 0x001989EC
		// (set) Token: 0x06004BAD RID: 19373 RVA: 0x0019A814 File Offset: 0x00198A14
		public unsafe int startOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalBuilder.NativeFieldInfoPtr_startOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalBuilder.NativeFieldInfoPtr_startOffset)) = value;
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06004BAE RID: 19374 RVA: 0x0019A838 File Offset: 0x00198A38
		// (set) Token: 0x06004BAF RID: 19375 RVA: 0x0019A860 File Offset: 0x00198A60
		public unsafe int endOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalBuilder.NativeFieldInfoPtr_endOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalBuilder.NativeFieldInfoPtr_endOffset)) = value;
			}
		}

		// Token: 0x04003F87 RID: 16263
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04003F88 RID: 16264
		private static readonly IntPtr NativeFieldInfoPtr_ilgen;

		// Token: 0x04003F89 RID: 16265
		private static readonly IntPtr NativeFieldInfoPtr_startOffset;

		// Token: 0x04003F8A RID: 16266
		private static readonly IntPtr NativeFieldInfoPtr_endOffset;
	}
}
