using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000030 RID: 48
	[StructLayout(2)]
	public struct AnimatorClipInfo
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00003CC8 File Offset: 0x00001EC8
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorClipInfo()
		{
			Il2CppClassPointerStore<AnimatorClipInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "AnimatorClipInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorClipInfo>.NativeClassPtr);
			AnimatorClipInfo.NativeFieldInfoPtr_m_ClipInstanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorClipInfo>.NativeClassPtr, "m_ClipInstanceID");
			AnimatorClipInfo.NativeFieldInfoPtr_m_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorClipInfo>.NativeClassPtr, "m_Weight");
			AnimatorClipInfo.InstanceIDToAnimationClipPPtrDelegateField = IL2CPP.ResolveICall<AnimatorClipInfo.InstanceIDToAnimationClipPPtrDelegate>("UnityEngine.AnimatorClipInfo::InstanceIDToAnimationClipPPtr");
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00003D2F File Offset: 0x00001F2F
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimatorClipInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00003D44 File Offset: 0x00001F44
		public AnimationClip clip
		{
			get
			{
				return (this.m_ClipInstanceID != 0) ? AnimatorClipInfo.InstanceIDToAnimationClipPPtr(this.m_ClipInstanceID) : null;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00003D6C File Offset: 0x00001F6C
		public float weight
		{
			get
			{
				return this.m_Weight;
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00003D84 File Offset: 0x00001F84
		public static AnimationClip InstanceIDToAnimationClipPPtr(int instanceID)
		{
			IntPtr intPtr = AnimatorClipInfo.InstanceIDToAnimationClipPPtrDelegateField(instanceID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
		}

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr_m_ClipInstanceID;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeFieldInfoPtr_m_Weight;

		// Token: 0x0400005A RID: 90
		[FieldOffset(0)]
		public int m_ClipInstanceID;

		// Token: 0x0400005B RID: 91
		[FieldOffset(4)]
		public float m_Weight;

		// Token: 0x0400005C RID: 92
		private static readonly AnimatorClipInfo.InstanceIDToAnimationClipPPtrDelegate InstanceIDToAnimationClipPPtrDelegateField;

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060000D5 RID: 213
		private delegate IntPtr InstanceIDToAnimationClipPPtrDelegate(int instanceID);
	}
}
