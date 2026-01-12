using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.SceneManagement;

namespace UnityEngine
{
	// Token: 0x02000126 RID: 294
	public static class PhysicsSceneExtensions2D
	{
		// Token: 0x06000590 RID: 1424 RVA: 0x0000BC48 File Offset: 0x00009E48
		public static PhysicsScene2D GetPhysicsScene2D(Scene scene)
		{
			bool flag = !scene.IsValid();
			if (flag)
			{
				throw new ArgumentException("Cannot get physics scene; Unity scene is invalid.", "scene");
			}
			PhysicsScene2D physicsScene_Internal = PhysicsSceneExtensions2D.GetPhysicsScene_Internal(scene);
			bool flag2 = physicsScene_Internal.IsValid();
			if (flag2)
			{
				return physicsScene_Internal;
			}
			throw new Exception("The physics scene associated with the Unity scene is invalid.");
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0000BC98 File Offset: 0x00009E98
		public static PhysicsScene2D GetPhysicsScene_Internal(Scene scene)
		{
			PhysicsScene2D physicsScene2D;
			PhysicsSceneExtensions2D.GetPhysicsScene_Internal_Injected(ref scene, out physicsScene2D);
			return physicsScene2D;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0000BCAF File Offset: 0x00009EAF
		public static void GetPhysicsScene_Internal_Injected(ref Scene scene, out PhysicsScene2D ret)
		{
			PhysicsSceneExtensions2D.GetPhysicsScene_Internal_InjectedDelegateField(ref scene, out ret);
		}

		// Token: 0x0400019D RID: 413
		private static readonly PhysicsSceneExtensions2D.GetPhysicsScene_Internal_InjectedDelegate GetPhysicsScene_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsSceneExtensions2D.GetPhysicsScene_Internal_InjectedDelegate>("UnityEngine.PhysicsSceneExtensions2D::GetPhysicsScene_Internal_Injected");

		// Token: 0x02000127 RID: 295
		// (Invoke) Token: 0x06000595 RID: 1429
		private delegate void GetPhysicsScene_Internal_InjectedDelegate(IntPtr scene, [Out] IntPtr ret);
	}
}
