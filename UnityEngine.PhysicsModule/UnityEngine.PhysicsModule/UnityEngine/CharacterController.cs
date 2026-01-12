using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200008D RID: 141
	public class CharacterController : Collider
	{
		// Token: 0x060002FD RID: 765 RVA: 0x00007DB8 File Offset: 0x00005FB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175708, RefRangeEnd = 1175709, XrefRangeStart = 1175706, XrefRangeEnd = 1175708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CollisionFlags Move(Vector3 motion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref motion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterController.NativeMethodInfoPtr_Move_Public_CollisionFlags_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00007E1C File Offset: 0x0000601C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175709, XrefRangeEnd = 1175711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CollisionFlags Move_Injected(ref Vector3 motion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &motion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterController.NativeMethodInfoPtr_Move_Injected_Private_CollisionFlags_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00007E80 File Offset: 0x00006080
		// Note: this type is marked as 'beforefieldinit'.
		static CharacterController()
		{
			Il2CppClassPointerStore<CharacterController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "CharacterController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CharacterController>.NativeClassPtr);
			CharacterController.NativeMethodInfoPtr_Move_Public_CollisionFlags_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController>.NativeClassPtr, 100663362);
			CharacterController.NativeMethodInfoPtr_Move_Injected_Private_CollisionFlags_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController>.NativeClassPtr, 100663363);
			CharacterController.get_isGroundedDelegateField = IL2CPP.ResolveICall<CharacterController.get_isGroundedDelegate>("UnityEngine.CharacterController::get_isGrounded");
			CharacterController.get_collisionFlagsDelegateField = IL2CPP.ResolveICall<CharacterController.get_collisionFlagsDelegate>("UnityEngine.CharacterController::get_collisionFlags");
			CharacterController.get_radiusDelegateField = IL2CPP.ResolveICall<CharacterController.get_radiusDelegate>("UnityEngine.CharacterController::get_radius");
			CharacterController.set_radiusDelegateField = IL2CPP.ResolveICall<CharacterController.set_radiusDelegate>("UnityEngine.CharacterController::set_radius");
			CharacterController.get_heightDelegateField = IL2CPP.ResolveICall<CharacterController.get_heightDelegate>("UnityEngine.CharacterController::get_height");
			CharacterController.set_heightDelegateField = IL2CPP.ResolveICall<CharacterController.set_heightDelegate>("UnityEngine.CharacterController::set_height");
			CharacterController.get_slopeLimitDelegateField = IL2CPP.ResolveICall<CharacterController.get_slopeLimitDelegate>("UnityEngine.CharacterController::get_slopeLimit");
			CharacterController.set_slopeLimitDelegateField = IL2CPP.ResolveICall<CharacterController.set_slopeLimitDelegate>("UnityEngine.CharacterController::set_slopeLimit");
			CharacterController.get_stepOffsetDelegateField = IL2CPP.ResolveICall<CharacterController.get_stepOffsetDelegate>("UnityEngine.CharacterController::get_stepOffset");
			CharacterController.set_stepOffsetDelegateField = IL2CPP.ResolveICall<CharacterController.set_stepOffsetDelegate>("UnityEngine.CharacterController::set_stepOffset");
			CharacterController.get_skinWidthDelegateField = IL2CPP.ResolveICall<CharacterController.get_skinWidthDelegate>("UnityEngine.CharacterController::get_skinWidth");
			CharacterController.set_skinWidthDelegateField = IL2CPP.ResolveICall<CharacterController.set_skinWidthDelegate>("UnityEngine.CharacterController::set_skinWidth");
			CharacterController.get_minMoveDistanceDelegateField = IL2CPP.ResolveICall<CharacterController.get_minMoveDistanceDelegate>("UnityEngine.CharacterController::get_minMoveDistance");
			CharacterController.set_minMoveDistanceDelegateField = IL2CPP.ResolveICall<CharacterController.set_minMoveDistanceDelegate>("UnityEngine.CharacterController::set_minMoveDistance");
			CharacterController.get_detectCollisionsDelegateField = IL2CPP.ResolveICall<CharacterController.get_detectCollisionsDelegate>("UnityEngine.CharacterController::get_detectCollisions");
			CharacterController.set_detectCollisionsDelegateField = IL2CPP.ResolveICall<CharacterController.set_detectCollisionsDelegate>("UnityEngine.CharacterController::set_detectCollisions");
			CharacterController.get_enableOverlapRecoveryDelegateField = IL2CPP.ResolveICall<CharacterController.get_enableOverlapRecoveryDelegate>("UnityEngine.CharacterController::get_enableOverlapRecovery");
			CharacterController.set_enableOverlapRecoveryDelegateField = IL2CPP.ResolveICall<CharacterController.set_enableOverlapRecoveryDelegate>("UnityEngine.CharacterController::set_enableOverlapRecovery");
			CharacterController.SimpleMove_InjectedDelegateField = IL2CPP.ResolveICall<CharacterController.SimpleMove_InjectedDelegate>("UnityEngine.CharacterController::SimpleMove_Injected");
			CharacterController.get_velocity_InjectedDelegateField = IL2CPP.ResolveICall<CharacterController.get_velocity_InjectedDelegate>("UnityEngine.CharacterController::get_velocity_Injected");
			CharacterController.get_center_InjectedDelegateField = IL2CPP.ResolveICall<CharacterController.get_center_InjectedDelegate>("UnityEngine.CharacterController::get_center_Injected");
			CharacterController.set_center_InjectedDelegateField = IL2CPP.ResolveICall<CharacterController.set_center_InjectedDelegate>("UnityEngine.CharacterController::set_center_Injected");
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00008022 File Offset: 0x00006222
		public CharacterController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000802B File Offset: 0x0000622B
		public bool SimpleMove(Vector3 speed)
		{
			return this.SimpleMove_Injected(ref speed);
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00008038 File Offset: 0x00006238
		public Vector3 velocity
		{
			get
			{
				Vector3 vector;
				this.get_velocity_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000804E File Offset: 0x0000624E
		public bool isGrounded
		{
			get
			{
				return CharacterController.get_isGroundedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00008060 File Offset: 0x00006260
		public CollisionFlags collisionFlags
		{
			get
			{
				return CharacterController.get_collisionFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00008072 File Offset: 0x00006272
		// (set) Token: 0x06000306 RID: 774 RVA: 0x00008084 File Offset: 0x00006284
		public float radius
		{
			get
			{
				return CharacterController.get_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterController.set_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000809A File Offset: 0x0000629A
		// (set) Token: 0x06000308 RID: 776 RVA: 0x000080AC File Offset: 0x000062AC
		public float height
		{
			get
			{
				return CharacterController.get_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterController.set_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000309 RID: 777 RVA: 0x000080C4 File Offset: 0x000062C4
		// (set) Token: 0x0600030A RID: 778 RVA: 0x000080DA File Offset: 0x000062DA
		public Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600030B RID: 779 RVA: 0x000080E4 File Offset: 0x000062E4
		// (set) Token: 0x0600030C RID: 780 RVA: 0x000080F6 File Offset: 0x000062F6
		public float slopeLimit
		{
			get
			{
				return CharacterController.get_slopeLimitDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterController.set_slopeLimitDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000810C File Offset: 0x0000630C
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000811E File Offset: 0x0000631E
		public float stepOffset
		{
			get
			{
				return CharacterController.get_stepOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterController.set_stepOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00008134 File Offset: 0x00006334
		// (set) Token: 0x06000310 RID: 784 RVA: 0x00008146 File Offset: 0x00006346
		public float skinWidth
		{
			get
			{
				return CharacterController.get_skinWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterController.set_skinWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000815C File Offset: 0x0000635C
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000816E File Offset: 0x0000636E
		public float minMoveDistance
		{
			get
			{
				return CharacterController.get_minMoveDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterController.set_minMoveDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00008184 File Offset: 0x00006384
		// (set) Token: 0x06000314 RID: 788 RVA: 0x00008196 File Offset: 0x00006396
		public bool detectCollisions
		{
			get
			{
				return CharacterController.get_detectCollisionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterController.set_detectCollisionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000315 RID: 789 RVA: 0x000081AC File Offset: 0x000063AC
		// (set) Token: 0x06000316 RID: 790 RVA: 0x000081BE File Offset: 0x000063BE
		public bool enableOverlapRecovery
		{
			get
			{
				return CharacterController.get_enableOverlapRecoveryDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterController.set_enableOverlapRecoveryDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000081D4 File Offset: 0x000063D4
		public bool SimpleMove_Injected(ref Vector3 speed)
		{
			return CharacterController.SimpleMove_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref speed);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x000081EA File Offset: 0x000063EA
		public void get_velocity_Injected(out Vector3 ret)
		{
			CharacterController.get_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00008200 File Offset: 0x00006400
		public void get_center_Injected(out Vector3 ret)
		{
			CharacterController.get_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00008216 File Offset: 0x00006416
		public void set_center_Injected(ref Vector3 value)
		{
			CharacterController.set_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_Move_Public_CollisionFlags_Vector3_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_Move_Injected_Private_CollisionFlags_byref_Vector3_0;

		// Token: 0x04000106 RID: 262
		private static readonly CharacterController.get_isGroundedDelegate get_isGroundedDelegateField;

		// Token: 0x04000107 RID: 263
		private static readonly CharacterController.get_collisionFlagsDelegate get_collisionFlagsDelegateField;

		// Token: 0x04000108 RID: 264
		private static readonly CharacterController.get_radiusDelegate get_radiusDelegateField;

		// Token: 0x04000109 RID: 265
		private static readonly CharacterController.set_radiusDelegate set_radiusDelegateField;

		// Token: 0x0400010A RID: 266
		private static readonly CharacterController.get_heightDelegate get_heightDelegateField;

		// Token: 0x0400010B RID: 267
		private static readonly CharacterController.set_heightDelegate set_heightDelegateField;

		// Token: 0x0400010C RID: 268
		private static readonly CharacterController.get_slopeLimitDelegate get_slopeLimitDelegateField;

		// Token: 0x0400010D RID: 269
		private static readonly CharacterController.set_slopeLimitDelegate set_slopeLimitDelegateField;

		// Token: 0x0400010E RID: 270
		private static readonly CharacterController.get_stepOffsetDelegate get_stepOffsetDelegateField;

		// Token: 0x0400010F RID: 271
		private static readonly CharacterController.set_stepOffsetDelegate set_stepOffsetDelegateField;

		// Token: 0x04000110 RID: 272
		private static readonly CharacterController.get_skinWidthDelegate get_skinWidthDelegateField;

		// Token: 0x04000111 RID: 273
		private static readonly CharacterController.set_skinWidthDelegate set_skinWidthDelegateField;

		// Token: 0x04000112 RID: 274
		private static readonly CharacterController.get_minMoveDistanceDelegate get_minMoveDistanceDelegateField;

		// Token: 0x04000113 RID: 275
		private static readonly CharacterController.set_minMoveDistanceDelegate set_minMoveDistanceDelegateField;

		// Token: 0x04000114 RID: 276
		private static readonly CharacterController.get_detectCollisionsDelegate get_detectCollisionsDelegateField;

		// Token: 0x04000115 RID: 277
		private static readonly CharacterController.set_detectCollisionsDelegate set_detectCollisionsDelegateField;

		// Token: 0x04000116 RID: 278
		private static readonly CharacterController.get_enableOverlapRecoveryDelegate get_enableOverlapRecoveryDelegateField;

		// Token: 0x04000117 RID: 279
		private static readonly CharacterController.set_enableOverlapRecoveryDelegate set_enableOverlapRecoveryDelegateField;

		// Token: 0x04000118 RID: 280
		private static readonly CharacterController.SimpleMove_InjectedDelegate SimpleMove_InjectedDelegateField;

		// Token: 0x04000119 RID: 281
		private static readonly CharacterController.get_velocity_InjectedDelegate get_velocity_InjectedDelegateField;

		// Token: 0x0400011A RID: 282
		private static readonly CharacterController.get_center_InjectedDelegate get_center_InjectedDelegateField;

		// Token: 0x0400011B RID: 283
		private static readonly CharacterController.set_center_InjectedDelegate set_center_InjectedDelegateField;

		// Token: 0x0200008E RID: 142
		// (Invoke) Token: 0x0600031C RID: 796
		private delegate bool get_isGroundedDelegate(IntPtr @this);

		// Token: 0x0200008F RID: 143
		// (Invoke) Token: 0x0600031E RID: 798
		private delegate CollisionFlags get_collisionFlagsDelegate(IntPtr @this);

		// Token: 0x02000090 RID: 144
		// (Invoke) Token: 0x06000320 RID: 800
		private delegate float get_radiusDelegate(IntPtr @this);

		// Token: 0x02000091 RID: 145
		// (Invoke) Token: 0x06000322 RID: 802
		private delegate void set_radiusDelegate(IntPtr @this, float value);

		// Token: 0x02000092 RID: 146
		// (Invoke) Token: 0x06000324 RID: 804
		private delegate float get_heightDelegate(IntPtr @this);

		// Token: 0x02000093 RID: 147
		// (Invoke) Token: 0x06000326 RID: 806
		private delegate void set_heightDelegate(IntPtr @this, float value);

		// Token: 0x02000094 RID: 148
		// (Invoke) Token: 0x06000328 RID: 808
		private delegate float get_slopeLimitDelegate(IntPtr @this);

		// Token: 0x02000095 RID: 149
		// (Invoke) Token: 0x0600032A RID: 810
		private delegate void set_slopeLimitDelegate(IntPtr @this, float value);

		// Token: 0x02000096 RID: 150
		// (Invoke) Token: 0x0600032C RID: 812
		private delegate float get_stepOffsetDelegate(IntPtr @this);

		// Token: 0x02000097 RID: 151
		// (Invoke) Token: 0x0600032E RID: 814
		private delegate void set_stepOffsetDelegate(IntPtr @this, float value);

		// Token: 0x02000098 RID: 152
		// (Invoke) Token: 0x06000330 RID: 816
		private delegate float get_skinWidthDelegate(IntPtr @this);

		// Token: 0x02000099 RID: 153
		// (Invoke) Token: 0x06000332 RID: 818
		private delegate void set_skinWidthDelegate(IntPtr @this, float value);

		// Token: 0x0200009A RID: 154
		// (Invoke) Token: 0x06000334 RID: 820
		private delegate float get_minMoveDistanceDelegate(IntPtr @this);

		// Token: 0x0200009B RID: 155
		// (Invoke) Token: 0x06000336 RID: 822
		private delegate void set_minMoveDistanceDelegate(IntPtr @this, float value);

		// Token: 0x0200009C RID: 156
		// (Invoke) Token: 0x06000338 RID: 824
		private delegate bool get_detectCollisionsDelegate(IntPtr @this);

		// Token: 0x0200009D RID: 157
		// (Invoke) Token: 0x0600033A RID: 826
		private delegate void set_detectCollisionsDelegate(IntPtr @this, bool value);

		// Token: 0x0200009E RID: 158
		// (Invoke) Token: 0x0600033C RID: 828
		private delegate bool get_enableOverlapRecoveryDelegate(IntPtr @this);

		// Token: 0x0200009F RID: 159
		// (Invoke) Token: 0x0600033E RID: 830
		private delegate void set_enableOverlapRecoveryDelegate(IntPtr @this, bool value);

		// Token: 0x020000A0 RID: 160
		// (Invoke) Token: 0x06000340 RID: 832
		private delegate bool SimpleMove_InjectedDelegate(IntPtr @this, IntPtr speed);

		// Token: 0x020000A1 RID: 161
		// (Invoke) Token: 0x06000342 RID: 834
		private delegate void get_velocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A2 RID: 162
		// (Invoke) Token: 0x06000344 RID: 836
		private delegate void get_center_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A3 RID: 163
		// (Invoke) Token: 0x06000346 RID: 838
		private delegate void set_center_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
