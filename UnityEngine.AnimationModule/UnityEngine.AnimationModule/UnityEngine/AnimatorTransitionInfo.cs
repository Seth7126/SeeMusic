using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000033 RID: 51
	[StructLayout(2)]
	public struct AnimatorTransitionInfo
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x00004018 File Offset: 0x00002218
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorTransitionInfo()
		{
			Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "AnimatorTransitionInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr);
			AnimatorTransitionInfo.NativeFieldInfoPtr_m_FullPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, "m_FullPath");
			AnimatorTransitionInfo.NativeFieldInfoPtr_m_UserName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, "m_UserName");
			AnimatorTransitionInfo.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, "m_Name");
			AnimatorTransitionInfo.NativeFieldInfoPtr_m_HasFixedDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, "m_HasFixedDuration");
			AnimatorTransitionInfo.NativeFieldInfoPtr_m_Duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, "m_Duration");
			AnimatorTransitionInfo.NativeFieldInfoPtr_m_NormalizedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, "m_NormalizedTime");
			AnimatorTransitionInfo.NativeFieldInfoPtr_m_AnyState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, "m_AnyState");
			AnimatorTransitionInfo.NativeFieldInfoPtr_m_TransitionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, "m_TransitionType");
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000040E8 File Offset: 0x000022E8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimatorTransitionInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000040FC File Offset: 0x000022FC
		public bool IsName(string name)
		{
			return Animator.StringToHash(name) == this.m_Name || Animator.StringToHash(name) == this.m_FullPath;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004130 File Offset: 0x00002330
		public bool IsUserName(string name)
		{
			return Animator.StringToHash(name) == this.m_UserName;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00004150 File Offset: 0x00002350
		public int fullPathHash
		{
			get
			{
				return this.m_FullPath;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00004168 File Offset: 0x00002368
		public int nameHash
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00004180 File Offset: 0x00002380
		public int userNameHash
		{
			get
			{
				return this.m_UserName;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00004198 File Offset: 0x00002398
		public DurationUnit durationUnit
		{
			get
			{
				return this.m_HasFixedDuration ? DurationUnit.Fixed : DurationUnit.Normalized;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000041B8 File Offset: 0x000023B8
		public float duration
		{
			get
			{
				return this.m_Duration;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000041D0 File Offset: 0x000023D0
		public float normalizedTime
		{
			get
			{
				return this.m_NormalizedTime;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000041E8 File Offset: 0x000023E8
		public bool anyState
		{
			get
			{
				return this.m_AnyState;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00004200 File Offset: 0x00002400
		public bool entry
		{
			get
			{
				return (this.m_TransitionType & 2) != 0;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00004220 File Offset: 0x00002420
		public bool exit
		{
			get
			{
				return (this.m_TransitionType & 4) != 0;
			}
		}

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_m_FullPath;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_m_UserName;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_m_HasFixedDuration;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_m_Duration;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_m_NormalizedTime;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_m_AnyState;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_m_TransitionType;

		// Token: 0x04000078 RID: 120
		[FieldOffset(0)]
		public int m_FullPath;

		// Token: 0x04000079 RID: 121
		[FieldOffset(4)]
		public int m_UserName;

		// Token: 0x0400007A RID: 122
		[FieldOffset(8)]
		public int m_Name;

		// Token: 0x0400007B RID: 123
		[FieldOffset(12)]
		[MarshalAs(4)]
		public bool m_HasFixedDuration;

		// Token: 0x0400007C RID: 124
		[FieldOffset(16)]
		public float m_Duration;

		// Token: 0x0400007D RID: 125
		[FieldOffset(20)]
		public float m_NormalizedTime;

		// Token: 0x0400007E RID: 126
		[FieldOffset(24)]
		[MarshalAs(4)]
		public bool m_AnyState;

		// Token: 0x0400007F RID: 127
		[FieldOffset(28)]
		public int m_TransitionType;
	}
}
