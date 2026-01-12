using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x020001D5 RID: 469
	public class HumanPoseHandler
	{
		// Token: 0x060007E2 RID: 2018 RVA: 0x0000ED42 File Offset: 0x0000CF42
		public static IntPtr Internal_CreateFromRoot(Avatar avatar, Transform root)
		{
			return HumanPoseHandler.Internal_CreateFromRootDelegateField(IL2CPP.Il2CppObjectBaseToPtr(avatar), IL2CPP.Il2CppObjectBaseToPtr(root));
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0000EDF4 File Offset: 0x0000CFF4
		public static IntPtr Internal_CreateFromJointPaths(Avatar avatar, Il2CppStringArray jointPaths)
		{
			return HumanPoseHandler.Internal_CreateFromJointPathsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(avatar), IL2CPP.Il2CppObjectBaseToPtr(jointPaths));
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0000EE12 File Offset: 0x0000D012
		public static void Internal_Destroy(IntPtr ptr)
		{
			HumanPoseHandler.Internal_DestroyDelegateField(ptr);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0000EE22 File Offset: 0x0000D022
		public void GetHumanPose(out Vector3 bodyPosition, out Quaternion bodyRotation, [Out] Il2CppStructArray<float> muscles)
		{
			HumanPoseHandler.GetHumanPoseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out bodyPosition, out bodyRotation, IL2CPP.Il2CppObjectBaseToPtr(muscles));
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0000EE45 File Offset: 0x0000D045
		public void SetHumanPose(ref Vector3 bodyPosition, ref Quaternion bodyRotation, Il2CppStructArray<float> muscles)
		{
			HumanPoseHandler.SetHumanPoseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref bodyPosition, ref bodyRotation, IL2CPP.Il2CppObjectBaseToPtr(muscles));
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0000EE68 File Offset: 0x0000D068
		public void GetInternalHumanPose(out Vector3 bodyPosition, out Quaternion bodyRotation, [Out] Il2CppStructArray<float> muscles)
		{
			HumanPoseHandler.GetInternalHumanPoseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out bodyPosition, out bodyRotation, IL2CPP.Il2CppObjectBaseToPtr(muscles));
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0000EE8B File Offset: 0x0000D08B
		public void SetInternalHumanPose(ref Vector3 bodyPosition, ref Quaternion bodyRotation, Il2CppStructArray<float> muscles)
		{
			HumanPoseHandler.SetInternalHumanPoseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref bodyPosition, ref bodyRotation, IL2CPP.Il2CppObjectBaseToPtr(muscles));
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0000EEAE File Offset: 0x0000D0AE
		public unsafe void GetInternalAvatarPose(void* avatarPose, int avatarPoseLength)
		{
			HumanPoseHandler.GetInternalAvatarPoseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(avatarPose), avatarPoseLength);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0000EECD File Offset: 0x0000D0CD
		public unsafe void SetInternalAvatarPose(void* avatarPose, int avatarPoseLength)
		{
			HumanPoseHandler.SetInternalAvatarPoseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(avatarPose), avatarPoseLength);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public void Dispose()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public void GetInternalAvatarPose(NativeArray<float> avatarPose)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public void SetInternalAvatarPose(NativeArray<float> avatarPose)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400038B RID: 907
		private static readonly HumanPoseHandler.Internal_CreateFromRootDelegate Internal_CreateFromRootDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.Internal_CreateFromRootDelegate>("UnityEngine.HumanPoseHandler::Internal_CreateFromRoot");

		// Token: 0x0400038C RID: 908
		private static readonly HumanPoseHandler.Internal_CreateFromJointPathsDelegate Internal_CreateFromJointPathsDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.Internal_CreateFromJointPathsDelegate>("UnityEngine.HumanPoseHandler::Internal_CreateFromJointPaths");

		// Token: 0x0400038D RID: 909
		private static readonly HumanPoseHandler.Internal_DestroyDelegate Internal_DestroyDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.Internal_DestroyDelegate>("UnityEngine.HumanPoseHandler::Internal_Destroy");

		// Token: 0x0400038E RID: 910
		private static readonly HumanPoseHandler.GetHumanPoseDelegate GetHumanPoseDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.GetHumanPoseDelegate>("UnityEngine.HumanPoseHandler::GetHumanPose");

		// Token: 0x0400038F RID: 911
		private static readonly HumanPoseHandler.SetHumanPoseDelegate SetHumanPoseDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.SetHumanPoseDelegate>("UnityEngine.HumanPoseHandler::SetHumanPose");

		// Token: 0x04000390 RID: 912
		private static readonly HumanPoseHandler.GetInternalHumanPoseDelegate GetInternalHumanPoseDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.GetInternalHumanPoseDelegate>("UnityEngine.HumanPoseHandler::GetInternalHumanPose");

		// Token: 0x04000391 RID: 913
		private static readonly HumanPoseHandler.SetInternalHumanPoseDelegate SetInternalHumanPoseDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.SetInternalHumanPoseDelegate>("UnityEngine.HumanPoseHandler::SetInternalHumanPose");

		// Token: 0x04000392 RID: 914
		private static readonly HumanPoseHandler.GetInternalAvatarPoseDelegate GetInternalAvatarPoseDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.GetInternalAvatarPoseDelegate>("UnityEngine.HumanPoseHandler::GetInternalAvatarPose");

		// Token: 0x04000393 RID: 915
		private static readonly HumanPoseHandler.SetInternalAvatarPoseDelegate SetInternalAvatarPoseDelegateField = IL2CPP.ResolveICall<HumanPoseHandler.SetInternalAvatarPoseDelegate>("UnityEngine.HumanPoseHandler::SetInternalAvatarPose");

		// Token: 0x020001D6 RID: 470
		// (Invoke) Token: 0x060007F0 RID: 2032
		private delegate IntPtr Internal_CreateFromRootDelegate(IntPtr avatar, IntPtr root);

		// Token: 0x020001D7 RID: 471
		// (Invoke) Token: 0x060007F2 RID: 2034
		private delegate IntPtr Internal_CreateFromJointPathsDelegate(IntPtr avatar, IntPtr jointPaths);

		// Token: 0x020001D8 RID: 472
		// (Invoke) Token: 0x060007F4 RID: 2036
		private delegate void Internal_DestroyDelegate(IntPtr ptr);

		// Token: 0x020001D9 RID: 473
		// (Invoke) Token: 0x060007F6 RID: 2038
		private delegate void GetHumanPoseDelegate(IntPtr @this, [Out] IntPtr bodyPosition, [Out] IntPtr bodyRotation, [Out] IntPtr muscles);

		// Token: 0x020001DA RID: 474
		// (Invoke) Token: 0x060007F8 RID: 2040
		private delegate void SetHumanPoseDelegate(IntPtr @this, IntPtr bodyPosition, IntPtr bodyRotation, IntPtr muscles);

		// Token: 0x020001DB RID: 475
		// (Invoke) Token: 0x060007FA RID: 2042
		private delegate void GetInternalHumanPoseDelegate(IntPtr @this, [Out] IntPtr bodyPosition, [Out] IntPtr bodyRotation, [Out] IntPtr muscles);

		// Token: 0x020001DC RID: 476
		// (Invoke) Token: 0x060007FC RID: 2044
		private delegate void SetInternalHumanPoseDelegate(IntPtr @this, IntPtr bodyPosition, IntPtr bodyRotation, IntPtr muscles);

		// Token: 0x020001DD RID: 477
		// (Invoke) Token: 0x060007FE RID: 2046
		private delegate void GetInternalAvatarPoseDelegate(IntPtr @this, IntPtr avatarPose, int avatarPoseLength);

		// Token: 0x020001DE RID: 478
		// (Invoke) Token: 0x06000800 RID: 2048
		private delegate void SetInternalAvatarPoseDelegate(IntPtr @this, IntPtr avatarPose, int avatarPoseLength);
	}
}
