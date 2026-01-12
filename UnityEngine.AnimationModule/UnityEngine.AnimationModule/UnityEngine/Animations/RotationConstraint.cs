using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x0200028A RID: 650
	public sealed class RotationConstraint : Behaviour
	{
		// Token: 0x06000A97 RID: 2711 RVA: 0x00011A35 File Offset: 0x0000FC35
		public static void Internal_Create(RotationConstraint self)
		{
			RotationConstraint.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x00011B3A File Offset: 0x0000FD3A
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x00011B4C File Offset: 0x0000FD4C
		public float weight
		{
			get
			{
				return RotationConstraint.get_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RotationConstraint.set_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00011B64 File Offset: 0x0000FD64
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x00011B7A File Offset: 0x0000FD7A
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

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x00011B84 File Offset: 0x0000FD84
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00011B9A File Offset: 0x0000FD9A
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

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00011BA4 File Offset: 0x0000FDA4
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00011BB6 File Offset: 0x0000FDB6
		public Axis rotationAxis
		{
			get
			{
				return RotationConstraint.get_rotationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RotationConstraint.set_rotationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00011BCC File Offset: 0x0000FDCC
		// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x00011BDE File Offset: 0x0000FDDE
		public bool constraintActive
		{
			get
			{
				return RotationConstraint.get_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RotationConstraint.set_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x00011BF4 File Offset: 0x0000FDF4
		// (set) Token: 0x06000AA4 RID: 2724 RVA: 0x00011C06 File Offset: 0x0000FE06
		public bool locked
		{
			get
			{
				return RotationConstraint.get_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RotationConstraint.set_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x00011C1C File Offset: 0x0000FE1C
		public int sourceCount
		{
			get
			{
				return RotationConstraint.GetSourceCountInternal(this);
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00011C34 File Offset: 0x0000FE34
		public static int GetSourceCountInternal(RotationConstraint self)
		{
			return RotationConstraint.GetSourceCountInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00011C49 File Offset: 0x0000FE49
		public void RemoveSource(int index)
		{
			this.ValidateSourceIndex(index);
			this.RemoveSourceInternal(index);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00011C5C File Offset: 0x0000FE5C
		public void RemoveSourceInternal(int index)
		{
			RotationConstraint.RemoveSourceInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00011C74 File Offset: 0x0000FE74
		public void ValidateSourceIndex(int index)
		{
			bool flag = this.sourceCount == 0;
			if (flag)
			{
				throw new InvalidOperationException("The RotationConstraint component has no sources.");
			}
			bool flag2 = index < 0 || index >= this.sourceCount;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Constraint source index {0} is out of bounds (0-{1}).", index, this.sourceCount));
			}
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00011CD9 File Offset: 0x0000FED9
		public void get_rotationAtRest_Injected(out Vector3 ret)
		{
			RotationConstraint.get_rotationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00011CEF File Offset: 0x0000FEEF
		public void set_rotationAtRest_Injected(ref Vector3 value)
		{
			RotationConstraint.set_rotationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00011D05 File Offset: 0x0000FF05
		public void get_rotationOffset_Injected(out Vector3 ret)
		{
			RotationConstraint.get_rotationOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00011D1B File Offset: 0x0000FF1B
		public void set_rotationOffset_Injected(ref Vector3 value)
		{
			RotationConstraint.set_rotationOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000450 RID: 1104
		private static readonly RotationConstraint.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<RotationConstraint.Internal_CreateDelegate>("UnityEngine.Animations.RotationConstraint::Internal_Create");

		// Token: 0x04000451 RID: 1105
		private static readonly RotationConstraint.get_weightDelegate get_weightDelegateField = IL2CPP.ResolveICall<RotationConstraint.get_weightDelegate>("UnityEngine.Animations.RotationConstraint::get_weight");

		// Token: 0x04000452 RID: 1106
		private static readonly RotationConstraint.set_weightDelegate set_weightDelegateField = IL2CPP.ResolveICall<RotationConstraint.set_weightDelegate>("UnityEngine.Animations.RotationConstraint::set_weight");

		// Token: 0x04000453 RID: 1107
		private static readonly RotationConstraint.get_rotationAxisDelegate get_rotationAxisDelegateField = IL2CPP.ResolveICall<RotationConstraint.get_rotationAxisDelegate>("UnityEngine.Animations.RotationConstraint::get_rotationAxis");

		// Token: 0x04000454 RID: 1108
		private static readonly RotationConstraint.set_rotationAxisDelegate set_rotationAxisDelegateField = IL2CPP.ResolveICall<RotationConstraint.set_rotationAxisDelegate>("UnityEngine.Animations.RotationConstraint::set_rotationAxis");

		// Token: 0x04000455 RID: 1109
		private static readonly RotationConstraint.get_constraintActiveDelegate get_constraintActiveDelegateField = IL2CPP.ResolveICall<RotationConstraint.get_constraintActiveDelegate>("UnityEngine.Animations.RotationConstraint::get_constraintActive");

		// Token: 0x04000456 RID: 1110
		private static readonly RotationConstraint.set_constraintActiveDelegate set_constraintActiveDelegateField = IL2CPP.ResolveICall<RotationConstraint.set_constraintActiveDelegate>("UnityEngine.Animations.RotationConstraint::set_constraintActive");

		// Token: 0x04000457 RID: 1111
		private static readonly RotationConstraint.get_lockedDelegate get_lockedDelegateField = IL2CPP.ResolveICall<RotationConstraint.get_lockedDelegate>("UnityEngine.Animations.RotationConstraint::get_locked");

		// Token: 0x04000458 RID: 1112
		private static readonly RotationConstraint.set_lockedDelegate set_lockedDelegateField = IL2CPP.ResolveICall<RotationConstraint.set_lockedDelegate>("UnityEngine.Animations.RotationConstraint::set_locked");

		// Token: 0x04000459 RID: 1113
		private static readonly RotationConstraint.GetSourceCountInternalDelegate GetSourceCountInternalDelegateField = IL2CPP.ResolveICall<RotationConstraint.GetSourceCountInternalDelegate>("UnityEngine.Animations.RotationConstraint::GetSourceCountInternal");

		// Token: 0x0400045A RID: 1114
		private static readonly RotationConstraint.RemoveSourceInternalDelegate RemoveSourceInternalDelegateField = IL2CPP.ResolveICall<RotationConstraint.RemoveSourceInternalDelegate>("UnityEngine.Animations.RotationConstraint::RemoveSourceInternal");

		// Token: 0x0400045B RID: 1115
		private static readonly RotationConstraint.get_rotationAtRest_InjectedDelegate get_rotationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<RotationConstraint.get_rotationAtRest_InjectedDelegate>("UnityEngine.Animations.RotationConstraint::get_rotationAtRest_Injected");

		// Token: 0x0400045C RID: 1116
		private static readonly RotationConstraint.set_rotationAtRest_InjectedDelegate set_rotationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<RotationConstraint.set_rotationAtRest_InjectedDelegate>("UnityEngine.Animations.RotationConstraint::set_rotationAtRest_Injected");

		// Token: 0x0400045D RID: 1117
		private static readonly RotationConstraint.get_rotationOffset_InjectedDelegate get_rotationOffset_InjectedDelegateField = IL2CPP.ResolveICall<RotationConstraint.get_rotationOffset_InjectedDelegate>("UnityEngine.Animations.RotationConstraint::get_rotationOffset_Injected");

		// Token: 0x0400045E RID: 1118
		private static readonly RotationConstraint.set_rotationOffset_InjectedDelegate set_rotationOffset_InjectedDelegateField = IL2CPP.ResolveICall<RotationConstraint.set_rotationOffset_InjectedDelegate>("UnityEngine.Animations.RotationConstraint::set_rotationOffset_Injected");

		// Token: 0x0200028B RID: 651
		// (Invoke) Token: 0x06000AAF RID: 2735
		private delegate void Internal_CreateDelegate(IntPtr self);

		// Token: 0x0200028C RID: 652
		// (Invoke) Token: 0x06000AB1 RID: 2737
		private delegate float get_weightDelegate(IntPtr @this);

		// Token: 0x0200028D RID: 653
		// (Invoke) Token: 0x06000AB3 RID: 2739
		private delegate void set_weightDelegate(IntPtr @this, float value);

		// Token: 0x0200028E RID: 654
		// (Invoke) Token: 0x06000AB5 RID: 2741
		private delegate Axis get_rotationAxisDelegate(IntPtr @this);

		// Token: 0x0200028F RID: 655
		// (Invoke) Token: 0x06000AB7 RID: 2743
		private delegate void set_rotationAxisDelegate(IntPtr @this, Axis value);

		// Token: 0x02000290 RID: 656
		// (Invoke) Token: 0x06000AB9 RID: 2745
		private delegate bool get_constraintActiveDelegate(IntPtr @this);

		// Token: 0x02000291 RID: 657
		// (Invoke) Token: 0x06000ABB RID: 2747
		private delegate void set_constraintActiveDelegate(IntPtr @this, bool value);

		// Token: 0x02000292 RID: 658
		// (Invoke) Token: 0x06000ABD RID: 2749
		private delegate bool get_lockedDelegate(IntPtr @this);

		// Token: 0x02000293 RID: 659
		// (Invoke) Token: 0x06000ABF RID: 2751
		private delegate void set_lockedDelegate(IntPtr @this, bool value);

		// Token: 0x02000294 RID: 660
		// (Invoke) Token: 0x06000AC1 RID: 2753
		private delegate int GetSourceCountInternalDelegate(IntPtr self);

		// Token: 0x02000295 RID: 661
		// (Invoke) Token: 0x06000AC3 RID: 2755
		private delegate void RemoveSourceInternalDelegate(IntPtr @this, int index);

		// Token: 0x02000296 RID: 662
		// (Invoke) Token: 0x06000AC5 RID: 2757
		private delegate void get_rotationAtRest_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000297 RID: 663
		// (Invoke) Token: 0x06000AC7 RID: 2759
		private delegate void set_rotationAtRest_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000298 RID: 664
		// (Invoke) Token: 0x06000AC9 RID: 2761
		private delegate void get_rotationOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000299 RID: 665
		// (Invoke) Token: 0x06000ACB RID: 2763
		private delegate void set_rotationOffset_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
