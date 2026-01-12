using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000181 RID: 385
	public class AvatarBuilder
	{
		// Token: 0x06000710 RID: 1808 RVA: 0x0000E0BC File Offset: 0x0000C2BC
		public static Avatar BuildHumanAvatar(GameObject go, HumanDescription humanDescription)
		{
			bool flag = go == null;
			if (flag)
			{
				throw new NullReferenceException();
			}
			return AvatarBuilder.BuildHumanAvatarInternal(go, humanDescription);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0000E0E6 File Offset: 0x0000C2E6
		public static Avatar BuildHumanAvatarInternal(GameObject go, HumanDescription humanDescription)
		{
			return AvatarBuilder.BuildHumanAvatarInternal_Injected(go, ref humanDescription);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		public static Avatar BuildGenericAvatar(GameObject go, string rootMotionTransformName)
		{
			IntPtr intPtr = AvatarBuilder.BuildGenericAvatarDelegateField(IL2CPP.Il2CppObjectBaseToPtr(go), IL2CPP.ManagedStringToIl2Cpp(rootMotionTransformName));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Avatar>(intPtr2) : null;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0000E154 File Offset: 0x0000C354
		public unsafe static Avatar BuildHumanAvatarInternal_Injected(GameObject go, ref HumanDescription humanDescription)
		{
			AvatarBuilder.BuildHumanAvatarInternal_InjectedDelegate buildHumanAvatarInternal_InjectedDelegateField = AvatarBuilder.BuildHumanAvatarInternal_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(go);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(humanDescription);
			IntPtr intPtr3 = buildHumanAvatarInternal_InjectedDelegateField(intPtr, &intPtr2);
			IntPtr intPtr4 = intPtr3;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Avatar>(intPtr4) : null;
		}

		// Token: 0x04000280 RID: 640
		private static readonly AvatarBuilder.BuildGenericAvatarDelegate BuildGenericAvatarDelegateField = IL2CPP.ResolveICall<AvatarBuilder.BuildGenericAvatarDelegate>("UnityEngine.AvatarBuilder::BuildGenericAvatar");

		// Token: 0x04000281 RID: 641
		private static readonly AvatarBuilder.BuildHumanAvatarInternal_InjectedDelegate BuildHumanAvatarInternal_InjectedDelegateField = IL2CPP.ResolveICall<AvatarBuilder.BuildHumanAvatarInternal_InjectedDelegate>("UnityEngine.AvatarBuilder::BuildHumanAvatarInternal_Injected");

		// Token: 0x02000182 RID: 386
		// (Invoke) Token: 0x06000716 RID: 1814
		private delegate IntPtr BuildGenericAvatarDelegate(IntPtr go, IntPtr rootMotionTransformName);

		// Token: 0x02000183 RID: 387
		// (Invoke) Token: 0x06000718 RID: 1816
		private delegate IntPtr BuildHumanAvatarInternal_InjectedDelegate(IntPtr go, IntPtr humanDescription);
	}
}
