using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000114 RID: 276
	public class Joint2D : Behaviour
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0000B728 File Offset: 0x00009928
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x0000B8AD File Offset: 0x00009AAD
		public unsafe Rigidbody2D connectedBody
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1177854, RefRangeEnd = 1177856, XrefRangeStart = 1177852, XrefRangeEnd = 1177854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Joint2D.NativeMethodInfoPtr_get_connectedBody_Public_get_Rigidbody2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Rigidbody2D>(intPtr3) : null;
			}
			set
			{
				Joint2D.set_connectedBodyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0000B780 File Offset: 0x00009980
		// Note: this type is marked as 'beforefieldinit'.
		static Joint2D()
		{
			Il2CppClassPointerStore<Joint2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "Joint2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Joint2D>.NativeClassPtr);
			Joint2D.NativeMethodInfoPtr_get_connectedBody_Public_get_Rigidbody2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Joint2D>.NativeClassPtr, 100663358);
			Joint2D.get_attachedRigidbodyDelegateField = IL2CPP.ResolveICall<Joint2D.get_attachedRigidbodyDelegate>("UnityEngine.Joint2D::get_attachedRigidbody");
			Joint2D.set_connectedBodyDelegateField = IL2CPP.ResolveICall<Joint2D.set_connectedBodyDelegate>("UnityEngine.Joint2D::set_connectedBody");
			Joint2D.get_enableCollisionDelegateField = IL2CPP.ResolveICall<Joint2D.get_enableCollisionDelegate>("UnityEngine.Joint2D::get_enableCollision");
			Joint2D.set_enableCollisionDelegateField = IL2CPP.ResolveICall<Joint2D.set_enableCollisionDelegate>("UnityEngine.Joint2D::set_enableCollision");
			Joint2D.get_breakForceDelegateField = IL2CPP.ResolveICall<Joint2D.get_breakForceDelegate>("UnityEngine.Joint2D::get_breakForce");
			Joint2D.set_breakForceDelegateField = IL2CPP.ResolveICall<Joint2D.set_breakForceDelegate>("UnityEngine.Joint2D::set_breakForce");
			Joint2D.get_breakTorqueDelegateField = IL2CPP.ResolveICall<Joint2D.get_breakTorqueDelegate>("UnityEngine.Joint2D::get_breakTorque");
			Joint2D.set_breakTorqueDelegateField = IL2CPP.ResolveICall<Joint2D.set_breakTorqueDelegate>("UnityEngine.Joint2D::set_breakTorque");
			Joint2D.get_reactionTorqueDelegateField = IL2CPP.ResolveICall<Joint2D.get_reactionTorqueDelegate>("UnityEngine.Joint2D::get_reactionTorque");
			Joint2D.GetReactionTorqueDelegateField = IL2CPP.ResolveICall<Joint2D.GetReactionTorqueDelegate>("UnityEngine.Joint2D::GetReactionTorque");
			Joint2D.get_reactionForce_InjectedDelegateField = IL2CPP.ResolveICall<Joint2D.get_reactionForce_InjectedDelegate>("UnityEngine.Joint2D::get_reactionForce_Injected");
			Joint2D.GetReactionForce_InjectedDelegateField = IL2CPP.ResolveICall<Joint2D.GetReactionForce_InjectedDelegate>("UnityEngine.Joint2D::GetReactionForce_Injected");
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0000A535 File Offset: 0x00008735
		public Joint2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0000B878 File Offset: 0x00009A78
		public Rigidbody2D attachedRigidbody
		{
			get
			{
				IntPtr intPtr = Joint2D.get_attachedRigidbodyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody2D>(intPtr2) : null;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0000B8C8 File Offset: 0x00009AC8
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0000B8DA File Offset: 0x00009ADA
		public bool enableCollision
		{
			get
			{
				return Joint2D.get_enableCollisionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint2D.set_enableCollisionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0000B8F0 File Offset: 0x00009AF0
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0000B902 File Offset: 0x00009B02
		public float breakForce
		{
			get
			{
				return Joint2D.get_breakForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint2D.set_breakForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0000B918 File Offset: 0x00009B18
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x0000B92A File Offset: 0x00009B2A
		public float breakTorque
		{
			get
			{
				return Joint2D.get_breakTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint2D.set_breakTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0000B940 File Offset: 0x00009B40
		public Vector2 reactionForce
		{
			get
			{
				Vector2 vector;
				this.get_reactionForce_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0000B956 File Offset: 0x00009B56
		public float reactionTorque
		{
			get
			{
				return Joint2D.get_reactionTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0000B968 File Offset: 0x00009B68
		public Vector2 GetReactionForce(float timeStep)
		{
			Vector2 vector;
			this.GetReactionForce_Injected(timeStep, out vector);
			return vector;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0000B97F File Offset: 0x00009B7F
		public float GetReactionTorque(float timeStep)
		{
			return Joint2D.GetReactionTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), timeStep);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0000B995 File Offset: 0x00009B95
		public void get_reactionForce_Injected(out Vector2 ret)
		{
			Joint2D.get_reactionForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0000B9AB File Offset: 0x00009BAB
		public void GetReactionForce_Injected(float timeStep, out Vector2 ret)
		{
			Joint2D.GetReactionForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), timeStep, out ret);
		}

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_get_connectedBody_Public_get_Rigidbody2D_0;

		// Token: 0x04000189 RID: 393
		private static readonly Joint2D.get_attachedRigidbodyDelegate get_attachedRigidbodyDelegateField;

		// Token: 0x0400018A RID: 394
		private static readonly Joint2D.set_connectedBodyDelegate set_connectedBodyDelegateField;

		// Token: 0x0400018B RID: 395
		private static readonly Joint2D.get_enableCollisionDelegate get_enableCollisionDelegateField;

		// Token: 0x0400018C RID: 396
		private static readonly Joint2D.set_enableCollisionDelegate set_enableCollisionDelegateField;

		// Token: 0x0400018D RID: 397
		private static readonly Joint2D.get_breakForceDelegate get_breakForceDelegateField;

		// Token: 0x0400018E RID: 398
		private static readonly Joint2D.set_breakForceDelegate set_breakForceDelegateField;

		// Token: 0x0400018F RID: 399
		private static readonly Joint2D.get_breakTorqueDelegate get_breakTorqueDelegateField;

		// Token: 0x04000190 RID: 400
		private static readonly Joint2D.set_breakTorqueDelegate set_breakTorqueDelegateField;

		// Token: 0x04000191 RID: 401
		private static readonly Joint2D.get_reactionTorqueDelegate get_reactionTorqueDelegateField;

		// Token: 0x04000192 RID: 402
		private static readonly Joint2D.GetReactionTorqueDelegate GetReactionTorqueDelegateField;

		// Token: 0x04000193 RID: 403
		private static readonly Joint2D.get_reactionForce_InjectedDelegate get_reactionForce_InjectedDelegateField;

		// Token: 0x04000194 RID: 404
		private static readonly Joint2D.GetReactionForce_InjectedDelegate GetReactionForce_InjectedDelegateField;

		// Token: 0x02000115 RID: 277
		// (Invoke) Token: 0x06000565 RID: 1381
		private delegate IntPtr get_attachedRigidbodyDelegate(IntPtr @this);

		// Token: 0x02000116 RID: 278
		// (Invoke) Token: 0x06000567 RID: 1383
		private delegate void set_connectedBodyDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000117 RID: 279
		// (Invoke) Token: 0x06000569 RID: 1385
		private delegate bool get_enableCollisionDelegate(IntPtr @this);

		// Token: 0x02000118 RID: 280
		// (Invoke) Token: 0x0600056B RID: 1387
		private delegate void set_enableCollisionDelegate(IntPtr @this, bool value);

		// Token: 0x02000119 RID: 281
		// (Invoke) Token: 0x0600056D RID: 1389
		private delegate float get_breakForceDelegate(IntPtr @this);

		// Token: 0x0200011A RID: 282
		// (Invoke) Token: 0x0600056F RID: 1391
		private delegate void set_breakForceDelegate(IntPtr @this, float value);

		// Token: 0x0200011B RID: 283
		// (Invoke) Token: 0x06000571 RID: 1393
		private delegate float get_breakTorqueDelegate(IntPtr @this);

		// Token: 0x0200011C RID: 284
		// (Invoke) Token: 0x06000573 RID: 1395
		private delegate void set_breakTorqueDelegate(IntPtr @this, float value);

		// Token: 0x0200011D RID: 285
		// (Invoke) Token: 0x06000575 RID: 1397
		private delegate float get_reactionTorqueDelegate(IntPtr @this);

		// Token: 0x0200011E RID: 286
		// (Invoke) Token: 0x06000577 RID: 1399
		private delegate float GetReactionTorqueDelegate(IntPtr @this, float timeStep);

		// Token: 0x0200011F RID: 287
		// (Invoke) Token: 0x06000579 RID: 1401
		private delegate void get_reactionForce_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000120 RID: 288
		// (Invoke) Token: 0x0600057B RID: 1403
		private delegate void GetReactionForce_InjectedDelegate(IntPtr @this, float timeStep, [Out] IntPtr ret);
	}
}
