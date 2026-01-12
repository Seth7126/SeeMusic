using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x0200027A RID: 634
	public sealed class PositionConstraint : Behaviour
	{
		// Token: 0x06000A62 RID: 2658 RVA: 0x0001173A File Offset: 0x0000F93A
		public static void Internal_Create(PositionConstraint self)
		{
			PositionConstraint.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0001183E File Offset: 0x0000FA3E
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x00011850 File Offset: 0x0000FA50
		public float weight
		{
			get
			{
				return PositionConstraint.get_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PositionConstraint.set_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00011868 File Offset: 0x0000FA68
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x0001187E File Offset: 0x0000FA7E
		public Vector3 translationAtRest
		{
			get
			{
				Vector3 vector;
				this.get_translationAtRest_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_translationAtRest_Injected(ref value);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00011888 File Offset: 0x0000FA88
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0001189E File Offset: 0x0000FA9E
		public Vector3 translationOffset
		{
			get
			{
				Vector3 vector;
				this.get_translationOffset_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_translationOffset_Injected(ref value);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x000118A8 File Offset: 0x0000FAA8
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x000118BA File Offset: 0x0000FABA
		public Axis translationAxis
		{
			get
			{
				return PositionConstraint.get_translationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PositionConstraint.set_translationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x000118D0 File Offset: 0x0000FAD0
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x000118E2 File Offset: 0x0000FAE2
		public bool constraintActive
		{
			get
			{
				return PositionConstraint.get_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PositionConstraint.set_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x000118F8 File Offset: 0x0000FAF8
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x0001190A File Offset: 0x0000FB0A
		public bool locked
		{
			get
			{
				return PositionConstraint.get_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PositionConstraint.set_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00011920 File Offset: 0x0000FB20
		public int sourceCount
		{
			get
			{
				return PositionConstraint.GetSourceCountInternal(this);
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00011938 File Offset: 0x0000FB38
		public static int GetSourceCountInternal(PositionConstraint self)
		{
			return PositionConstraint.GetSourceCountInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0001194D File Offset: 0x0000FB4D
		public void RemoveSource(int index)
		{
			this.ValidateSourceIndex(index);
			this.RemoveSourceInternal(index);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00011960 File Offset: 0x0000FB60
		public void RemoveSourceInternal(int index)
		{
			PositionConstraint.RemoveSourceInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00011978 File Offset: 0x0000FB78
		public void ValidateSourceIndex(int index)
		{
			bool flag = this.sourceCount == 0;
			if (flag)
			{
				throw new InvalidOperationException("The PositionConstraint component has no sources.");
			}
			bool flag2 = index < 0 || index >= this.sourceCount;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Constraint source index {0} is out of bounds (0-{1}).", index, this.sourceCount));
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x000119DD File Offset: 0x0000FBDD
		public void get_translationAtRest_Injected(out Vector3 ret)
		{
			PositionConstraint.get_translationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000119F3 File Offset: 0x0000FBF3
		public void set_translationAtRest_Injected(ref Vector3 value)
		{
			PositionConstraint.set_translationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00011A09 File Offset: 0x0000FC09
		public void get_translationOffset_Injected(out Vector3 ret)
		{
			PositionConstraint.get_translationOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00011A1F File Offset: 0x0000FC1F
		public void set_translationOffset_Injected(ref Vector3 value)
		{
			PositionConstraint.set_translationOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000441 RID: 1089
		private static readonly PositionConstraint.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<PositionConstraint.Internal_CreateDelegate>("UnityEngine.Animations.PositionConstraint::Internal_Create");

		// Token: 0x04000442 RID: 1090
		private static readonly PositionConstraint.get_weightDelegate get_weightDelegateField = IL2CPP.ResolveICall<PositionConstraint.get_weightDelegate>("UnityEngine.Animations.PositionConstraint::get_weight");

		// Token: 0x04000443 RID: 1091
		private static readonly PositionConstraint.set_weightDelegate set_weightDelegateField = IL2CPP.ResolveICall<PositionConstraint.set_weightDelegate>("UnityEngine.Animations.PositionConstraint::set_weight");

		// Token: 0x04000444 RID: 1092
		private static readonly PositionConstraint.get_translationAxisDelegate get_translationAxisDelegateField = IL2CPP.ResolveICall<PositionConstraint.get_translationAxisDelegate>("UnityEngine.Animations.PositionConstraint::get_translationAxis");

		// Token: 0x04000445 RID: 1093
		private static readonly PositionConstraint.set_translationAxisDelegate set_translationAxisDelegateField = IL2CPP.ResolveICall<PositionConstraint.set_translationAxisDelegate>("UnityEngine.Animations.PositionConstraint::set_translationAxis");

		// Token: 0x04000446 RID: 1094
		private static readonly PositionConstraint.get_constraintActiveDelegate get_constraintActiveDelegateField = IL2CPP.ResolveICall<PositionConstraint.get_constraintActiveDelegate>("UnityEngine.Animations.PositionConstraint::get_constraintActive");

		// Token: 0x04000447 RID: 1095
		private static readonly PositionConstraint.set_constraintActiveDelegate set_constraintActiveDelegateField = IL2CPP.ResolveICall<PositionConstraint.set_constraintActiveDelegate>("UnityEngine.Animations.PositionConstraint::set_constraintActive");

		// Token: 0x04000448 RID: 1096
		private static readonly PositionConstraint.get_lockedDelegate get_lockedDelegateField = IL2CPP.ResolveICall<PositionConstraint.get_lockedDelegate>("UnityEngine.Animations.PositionConstraint::get_locked");

		// Token: 0x04000449 RID: 1097
		private static readonly PositionConstraint.set_lockedDelegate set_lockedDelegateField = IL2CPP.ResolveICall<PositionConstraint.set_lockedDelegate>("UnityEngine.Animations.PositionConstraint::set_locked");

		// Token: 0x0400044A RID: 1098
		private static readonly PositionConstraint.GetSourceCountInternalDelegate GetSourceCountInternalDelegateField = IL2CPP.ResolveICall<PositionConstraint.GetSourceCountInternalDelegate>("UnityEngine.Animations.PositionConstraint::GetSourceCountInternal");

		// Token: 0x0400044B RID: 1099
		private static readonly PositionConstraint.RemoveSourceInternalDelegate RemoveSourceInternalDelegateField = IL2CPP.ResolveICall<PositionConstraint.RemoveSourceInternalDelegate>("UnityEngine.Animations.PositionConstraint::RemoveSourceInternal");

		// Token: 0x0400044C RID: 1100
		private static readonly PositionConstraint.get_translationAtRest_InjectedDelegate get_translationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<PositionConstraint.get_translationAtRest_InjectedDelegate>("UnityEngine.Animations.PositionConstraint::get_translationAtRest_Injected");

		// Token: 0x0400044D RID: 1101
		private static readonly PositionConstraint.set_translationAtRest_InjectedDelegate set_translationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<PositionConstraint.set_translationAtRest_InjectedDelegate>("UnityEngine.Animations.PositionConstraint::set_translationAtRest_Injected");

		// Token: 0x0400044E RID: 1102
		private static readonly PositionConstraint.get_translationOffset_InjectedDelegate get_translationOffset_InjectedDelegateField = IL2CPP.ResolveICall<PositionConstraint.get_translationOffset_InjectedDelegate>("UnityEngine.Animations.PositionConstraint::get_translationOffset_Injected");

		// Token: 0x0400044F RID: 1103
		private static readonly PositionConstraint.set_translationOffset_InjectedDelegate set_translationOffset_InjectedDelegateField = IL2CPP.ResolveICall<PositionConstraint.set_translationOffset_InjectedDelegate>("UnityEngine.Animations.PositionConstraint::set_translationOffset_Injected");

		// Token: 0x0200027B RID: 635
		// (Invoke) Token: 0x06000A7A RID: 2682
		private delegate void Internal_CreateDelegate(IntPtr self);

		// Token: 0x0200027C RID: 636
		// (Invoke) Token: 0x06000A7C RID: 2684
		private delegate float get_weightDelegate(IntPtr @this);

		// Token: 0x0200027D RID: 637
		// (Invoke) Token: 0x06000A7E RID: 2686
		private delegate void set_weightDelegate(IntPtr @this, float value);

		// Token: 0x0200027E RID: 638
		// (Invoke) Token: 0x06000A80 RID: 2688
		private delegate Axis get_translationAxisDelegate(IntPtr @this);

		// Token: 0x0200027F RID: 639
		// (Invoke) Token: 0x06000A82 RID: 2690
		private delegate void set_translationAxisDelegate(IntPtr @this, Axis value);

		// Token: 0x02000280 RID: 640
		// (Invoke) Token: 0x06000A84 RID: 2692
		private delegate bool get_constraintActiveDelegate(IntPtr @this);

		// Token: 0x02000281 RID: 641
		// (Invoke) Token: 0x06000A86 RID: 2694
		private delegate void set_constraintActiveDelegate(IntPtr @this, bool value);

		// Token: 0x02000282 RID: 642
		// (Invoke) Token: 0x06000A88 RID: 2696
		private delegate bool get_lockedDelegate(IntPtr @this);

		// Token: 0x02000283 RID: 643
		// (Invoke) Token: 0x06000A8A RID: 2698
		private delegate void set_lockedDelegate(IntPtr @this, bool value);

		// Token: 0x02000284 RID: 644
		// (Invoke) Token: 0x06000A8C RID: 2700
		private delegate int GetSourceCountInternalDelegate(IntPtr self);

		// Token: 0x02000285 RID: 645
		// (Invoke) Token: 0x06000A8E RID: 2702
		private delegate void RemoveSourceInternalDelegate(IntPtr @this, int index);

		// Token: 0x02000286 RID: 646
		// (Invoke) Token: 0x06000A90 RID: 2704
		private delegate void get_translationAtRest_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000287 RID: 647
		// (Invoke) Token: 0x06000A92 RID: 2706
		private delegate void set_translationAtRest_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000288 RID: 648
		// (Invoke) Token: 0x06000A94 RID: 2708
		private delegate void get_translationOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000289 RID: 649
		// (Invoke) Token: 0x06000A96 RID: 2710
		private delegate void set_translationOffset_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
