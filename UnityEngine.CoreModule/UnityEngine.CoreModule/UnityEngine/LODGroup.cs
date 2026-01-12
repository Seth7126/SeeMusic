using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B64 RID: 2916
	public class LODGroup : Component
	{
		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06003951 RID: 14673 RVA: 0x000B1D94 File Offset: 0x000AFF94
		// (set) Token: 0x06003952 RID: 14674 RVA: 0x000B1DAA File Offset: 0x000AFFAA
		public Vector3 localReferencePoint
		{
			get
			{
				Vector3 vector;
				this.get_localReferencePoint_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_localReferencePoint_Injected(ref value);
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06003953 RID: 14675 RVA: 0x000B1DB4 File Offset: 0x000AFFB4
		// (set) Token: 0x06003955 RID: 14677 RVA: 0x000B1EC5 File Offset: 0x000B00C5
		public float size
		{
			get
			{
				return LODGroup.get_sizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LODGroup.set_sizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06003956 RID: 14678 RVA: 0x000B1EDB File Offset: 0x000B00DB
		public int lodCount
		{
			get
			{
				return LODGroup.get_lodCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06003957 RID: 14679 RVA: 0x000B1EED File Offset: 0x000B00ED
		// (set) Token: 0x06003958 RID: 14680 RVA: 0x000B1EFF File Offset: 0x000B00FF
		public LODFadeMode fadeMode
		{
			get
			{
				return LODGroup.get_fadeModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LODGroup.set_fadeModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06003959 RID: 14681 RVA: 0x000B1F15 File Offset: 0x000B0115
		// (set) Token: 0x0600395A RID: 14682 RVA: 0x000B1F27 File Offset: 0x000B0127
		public bool animateCrossFading
		{
			get
			{
				return LODGroup.get_animateCrossFadingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LODGroup.set_animateCrossFadingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x0600395B RID: 14683 RVA: 0x000B1F3D File Offset: 0x000B013D
		// (set) Token: 0x0600395C RID: 14684 RVA: 0x000B1F4F File Offset: 0x000B014F
		public bool enabled
		{
			get
			{
				return LODGroup.get_enabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LODGroup.set_enabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x000B1F65 File Offset: 0x000B0165
		public void RecalculateBounds()
		{
			LODGroup.RecalculateBoundsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x000B1F77 File Offset: 0x000B0177
		public void ForceLOD(int index)
		{
			LODGroup.ForceLODDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x0600395F RID: 14687 RVA: 0x000B1F8D File Offset: 0x000B018D
		// (set) Token: 0x06003960 RID: 14688 RVA: 0x000B1F99 File Offset: 0x000B0199
		public static float crossFadeAnimationDuration
		{
			get
			{
				return LODGroup.get_crossFadeAnimationDurationDelegateField();
			}
			set
			{
				LODGroup.set_crossFadeAnimationDurationDelegateField(value);
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06003961 RID: 14689 RVA: 0x000B1FAC File Offset: 0x000B01AC
		public Vector3 worldReferencePoint
		{
			get
			{
				Vector3 vector;
				this.get_worldReferencePoint_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x000B1FC2 File Offset: 0x000B01C2
		public void get_localReferencePoint_Injected(out Vector3 ret)
		{
			LODGroup.get_localReferencePoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x000B1FD8 File Offset: 0x000B01D8
		public void set_localReferencePoint_Injected(ref Vector3 value)
		{
			LODGroup.set_localReferencePoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x000B1FEE File Offset: 0x000B01EE
		public void get_worldReferencePoint_Injected(out Vector3 ret)
		{
			LODGroup.get_worldReferencePoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x04002521 RID: 9505
		private static readonly LODGroup.get_sizeDelegate get_sizeDelegateField = IL2CPP.ResolveICall<LODGroup.get_sizeDelegate>("UnityEngine.LODGroup::get_size");

		// Token: 0x04002522 RID: 9506
		private static readonly LODGroup.set_sizeDelegate set_sizeDelegateField = IL2CPP.ResolveICall<LODGroup.set_sizeDelegate>("UnityEngine.LODGroup::set_size");

		// Token: 0x04002523 RID: 9507
		private static readonly LODGroup.get_lodCountDelegate get_lodCountDelegateField = IL2CPP.ResolveICall<LODGroup.get_lodCountDelegate>("UnityEngine.LODGroup::get_lodCount");

		// Token: 0x04002524 RID: 9508
		private static readonly LODGroup.get_fadeModeDelegate get_fadeModeDelegateField = IL2CPP.ResolveICall<LODGroup.get_fadeModeDelegate>("UnityEngine.LODGroup::get_fadeMode");

		// Token: 0x04002525 RID: 9509
		private static readonly LODGroup.set_fadeModeDelegate set_fadeModeDelegateField = IL2CPP.ResolveICall<LODGroup.set_fadeModeDelegate>("UnityEngine.LODGroup::set_fadeMode");

		// Token: 0x04002526 RID: 9510
		private static readonly LODGroup.get_animateCrossFadingDelegate get_animateCrossFadingDelegateField = IL2CPP.ResolveICall<LODGroup.get_animateCrossFadingDelegate>("UnityEngine.LODGroup::get_animateCrossFading");

		// Token: 0x04002527 RID: 9511
		private static readonly LODGroup.set_animateCrossFadingDelegate set_animateCrossFadingDelegateField = IL2CPP.ResolveICall<LODGroup.set_animateCrossFadingDelegate>("UnityEngine.LODGroup::set_animateCrossFading");

		// Token: 0x04002528 RID: 9512
		private static readonly LODGroup.get_enabledDelegate get_enabledDelegateField = IL2CPP.ResolveICall<LODGroup.get_enabledDelegate>("UnityEngine.LODGroup::get_enabled");

		// Token: 0x04002529 RID: 9513
		private static readonly LODGroup.set_enabledDelegate set_enabledDelegateField = IL2CPP.ResolveICall<LODGroup.set_enabledDelegate>("UnityEngine.LODGroup::set_enabled");

		// Token: 0x0400252A RID: 9514
		private static readonly LODGroup.RecalculateBoundsDelegate RecalculateBoundsDelegateField = IL2CPP.ResolveICall<LODGroup.RecalculateBoundsDelegate>("UnityEngine.LODGroup::RecalculateBounds");

		// Token: 0x0400252B RID: 9515
		private static readonly LODGroup.ForceLODDelegate ForceLODDelegateField = IL2CPP.ResolveICall<LODGroup.ForceLODDelegate>("UnityEngine.LODGroup::ForceLOD");

		// Token: 0x0400252C RID: 9516
		private static readonly LODGroup.get_crossFadeAnimationDurationDelegate get_crossFadeAnimationDurationDelegateField = IL2CPP.ResolveICall<LODGroup.get_crossFadeAnimationDurationDelegate>("UnityEngine.LODGroup::get_crossFadeAnimationDuration");

		// Token: 0x0400252D RID: 9517
		private static readonly LODGroup.set_crossFadeAnimationDurationDelegate set_crossFadeAnimationDurationDelegateField = IL2CPP.ResolveICall<LODGroup.set_crossFadeAnimationDurationDelegate>("UnityEngine.LODGroup::set_crossFadeAnimationDuration");

		// Token: 0x0400252E RID: 9518
		private static readonly LODGroup.get_localReferencePoint_InjectedDelegate get_localReferencePoint_InjectedDelegateField = IL2CPP.ResolveICall<LODGroup.get_localReferencePoint_InjectedDelegate>("UnityEngine.LODGroup::get_localReferencePoint_Injected");

		// Token: 0x0400252F RID: 9519
		private static readonly LODGroup.set_localReferencePoint_InjectedDelegate set_localReferencePoint_InjectedDelegateField = IL2CPP.ResolveICall<LODGroup.set_localReferencePoint_InjectedDelegate>("UnityEngine.LODGroup::set_localReferencePoint_Injected");

		// Token: 0x04002530 RID: 9520
		private static readonly LODGroup.get_worldReferencePoint_InjectedDelegate get_worldReferencePoint_InjectedDelegateField = IL2CPP.ResolveICall<LODGroup.get_worldReferencePoint_InjectedDelegate>("UnityEngine.LODGroup::get_worldReferencePoint_Injected");

		// Token: 0x02000B65 RID: 2917
		// (Invoke) Token: 0x06003966 RID: 14694
		private delegate float get_sizeDelegate(IntPtr @this);

		// Token: 0x02000B66 RID: 2918
		// (Invoke) Token: 0x06003968 RID: 14696
		private delegate void set_sizeDelegate(IntPtr @this, float value);

		// Token: 0x02000B67 RID: 2919
		// (Invoke) Token: 0x0600396A RID: 14698
		private delegate int get_lodCountDelegate(IntPtr @this);

		// Token: 0x02000B68 RID: 2920
		// (Invoke) Token: 0x0600396C RID: 14700
		private delegate LODFadeMode get_fadeModeDelegate(IntPtr @this);

		// Token: 0x02000B69 RID: 2921
		// (Invoke) Token: 0x0600396E RID: 14702
		private delegate void set_fadeModeDelegate(IntPtr @this, LODFadeMode value);

		// Token: 0x02000B6A RID: 2922
		// (Invoke) Token: 0x06003970 RID: 14704
		private delegate bool get_animateCrossFadingDelegate(IntPtr @this);

		// Token: 0x02000B6B RID: 2923
		// (Invoke) Token: 0x06003972 RID: 14706
		private delegate void set_animateCrossFadingDelegate(IntPtr @this, bool value);

		// Token: 0x02000B6C RID: 2924
		// (Invoke) Token: 0x06003974 RID: 14708
		private delegate bool get_enabledDelegate(IntPtr @this);

		// Token: 0x02000B6D RID: 2925
		// (Invoke) Token: 0x06003976 RID: 14710
		private delegate void set_enabledDelegate(IntPtr @this, bool value);

		// Token: 0x02000B6E RID: 2926
		// (Invoke) Token: 0x06003978 RID: 14712
		private delegate void RecalculateBoundsDelegate(IntPtr @this);

		// Token: 0x02000B6F RID: 2927
		// (Invoke) Token: 0x0600397A RID: 14714
		private delegate void ForceLODDelegate(IntPtr @this, int index);

		// Token: 0x02000B70 RID: 2928
		// (Invoke) Token: 0x0600397C RID: 14716
		private delegate float get_crossFadeAnimationDurationDelegate();

		// Token: 0x02000B71 RID: 2929
		// (Invoke) Token: 0x0600397E RID: 14718
		private delegate void set_crossFadeAnimationDurationDelegate(float value);

		// Token: 0x02000B72 RID: 2930
		// (Invoke) Token: 0x06003980 RID: 14720
		private delegate void get_localReferencePoint_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000B73 RID: 2931
		// (Invoke) Token: 0x06003982 RID: 14722
		private delegate void set_localReferencePoint_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000B74 RID: 2932
		// (Invoke) Token: 0x06003984 RID: 14724
		private delegate void get_worldReferencePoint_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}
