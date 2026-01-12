using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x0200029A RID: 666
	public sealed class ScaleConstraint : Behaviour
	{
		// Token: 0x06000ACC RID: 2764 RVA: 0x00011D31 File Offset: 0x0000FF31
		public static void Internal_Create(ScaleConstraint self)
		{
			ScaleConstraint.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00011E36 File Offset: 0x00010036
		// (set) Token: 0x06000ACF RID: 2767 RVA: 0x00011E48 File Offset: 0x00010048
		public float weight
		{
			get
			{
				return ScaleConstraint.get_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ScaleConstraint.set_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00011E60 File Offset: 0x00010060
		// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x00011E76 File Offset: 0x00010076
		public Vector3 scaleAtRest
		{
			get
			{
				Vector3 vector;
				this.get_scaleAtRest_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_scaleAtRest_Injected(ref value);
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00011E80 File Offset: 0x00010080
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x00011E96 File Offset: 0x00010096
		public Vector3 scaleOffset
		{
			get
			{
				Vector3 vector;
				this.get_scaleOffset_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_scaleOffset_Injected(ref value);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00011EA0 File Offset: 0x000100A0
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x00011EB2 File Offset: 0x000100B2
		public Axis scalingAxis
		{
			get
			{
				return ScaleConstraint.get_scalingAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ScaleConstraint.set_scalingAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x00011EC8 File Offset: 0x000100C8
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x00011EDA File Offset: 0x000100DA
		public bool constraintActive
		{
			get
			{
				return ScaleConstraint.get_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ScaleConstraint.set_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x00011EF0 File Offset: 0x000100F0
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x00011F02 File Offset: 0x00010102
		public bool locked
		{
			get
			{
				return ScaleConstraint.get_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ScaleConstraint.set_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00011F18 File Offset: 0x00010118
		public int sourceCount
		{
			get
			{
				return ScaleConstraint.GetSourceCountInternal(this);
			}
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00011F30 File Offset: 0x00010130
		public static int GetSourceCountInternal(ScaleConstraint self)
		{
			return ScaleConstraint.GetSourceCountInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00011F45 File Offset: 0x00010145
		public void RemoveSource(int index)
		{
			this.ValidateSourceIndex(index);
			this.RemoveSourceInternal(index);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00011F58 File Offset: 0x00010158
		public void RemoveSourceInternal(int index)
		{
			ScaleConstraint.RemoveSourceInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00011F70 File Offset: 0x00010170
		public void ValidateSourceIndex(int index)
		{
			bool flag = this.sourceCount == 0;
			if (flag)
			{
				throw new InvalidOperationException("The ScaleConstraint component has no sources.");
			}
			bool flag2 = index < 0 || index >= this.sourceCount;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Constraint source index {0} is out of bounds (0-{1}).", index, this.sourceCount));
			}
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00011FD5 File Offset: 0x000101D5
		public void get_scaleAtRest_Injected(out Vector3 ret)
		{
			ScaleConstraint.get_scaleAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00011FEB File Offset: 0x000101EB
		public void set_scaleAtRest_Injected(ref Vector3 value)
		{
			ScaleConstraint.set_scaleAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00012001 File Offset: 0x00010201
		public void get_scaleOffset_Injected(out Vector3 ret)
		{
			ScaleConstraint.get_scaleOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00012017 File Offset: 0x00010217
		public void set_scaleOffset_Injected(ref Vector3 value)
		{
			ScaleConstraint.set_scaleOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400045F RID: 1119
		private static readonly ScaleConstraint.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<ScaleConstraint.Internal_CreateDelegate>("UnityEngine.Animations.ScaleConstraint::Internal_Create");

		// Token: 0x04000460 RID: 1120
		private static readonly ScaleConstraint.get_weightDelegate get_weightDelegateField = IL2CPP.ResolveICall<ScaleConstraint.get_weightDelegate>("UnityEngine.Animations.ScaleConstraint::get_weight");

		// Token: 0x04000461 RID: 1121
		private static readonly ScaleConstraint.set_weightDelegate set_weightDelegateField = IL2CPP.ResolveICall<ScaleConstraint.set_weightDelegate>("UnityEngine.Animations.ScaleConstraint::set_weight");

		// Token: 0x04000462 RID: 1122
		private static readonly ScaleConstraint.get_scalingAxisDelegate get_scalingAxisDelegateField = IL2CPP.ResolveICall<ScaleConstraint.get_scalingAxisDelegate>("UnityEngine.Animations.ScaleConstraint::get_scalingAxis");

		// Token: 0x04000463 RID: 1123
		private static readonly ScaleConstraint.set_scalingAxisDelegate set_scalingAxisDelegateField = IL2CPP.ResolveICall<ScaleConstraint.set_scalingAxisDelegate>("UnityEngine.Animations.ScaleConstraint::set_scalingAxis");

		// Token: 0x04000464 RID: 1124
		private static readonly ScaleConstraint.get_constraintActiveDelegate get_constraintActiveDelegateField = IL2CPP.ResolveICall<ScaleConstraint.get_constraintActiveDelegate>("UnityEngine.Animations.ScaleConstraint::get_constraintActive");

		// Token: 0x04000465 RID: 1125
		private static readonly ScaleConstraint.set_constraintActiveDelegate set_constraintActiveDelegateField = IL2CPP.ResolveICall<ScaleConstraint.set_constraintActiveDelegate>("UnityEngine.Animations.ScaleConstraint::set_constraintActive");

		// Token: 0x04000466 RID: 1126
		private static readonly ScaleConstraint.get_lockedDelegate get_lockedDelegateField = IL2CPP.ResolveICall<ScaleConstraint.get_lockedDelegate>("UnityEngine.Animations.ScaleConstraint::get_locked");

		// Token: 0x04000467 RID: 1127
		private static readonly ScaleConstraint.set_lockedDelegate set_lockedDelegateField = IL2CPP.ResolveICall<ScaleConstraint.set_lockedDelegate>("UnityEngine.Animations.ScaleConstraint::set_locked");

		// Token: 0x04000468 RID: 1128
		private static readonly ScaleConstraint.GetSourceCountInternalDelegate GetSourceCountInternalDelegateField = IL2CPP.ResolveICall<ScaleConstraint.GetSourceCountInternalDelegate>("UnityEngine.Animations.ScaleConstraint::GetSourceCountInternal");

		// Token: 0x04000469 RID: 1129
		private static readonly ScaleConstraint.RemoveSourceInternalDelegate RemoveSourceInternalDelegateField = IL2CPP.ResolveICall<ScaleConstraint.RemoveSourceInternalDelegate>("UnityEngine.Animations.ScaleConstraint::RemoveSourceInternal");

		// Token: 0x0400046A RID: 1130
		private static readonly ScaleConstraint.get_scaleAtRest_InjectedDelegate get_scaleAtRest_InjectedDelegateField = IL2CPP.ResolveICall<ScaleConstraint.get_scaleAtRest_InjectedDelegate>("UnityEngine.Animations.ScaleConstraint::get_scaleAtRest_Injected");

		// Token: 0x0400046B RID: 1131
		private static readonly ScaleConstraint.set_scaleAtRest_InjectedDelegate set_scaleAtRest_InjectedDelegateField = IL2CPP.ResolveICall<ScaleConstraint.set_scaleAtRest_InjectedDelegate>("UnityEngine.Animations.ScaleConstraint::set_scaleAtRest_Injected");

		// Token: 0x0400046C RID: 1132
		private static readonly ScaleConstraint.get_scaleOffset_InjectedDelegate get_scaleOffset_InjectedDelegateField = IL2CPP.ResolveICall<ScaleConstraint.get_scaleOffset_InjectedDelegate>("UnityEngine.Animations.ScaleConstraint::get_scaleOffset_Injected");

		// Token: 0x0400046D RID: 1133
		private static readonly ScaleConstraint.set_scaleOffset_InjectedDelegate set_scaleOffset_InjectedDelegateField = IL2CPP.ResolveICall<ScaleConstraint.set_scaleOffset_InjectedDelegate>("UnityEngine.Animations.ScaleConstraint::set_scaleOffset_Injected");

		// Token: 0x0200029B RID: 667
		// (Invoke) Token: 0x06000AE4 RID: 2788
		private delegate void Internal_CreateDelegate(IntPtr self);

		// Token: 0x0200029C RID: 668
		// (Invoke) Token: 0x06000AE6 RID: 2790
		private delegate float get_weightDelegate(IntPtr @this);

		// Token: 0x0200029D RID: 669
		// (Invoke) Token: 0x06000AE8 RID: 2792
		private delegate void set_weightDelegate(IntPtr @this, float value);

		// Token: 0x0200029E RID: 670
		// (Invoke) Token: 0x06000AEA RID: 2794
		private delegate Axis get_scalingAxisDelegate(IntPtr @this);

		// Token: 0x0200029F RID: 671
		// (Invoke) Token: 0x06000AEC RID: 2796
		private delegate void set_scalingAxisDelegate(IntPtr @this, Axis value);

		// Token: 0x020002A0 RID: 672
		// (Invoke) Token: 0x06000AEE RID: 2798
		private delegate bool get_constraintActiveDelegate(IntPtr @this);

		// Token: 0x020002A1 RID: 673
		// (Invoke) Token: 0x06000AF0 RID: 2800
		private delegate void set_constraintActiveDelegate(IntPtr @this, bool value);

		// Token: 0x020002A2 RID: 674
		// (Invoke) Token: 0x06000AF2 RID: 2802
		private delegate bool get_lockedDelegate(IntPtr @this);

		// Token: 0x020002A3 RID: 675
		// (Invoke) Token: 0x06000AF4 RID: 2804
		private delegate void set_lockedDelegate(IntPtr @this, bool value);

		// Token: 0x020002A4 RID: 676
		// (Invoke) Token: 0x06000AF6 RID: 2806
		private delegate int GetSourceCountInternalDelegate(IntPtr self);

		// Token: 0x020002A5 RID: 677
		// (Invoke) Token: 0x06000AF8 RID: 2808
		private delegate void RemoveSourceInternalDelegate(IntPtr @this, int index);

		// Token: 0x020002A6 RID: 678
		// (Invoke) Token: 0x06000AFA RID: 2810
		private delegate void get_scaleAtRest_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020002A7 RID: 679
		// (Invoke) Token: 0x06000AFC RID: 2812
		private delegate void set_scaleAtRest_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020002A8 RID: 680
		// (Invoke) Token: 0x06000AFE RID: 2814
		private delegate void get_scaleOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020002A9 RID: 681
		// (Invoke) Token: 0x06000B00 RID: 2816
		private delegate void set_scaleOffset_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
