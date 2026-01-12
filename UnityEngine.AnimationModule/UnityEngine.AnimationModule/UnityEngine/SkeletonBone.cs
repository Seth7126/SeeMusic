using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000D5 RID: 213
	public sealed class SkeletonBone : ValueType
	{
		// Token: 0x0600037A RID: 890 RVA: 0x00007518 File Offset: 0x00005718
		// Note: this type is marked as 'beforefieldinit'.
		static SkeletonBone()
		{
			Il2CppClassPointerStore<SkeletonBone>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "SkeletonBone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkeletonBone>.NativeClassPtr);
			SkeletonBone.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkeletonBone>.NativeClassPtr, "name");
			SkeletonBone.NativeFieldInfoPtr_parentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkeletonBone>.NativeClassPtr, "parentName");
			SkeletonBone.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkeletonBone>.NativeClassPtr, "position");
			SkeletonBone.NativeFieldInfoPtr_rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkeletonBone>.NativeClassPtr, "rotation");
			SkeletonBone.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkeletonBone>.NativeClassPtr, "scale");
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000075AC File Offset: 0x000057AC
		public SkeletonBone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x000075B5 File Offset: 0x000057B5
		public SkeletonBone()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkeletonBone>.NativeClassPtr))
		{
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600037D RID: 893 RVA: 0x000075C8 File Offset: 0x000057C8
		// (set) Token: 0x0600037E RID: 894 RVA: 0x000075F1 File Offset: 0x000057F1
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00007618 File Offset: 0x00005818
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00007641 File Offset: 0x00005841
		public unsafe string parentName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_parentName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_parentName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00007668 File Offset: 0x00005868
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00007690 File Offset: 0x00005890
		public unsafe Vector3 position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_position)) = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000383 RID: 899 RVA: 0x000076B4 File Offset: 0x000058B4
		// (set) Token: 0x06000384 RID: 900 RVA: 0x000076DC File Offset: 0x000058DC
		public unsafe Quaternion rotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_rotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_rotation)) = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00007700 File Offset: 0x00005900
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00007728 File Offset: 0x00005928
		public unsafe Vector3 scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkeletonBone.NativeFieldInfoPtr_scale)) = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0000774C File Offset: 0x0000594C
		// (set) Token: 0x06000388 RID: 904 RVA: 0x0000633C File Offset: 0x0000453C
		public int transformModified
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr_parentName;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeFieldInfoPtr_rotation;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeFieldInfoPtr_scale;
	}
}
