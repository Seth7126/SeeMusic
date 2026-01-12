using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.SceneManagement;

namespace UnityEngine
{
	// Token: 0x020001E7 RID: 487
	public static class PhysicsSceneExtensions
	{
		// Token: 0x060007ED RID: 2029 RVA: 0x0000CF88 File Offset: 0x0000B188
		public static PhysicsScene GetPhysicsScene(Scene scene)
		{
			bool flag = !scene.IsValid();
			if (flag)
			{
				throw new ArgumentException("Cannot get physics scene; Unity scene is invalid.", "scene");
			}
			PhysicsScene physicsScene_Internal = PhysicsSceneExtensions.GetPhysicsScene_Internal(scene);
			bool flag2 = physicsScene_Internal.IsValid();
			if (flag2)
			{
				return physicsScene_Internal;
			}
			throw new Exception("The physics scene associated with the Unity scene is invalid.");
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
		public static PhysicsScene GetPhysicsScene_Internal(Scene scene)
		{
			PhysicsScene physicsScene;
			PhysicsSceneExtensions.GetPhysicsScene_Internal_Injected(ref scene, out physicsScene);
			return physicsScene;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0000CFEF File Offset: 0x0000B1EF
		public static void GetPhysicsScene_Internal_Injected(ref Scene scene, out PhysicsScene ret)
		{
			PhysicsSceneExtensions.GetPhysicsScene_Internal_InjectedDelegateField(ref scene, out ret);
		}

		// Token: 0x040002BD RID: 701
		private static readonly PhysicsSceneExtensions.GetPhysicsScene_Internal_InjectedDelegate GetPhysicsScene_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsSceneExtensions.GetPhysicsScene_Internal_InjectedDelegate>("UnityEngine.PhysicsSceneExtensions::GetPhysicsScene_Internal_Injected");

		// Token: 0x020001E8 RID: 488
		// (Invoke) Token: 0x060007F2 RID: 2034
		private delegate void GetPhysicsScene_Internal_InjectedDelegate(IntPtr scene, [Out] IntPtr ret);
	}
}
