using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000D8 RID: 216
	public sealed class HumanDescription : ValueType
	{
		// Token: 0x060003A2 RID: 930 RVA: 0x00007A78 File Offset: 0x00005C78
		// Note: this type is marked as 'beforefieldinit'.
		static HumanDescription()
		{
			Il2CppClassPointerStore<HumanDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "HumanDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr);
			HumanDescription.NativeFieldInfoPtr_human = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "human");
			HumanDescription.NativeFieldInfoPtr_skeleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "skeleton");
			HumanDescription.NativeFieldInfoPtr_m_ArmTwist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_ArmTwist");
			HumanDescription.NativeFieldInfoPtr_m_ForeArmTwist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_ForeArmTwist");
			HumanDescription.NativeFieldInfoPtr_m_UpperLegTwist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_UpperLegTwist");
			HumanDescription.NativeFieldInfoPtr_m_LegTwist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_LegTwist");
			HumanDescription.NativeFieldInfoPtr_m_ArmStretch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_ArmStretch");
			HumanDescription.NativeFieldInfoPtr_m_LegStretch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_LegStretch");
			HumanDescription.NativeFieldInfoPtr_m_FeetSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_FeetSpacing");
			HumanDescription.NativeFieldInfoPtr_m_GlobalScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_GlobalScale");
			HumanDescription.NativeFieldInfoPtr_m_RootMotionBoneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_RootMotionBoneName");
			HumanDescription.NativeFieldInfoPtr_m_HasTranslationDoF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_HasTranslationDoF");
			HumanDescription.NativeFieldInfoPtr_m_HasExtraRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_HasExtraRoot");
			HumanDescription.NativeFieldInfoPtr_m_SkeletonHasParents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr, "m_SkeletonHasParents");
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000075AC File Offset: 0x000057AC
		public HumanDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00007BC0 File Offset: 0x00005DC0
		public HumanDescription()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HumanDescription>.NativeClassPtr))
		{
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00007BD4 File Offset: 0x00005DD4
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00007C08 File Offset: 0x00005E08
		public unsafe Il2CppReferenceArray<HumanBone> human
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_human);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HumanBone>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_human), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00007C30 File Offset: 0x00005E30
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00007C64 File Offset: 0x00005E64
		public unsafe Il2CppReferenceArray<SkeletonBone> skeleton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_skeleton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SkeletonBone>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_skeleton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00007C8C File Offset: 0x00005E8C
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00007CB4 File Offset: 0x00005EB4
		public unsafe float m_ArmTwist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_ArmTwist);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_ArmTwist)) = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00007CD8 File Offset: 0x00005ED8
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00007D00 File Offset: 0x00005F00
		public unsafe float m_ForeArmTwist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_ForeArmTwist);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_ForeArmTwist)) = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00007D24 File Offset: 0x00005F24
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00007D4C File Offset: 0x00005F4C
		public unsafe float m_UpperLegTwist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_UpperLegTwist);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_UpperLegTwist)) = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00007D70 File Offset: 0x00005F70
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00007D98 File Offset: 0x00005F98
		public unsafe float m_LegTwist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_LegTwist);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_LegTwist)) = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00007DBC File Offset: 0x00005FBC
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00007DE4 File Offset: 0x00005FE4
		public unsafe float m_ArmStretch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_ArmStretch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_ArmStretch)) = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00007E08 File Offset: 0x00006008
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00007E30 File Offset: 0x00006030
		public unsafe float m_LegStretch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_LegStretch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_LegStretch)) = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00007E54 File Offset: 0x00006054
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00007E7C File Offset: 0x0000607C
		public unsafe float m_FeetSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_FeetSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_FeetSpacing)) = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00007EA0 File Offset: 0x000060A0
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00007EC8 File Offset: 0x000060C8
		public unsafe float m_GlobalScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_GlobalScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_GlobalScale)) = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00007EEC File Offset: 0x000060EC
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00007F15 File Offset: 0x00006115
		public unsafe string m_RootMotionBoneName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_RootMotionBoneName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_RootMotionBoneName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00007F3C File Offset: 0x0000613C
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00007F64 File Offset: 0x00006164
		public unsafe bool m_HasTranslationDoF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_HasTranslationDoF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_HasTranslationDoF)) = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00007F88 File Offset: 0x00006188
		// (set) Token: 0x060003BE RID: 958 RVA: 0x00007FB0 File Offset: 0x000061B0
		public unsafe bool m_HasExtraRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_HasExtraRoot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_HasExtraRoot)) = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00007FD4 File Offset: 0x000061D4
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00007FFC File Offset: 0x000061FC
		public unsafe bool m_SkeletonHasParents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_SkeletonHasParents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HumanDescription.NativeFieldInfoPtr_m_SkeletonHasParents)) = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00008020 File Offset: 0x00006220
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00008038 File Offset: 0x00006238
		public float upperArmTwist
		{
			get
			{
				return this.m_ArmTwist;
			}
			set
			{
				this.m_ArmTwist = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00008044 File Offset: 0x00006244
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0000805C File Offset: 0x0000625C
		public float lowerArmTwist
		{
			get
			{
				return this.m_ForeArmTwist;
			}
			set
			{
				this.m_ForeArmTwist = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00008068 File Offset: 0x00006268
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00008080 File Offset: 0x00006280
		public float upperLegTwist
		{
			get
			{
				return this.m_UpperLegTwist;
			}
			set
			{
				this.m_UpperLegTwist = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000808C File Offset: 0x0000628C
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x000080A4 File Offset: 0x000062A4
		public float lowerLegTwist
		{
			get
			{
				return this.m_LegTwist;
			}
			set
			{
				this.m_LegTwist = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x000080B0 File Offset: 0x000062B0
		// (set) Token: 0x060003CA RID: 970 RVA: 0x000080C8 File Offset: 0x000062C8
		public float armStretch
		{
			get
			{
				return this.m_ArmStretch;
			}
			set
			{
				this.m_ArmStretch = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003CB RID: 971 RVA: 0x000080D4 File Offset: 0x000062D4
		// (set) Token: 0x060003CC RID: 972 RVA: 0x000080EC File Offset: 0x000062EC
		public float legStretch
		{
			get
			{
				return this.m_LegStretch;
			}
			set
			{
				this.m_LegStretch = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003CD RID: 973 RVA: 0x000080F8 File Offset: 0x000062F8
		// (set) Token: 0x060003CE RID: 974 RVA: 0x00008110 File Offset: 0x00006310
		public float feetSpacing
		{
			get
			{
				return this.m_FeetSpacing;
			}
			set
			{
				this.m_FeetSpacing = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0000811C File Offset: 0x0000631C
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00008134 File Offset: 0x00006334
		public bool hasTranslationDoF
		{
			get
			{
				return this.m_HasTranslationDoF;
			}
			set
			{
				this.m_HasTranslationDoF = value;
			}
		}

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr_human;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr_skeleton;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeFieldInfoPtr_m_ArmTwist;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeFieldInfoPtr_m_ForeArmTwist;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeFieldInfoPtr_m_UpperLegTwist;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeFieldInfoPtr_m_LegTwist;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeFieldInfoPtr_m_ArmStretch;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeFieldInfoPtr_m_LegStretch;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeFieldInfoPtr_m_FeetSpacing;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeFieldInfoPtr_m_GlobalScale;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeFieldInfoPtr_m_RootMotionBoneName;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeFieldInfoPtr_m_HasTranslationDoF;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_m_HasExtraRoot;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr_m_SkeletonHasParents;
	}
}
