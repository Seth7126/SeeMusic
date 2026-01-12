using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000032 RID: 50
	[StructLayout(2)]
	public struct AnimatorStateInfo
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x00003DB8 File Offset: 0x00001FB8
		[CallerCount(120)]
		[CachedScanResults(RefRangeStart = 1165321, RefRangeEnd = 1165441, XrefRangeStart = 1165319, XrefRangeEnd = 1165321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorStateInfo.NativeMethodInfoPtr_IsName_Public_Boolean_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003E10 File Offset: 0x00002010
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorStateInfo()
		{
			Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "AnimatorStateInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr);
			AnimatorStateInfo.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_Name");
			AnimatorStateInfo.NativeFieldInfoPtr_m_Path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_Path");
			AnimatorStateInfo.NativeFieldInfoPtr_m_FullPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_FullPath");
			AnimatorStateInfo.NativeFieldInfoPtr_m_NormalizedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_NormalizedTime");
			AnimatorStateInfo.NativeFieldInfoPtr_m_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_Length");
			AnimatorStateInfo.NativeFieldInfoPtr_m_Speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_Speed");
			AnimatorStateInfo.NativeFieldInfoPtr_m_SpeedMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_SpeedMultiplier");
			AnimatorStateInfo.NativeFieldInfoPtr_m_Tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_Tag");
			AnimatorStateInfo.NativeFieldInfoPtr_m_Loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, "m_Loop");
			AnimatorStateInfo.NativeMethodInfoPtr_IsName_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, 100663325);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003F08 File Offset: 0x00002108
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimatorStateInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00003F1C File Offset: 0x0000211C
		public int fullPathHash
		{
			get
			{
				return this.m_FullPath;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00003F34 File Offset: 0x00002134
		public int nameHash
		{
			get
			{
				return this.m_Path;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003F4C File Offset: 0x0000214C
		public int shortNameHash
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00003F64 File Offset: 0x00002164
		public float normalizedTime
		{
			get
			{
				return this.m_NormalizedTime;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00003F7C File Offset: 0x0000217C
		public float length
		{
			get
			{
				return this.m_Length;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00003F94 File Offset: 0x00002194
		public float speed
		{
			get
			{
				return this.m_Speed;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00003FAC File Offset: 0x000021AC
		public float speedMultiplier
		{
			get
			{
				return this.m_SpeedMultiplier;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00003FC4 File Offset: 0x000021C4
		public int tagHash
		{
			get
			{
				return this.m_Tag;
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003FDC File Offset: 0x000021DC
		public bool IsTag(string tag)
		{
			return Animator.StringToHash(tag) == this.m_Tag;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00003FFC File Offset: 0x000021FC
		public bool loop
		{
			get
			{
				return this.m_Loop != 0;
			}
		}

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr_m_Path;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr_m_FullPath;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_m_NormalizedTime;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_m_Length;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_m_Speed;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_m_SpeedMultiplier;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_m_Tag;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_m_Loop;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_IsName_Public_Boolean_String_0;

		// Token: 0x04000067 RID: 103
		[FieldOffset(0)]
		public int m_Name;

		// Token: 0x04000068 RID: 104
		[FieldOffset(4)]
		public int m_Path;

		// Token: 0x04000069 RID: 105
		[FieldOffset(8)]
		public int m_FullPath;

		// Token: 0x0400006A RID: 106
		[FieldOffset(12)]
		public float m_NormalizedTime;

		// Token: 0x0400006B RID: 107
		[FieldOffset(16)]
		public float m_Length;

		// Token: 0x0400006C RID: 108
		[FieldOffset(20)]
		public float m_Speed;

		// Token: 0x0400006D RID: 109
		[FieldOffset(24)]
		public float m_SpeedMultiplier;

		// Token: 0x0400006E RID: 110
		[FieldOffset(28)]
		public int m_Tag;

		// Token: 0x0400006F RID: 111
		[FieldOffset(32)]
		public int m_Loop;
	}
}
