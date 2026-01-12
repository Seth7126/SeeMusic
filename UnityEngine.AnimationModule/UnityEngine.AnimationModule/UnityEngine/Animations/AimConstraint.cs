using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x0200023E RID: 574
	public sealed class AimConstraint : Behaviour
	{
		// Token: 0x0600099D RID: 2461 RVA: 0x00010C00 File Offset: 0x0000EE00
		public static void Internal_Create(AimConstraint self)
		{
			AimConstraint.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x00010D9C File Offset: 0x0000EF9C
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x00010DAE File Offset: 0x0000EFAE
		public float weight
		{
			get
			{
				return AimConstraint.get_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AimConstraint.set_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00010DC4 File Offset: 0x0000EFC4
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x00010DD6 File Offset: 0x0000EFD6
		public bool constraintActive
		{
			get
			{
				return AimConstraint.get_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AimConstraint.set_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00010DEC File Offset: 0x0000EFEC
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x00010DFE File Offset: 0x0000EFFE
		public bool locked
		{
			get
			{
				return AimConstraint.get_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AimConstraint.set_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00010E14 File Offset: 0x0000F014
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x00010E2A File Offset: 0x0000F02A
		public Vector3 rotationAtRest
		{
			get
			{
				Vector3 vector;
				this.get_rotationAtRest_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_rotationAtRest_Injected(ref value);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x00010E34 File Offset: 0x0000F034
		// (set) Token: 0x060009A8 RID: 2472 RVA: 0x00010E4A File Offset: 0x0000F04A
		public Vector3 rotationOffset
		{
			get
			{
				Vector3 vector;
				this.get_rotationOffset_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_rotationOffset_Injected(ref value);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x00010E54 File Offset: 0x0000F054
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x00010E66 File Offset: 0x0000F066
		public Axis rotationAxis
		{
			get
			{
				return AimConstraint.get_rotationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AimConstraint.set_rotationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00010E7C File Offset: 0x0000F07C
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x00010E92 File Offset: 0x0000F092
		public Vector3 aimVector
		{
			get
			{
				Vector3 vector;
				this.get_aimVector_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_aimVector_Injected(ref value);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00010E9C File Offset: 0x0000F09C
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x00010EB2 File Offset: 0x0000F0B2
		public Vector3 upVector
		{
			get
			{
				Vector3 vector;
				this.get_upVector_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_upVector_Injected(ref value);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x00010EBC File Offset: 0x0000F0BC
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x00010ED2 File Offset: 0x0000F0D2
		public Vector3 worldUpVector
		{
			get
			{
				Vector3 vector;
				this.get_worldUpVector_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_worldUpVector_Injected(ref value);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00010EDC File Offset: 0x0000F0DC
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x00010F11 File Offset: 0x0000F111
		public Transform worldUpObject
		{
			get
			{
				IntPtr intPtr = AimConstraint.get_worldUpObjectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				AimConstraint.set_worldUpObjectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x00010F2C File Offset: 0x0000F12C
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x00010F3E File Offset: 0x0000F13E
		public AimConstraint.WorldUpType worldUpType
		{
			get
			{
				return AimConstraint.get_worldUpTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AimConstraint.set_worldUpTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x00010F54 File Offset: 0x0000F154
		public int sourceCount
		{
			get
			{
				return AimConstraint.GetSourceCountInternal(this);
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00010F6C File Offset: 0x0000F16C
		public static int GetSourceCountInternal(AimConstraint self)
		{
			return AimConstraint.GetSourceCountInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00010F81 File Offset: 0x0000F181
		public void RemoveSource(int index)
		{
			this.ValidateSourceIndex(index);
			this.RemoveSourceInternal(index);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00010F94 File Offset: 0x0000F194
		public void RemoveSourceInternal(int index)
		{
			AimConstraint.RemoveSourceInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00010FAC File Offset: 0x0000F1AC
		public void ValidateSourceIndex(int index)
		{
			bool flag = this.sourceCount == 0;
			if (flag)
			{
				throw new InvalidOperationException("The AimConstraint component has no sources.");
			}
			bool flag2 = index < 0 || index >= this.sourceCount;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Constraint source index {0} is out of bounds (0-{1}).", index, this.sourceCount));
			}
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00011011 File Offset: 0x0000F211
		public void get_rotationAtRest_Injected(out Vector3 ret)
		{
			AimConstraint.get_rotationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00011027 File Offset: 0x0000F227
		public void set_rotationAtRest_Injected(ref Vector3 value)
		{
			AimConstraint.set_rotationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0001103D File Offset: 0x0000F23D
		public void get_rotationOffset_Injected(out Vector3 ret)
		{
			AimConstraint.get_rotationOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00011053 File Offset: 0x0000F253
		public void set_rotationOffset_Injected(ref Vector3 value)
		{
			AimConstraint.set_rotationOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00011069 File Offset: 0x0000F269
		public void get_aimVector_Injected(out Vector3 ret)
		{
			AimConstraint.get_aimVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0001107F File Offset: 0x0000F27F
		public void set_aimVector_Injected(ref Vector3 value)
		{
			AimConstraint.set_aimVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00011095 File Offset: 0x0000F295
		public void get_upVector_Injected(out Vector3 ret)
		{
			AimConstraint.get_upVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x000110AB File Offset: 0x0000F2AB
		public void set_upVector_Injected(ref Vector3 value)
		{
			AimConstraint.set_upVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000110C1 File Offset: 0x0000F2C1
		public void get_worldUpVector_Injected(out Vector3 ret)
		{
			AimConstraint.get_worldUpVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000110D7 File Offset: 0x0000F2D7
		public void set_worldUpVector_Injected(ref Vector3 value)
		{
			AimConstraint.set_worldUpVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x040003FF RID: 1023
		private static readonly AimConstraint.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<AimConstraint.Internal_CreateDelegate>("UnityEngine.Animations.AimConstraint::Internal_Create");

		// Token: 0x04000400 RID: 1024
		private static readonly AimConstraint.get_weightDelegate get_weightDelegateField = IL2CPP.ResolveICall<AimConstraint.get_weightDelegate>("UnityEngine.Animations.AimConstraint::get_weight");

		// Token: 0x04000401 RID: 1025
		private static readonly AimConstraint.set_weightDelegate set_weightDelegateField = IL2CPP.ResolveICall<AimConstraint.set_weightDelegate>("UnityEngine.Animations.AimConstraint::set_weight");

		// Token: 0x04000402 RID: 1026
		private static readonly AimConstraint.get_constraintActiveDelegate get_constraintActiveDelegateField = IL2CPP.ResolveICall<AimConstraint.get_constraintActiveDelegate>("UnityEngine.Animations.AimConstraint::get_constraintActive");

		// Token: 0x04000403 RID: 1027
		private static readonly AimConstraint.set_constraintActiveDelegate set_constraintActiveDelegateField = IL2CPP.ResolveICall<AimConstraint.set_constraintActiveDelegate>("UnityEngine.Animations.AimConstraint::set_constraintActive");

		// Token: 0x04000404 RID: 1028
		private static readonly AimConstraint.get_lockedDelegate get_lockedDelegateField = IL2CPP.ResolveICall<AimConstraint.get_lockedDelegate>("UnityEngine.Animations.AimConstraint::get_locked");

		// Token: 0x04000405 RID: 1029
		private static readonly AimConstraint.set_lockedDelegate set_lockedDelegateField = IL2CPP.ResolveICall<AimConstraint.set_lockedDelegate>("UnityEngine.Animations.AimConstraint::set_locked");

		// Token: 0x04000406 RID: 1030
		private static readonly AimConstraint.get_rotationAxisDelegate get_rotationAxisDelegateField = IL2CPP.ResolveICall<AimConstraint.get_rotationAxisDelegate>("UnityEngine.Animations.AimConstraint::get_rotationAxis");

		// Token: 0x04000407 RID: 1031
		private static readonly AimConstraint.set_rotationAxisDelegate set_rotationAxisDelegateField = IL2CPP.ResolveICall<AimConstraint.set_rotationAxisDelegate>("UnityEngine.Animations.AimConstraint::set_rotationAxis");

		// Token: 0x04000408 RID: 1032
		private static readonly AimConstraint.get_worldUpObjectDelegate get_worldUpObjectDelegateField = IL2CPP.ResolveICall<AimConstraint.get_worldUpObjectDelegate>("UnityEngine.Animations.AimConstraint::get_worldUpObject");

		// Token: 0x04000409 RID: 1033
		private static readonly AimConstraint.set_worldUpObjectDelegate set_worldUpObjectDelegateField = IL2CPP.ResolveICall<AimConstraint.set_worldUpObjectDelegate>("UnityEngine.Animations.AimConstraint::set_worldUpObject");

		// Token: 0x0400040A RID: 1034
		private static readonly AimConstraint.get_worldUpTypeDelegate get_worldUpTypeDelegateField = IL2CPP.ResolveICall<AimConstraint.get_worldUpTypeDelegate>("UnityEngine.Animations.AimConstraint::get_worldUpType");

		// Token: 0x0400040B RID: 1035
		private static readonly AimConstraint.set_worldUpTypeDelegate set_worldUpTypeDelegateField = IL2CPP.ResolveICall<AimConstraint.set_worldUpTypeDelegate>("UnityEngine.Animations.AimConstraint::set_worldUpType");

		// Token: 0x0400040C RID: 1036
		private static readonly AimConstraint.GetSourceCountInternalDelegate GetSourceCountInternalDelegateField = IL2CPP.ResolveICall<AimConstraint.GetSourceCountInternalDelegate>("UnityEngine.Animations.AimConstraint::GetSourceCountInternal");

		// Token: 0x0400040D RID: 1037
		private static readonly AimConstraint.RemoveSourceInternalDelegate RemoveSourceInternalDelegateField = IL2CPP.ResolveICall<AimConstraint.RemoveSourceInternalDelegate>("UnityEngine.Animations.AimConstraint::RemoveSourceInternal");

		// Token: 0x0400040E RID: 1038
		private static readonly AimConstraint.get_rotationAtRest_InjectedDelegate get_rotationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.get_rotationAtRest_InjectedDelegate>("UnityEngine.Animations.AimConstraint::get_rotationAtRest_Injected");

		// Token: 0x0400040F RID: 1039
		private static readonly AimConstraint.set_rotationAtRest_InjectedDelegate set_rotationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.set_rotationAtRest_InjectedDelegate>("UnityEngine.Animations.AimConstraint::set_rotationAtRest_Injected");

		// Token: 0x04000410 RID: 1040
		private static readonly AimConstraint.get_rotationOffset_InjectedDelegate get_rotationOffset_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.get_rotationOffset_InjectedDelegate>("UnityEngine.Animations.AimConstraint::get_rotationOffset_Injected");

		// Token: 0x04000411 RID: 1041
		private static readonly AimConstraint.set_rotationOffset_InjectedDelegate set_rotationOffset_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.set_rotationOffset_InjectedDelegate>("UnityEngine.Animations.AimConstraint::set_rotationOffset_Injected");

		// Token: 0x04000412 RID: 1042
		private static readonly AimConstraint.get_aimVector_InjectedDelegate get_aimVector_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.get_aimVector_InjectedDelegate>("UnityEngine.Animations.AimConstraint::get_aimVector_Injected");

		// Token: 0x04000413 RID: 1043
		private static readonly AimConstraint.set_aimVector_InjectedDelegate set_aimVector_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.set_aimVector_InjectedDelegate>("UnityEngine.Animations.AimConstraint::set_aimVector_Injected");

		// Token: 0x04000414 RID: 1044
		private static readonly AimConstraint.get_upVector_InjectedDelegate get_upVector_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.get_upVector_InjectedDelegate>("UnityEngine.Animations.AimConstraint::get_upVector_Injected");

		// Token: 0x04000415 RID: 1045
		private static readonly AimConstraint.set_upVector_InjectedDelegate set_upVector_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.set_upVector_InjectedDelegate>("UnityEngine.Animations.AimConstraint::set_upVector_Injected");

		// Token: 0x04000416 RID: 1046
		private static readonly AimConstraint.get_worldUpVector_InjectedDelegate get_worldUpVector_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.get_worldUpVector_InjectedDelegate>("UnityEngine.Animations.AimConstraint::get_worldUpVector_Injected");

		// Token: 0x04000417 RID: 1047
		private static readonly AimConstraint.set_worldUpVector_InjectedDelegate set_worldUpVector_InjectedDelegateField = IL2CPP.ResolveICall<AimConstraint.set_worldUpVector_InjectedDelegate>("UnityEngine.Animations.AimConstraint::set_worldUpVector_Injected");

		// Token: 0x0200023F RID: 575
		public enum WorldUpType
		{
			// Token: 0x04000419 RID: 1049
			SceneUp,
			// Token: 0x0400041A RID: 1050
			ObjectUp,
			// Token: 0x0400041B RID: 1051
			ObjectRotationUp,
			// Token: 0x0400041C RID: 1052
			Vector,
			// Token: 0x0400041D RID: 1053
			None
		}

		// Token: 0x02000240 RID: 576
		// (Invoke) Token: 0x060009C5 RID: 2501
		private delegate void Internal_CreateDelegate(IntPtr self);

		// Token: 0x02000241 RID: 577
		// (Invoke) Token: 0x060009C7 RID: 2503
		private delegate float get_weightDelegate(IntPtr @this);

		// Token: 0x02000242 RID: 578
		// (Invoke) Token: 0x060009C9 RID: 2505
		private delegate void set_weightDelegate(IntPtr @this, float value);

		// Token: 0x02000243 RID: 579
		// (Invoke) Token: 0x060009CB RID: 2507
		private delegate bool get_constraintActiveDelegate(IntPtr @this);

		// Token: 0x02000244 RID: 580
		// (Invoke) Token: 0x060009CD RID: 2509
		private delegate void set_constraintActiveDelegate(IntPtr @this, bool value);

		// Token: 0x02000245 RID: 581
		// (Invoke) Token: 0x060009CF RID: 2511
		private delegate bool get_lockedDelegate(IntPtr @this);

		// Token: 0x02000246 RID: 582
		// (Invoke) Token: 0x060009D1 RID: 2513
		private delegate void set_lockedDelegate(IntPtr @this, bool value);

		// Token: 0x02000247 RID: 583
		// (Invoke) Token: 0x060009D3 RID: 2515
		private delegate Axis get_rotationAxisDelegate(IntPtr @this);

		// Token: 0x02000248 RID: 584
		// (Invoke) Token: 0x060009D5 RID: 2517
		private delegate void set_rotationAxisDelegate(IntPtr @this, Axis value);

		// Token: 0x02000249 RID: 585
		// (Invoke) Token: 0x060009D7 RID: 2519
		private delegate IntPtr get_worldUpObjectDelegate(IntPtr @this);

		// Token: 0x0200024A RID: 586
		// (Invoke) Token: 0x060009D9 RID: 2521
		private delegate void set_worldUpObjectDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200024B RID: 587
		// (Invoke) Token: 0x060009DB RID: 2523
		private delegate AimConstraint.WorldUpType get_worldUpTypeDelegate(IntPtr @this);

		// Token: 0x0200024C RID: 588
		// (Invoke) Token: 0x060009DD RID: 2525
		private delegate void set_worldUpTypeDelegate(IntPtr @this, AimConstraint.WorldUpType value);

		// Token: 0x0200024D RID: 589
		// (Invoke) Token: 0x060009DF RID: 2527
		private delegate int GetSourceCountInternalDelegate(IntPtr self);

		// Token: 0x0200024E RID: 590
		// (Invoke) Token: 0x060009E1 RID: 2529
		private delegate void RemoveSourceInternalDelegate(IntPtr @this, int index);

		// Token: 0x0200024F RID: 591
		// (Invoke) Token: 0x060009E3 RID: 2531
		private delegate void get_rotationAtRest_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000250 RID: 592
		// (Invoke) Token: 0x060009E5 RID: 2533
		private delegate void set_rotationAtRest_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000251 RID: 593
		// (Invoke) Token: 0x060009E7 RID: 2535
		private delegate void get_rotationOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000252 RID: 594
		// (Invoke) Token: 0x060009E9 RID: 2537
		private delegate void set_rotationOffset_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000253 RID: 595
		// (Invoke) Token: 0x060009EB RID: 2539
		private delegate void get_aimVector_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000254 RID: 596
		// (Invoke) Token: 0x060009ED RID: 2541
		private delegate void set_aimVector_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000255 RID: 597
		// (Invoke) Token: 0x060009EF RID: 2543
		private delegate void get_upVector_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000256 RID: 598
		// (Invoke) Token: 0x060009F1 RID: 2545
		private delegate void set_upVector_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000257 RID: 599
		// (Invoke) Token: 0x060009F3 RID: 2547
		private delegate void get_worldUpVector_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000258 RID: 600
		// (Invoke) Token: 0x060009F5 RID: 2549
		private delegate void set_worldUpVector_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
