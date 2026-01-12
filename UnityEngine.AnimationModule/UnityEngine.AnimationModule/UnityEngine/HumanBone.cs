using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000D7 RID: 215
	public sealed class HumanBone : ValueType
	{
		// Token: 0x06000395 RID: 917 RVA: 0x000078C4 File Offset: 0x00005AC4
		// Note: this type is marked as 'beforefieldinit'.
		static HumanBone()
		{
			Il2CppClassPointerStore<HumanBone>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "HumanBone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HumanBone>.NativeClassPtr);
			HumanBone.NativeFieldInfoPtr_m_BoneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanBone>.NativeClassPtr, "m_BoneName");
			HumanBone.NativeFieldInfoPtr_m_HumanName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanBone>.NativeClassPtr, "m_HumanName");
			HumanBone.NativeFieldInfoPtr_limit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanBone>.NativeClassPtr, "limit");
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000075AC File Offset: 0x000057AC
		public HumanBone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00007930 File Offset: 0x00005B30
		public HumanBone()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HumanBone>.NativeClassPtr))
		{
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00007944 File Offset: 0x00005B44
		// (set) Token: 0x06000399 RID: 921 RVA: 0x0000796D File Offset: 0x00005B6D
		public unsafe string m_BoneName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanBone.NativeFieldInfoPtr_m_BoneName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanBone.NativeFieldInfoPtr_m_BoneName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00007994 File Offset: 0x00005B94
		// (set) Token: 0x0600039B RID: 923 RVA: 0x000079BD File Offset: 0x00005BBD
		public unsafe string m_HumanName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanBone.NativeFieldInfoPtr_m_HumanName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanBone.NativeFieldInfoPtr_m_HumanName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600039C RID: 924 RVA: 0x000079E4 File Offset: 0x00005BE4
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00007A0C File Offset: 0x00005C0C
		public unsafe HumanLimit limit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanBone.NativeFieldInfoPtr_limit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanBone.NativeFieldInfoPtr_limit)) = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00007A30 File Offset: 0x00005C30
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00007A48 File Offset: 0x00005C48
		public string boneName
		{
			get
			{
				return this.m_BoneName;
			}
			set
			{
				this.m_BoneName = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00007A54 File Offset: 0x00005C54
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00007A6C File Offset: 0x00005C6C
		public string humanName
		{
			get
			{
				return this.m_HumanName;
			}
			set
			{
				this.m_HumanName = value;
			}
		}

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr_m_BoneName;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeFieldInfoPtr_m_HumanName;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeFieldInfoPtr_limit;
	}
}
