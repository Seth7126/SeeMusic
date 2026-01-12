using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x020001E7 RID: 487
	public sealed class LookAtConstraint : Behaviour
	{
		// Token: 0x0600081B RID: 2075 RVA: 0x0000EFF8 File Offset: 0x0000D1F8
		public static void Internal_Create(LookAtConstraint self)
		{
			LookAtConstraint.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x0000F13A File Offset: 0x0000D33A
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x0000F14C File Offset: 0x0000D34C
		public float weight
		{
			get
			{
				return LookAtConstraint.get_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LookAtConstraint.set_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x0000F162 File Offset: 0x0000D362
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x0000F174 File Offset: 0x0000D374
		public float roll
		{
			get
			{
				return LookAtConstraint.get_rollDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LookAtConstraint.set_rollDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x0000F18A File Offset: 0x0000D38A
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x0000F19C File Offset: 0x0000D39C
		public bool constraintActive
		{
			get
			{
				return LookAtConstraint.get_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LookAtConstraint.set_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x0000F1B2 File Offset: 0x0000D3B2
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x0000F1C4 File Offset: 0x0000D3C4
		public bool locked
		{
			get
			{
				return LookAtConstraint.get_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LookAtConstraint.set_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x0000F1DC File Offset: 0x0000D3DC
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x0000F1F2 File Offset: 0x0000D3F2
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x0000F1FC File Offset: 0x0000D3FC
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x0000F212 File Offset: 0x0000D412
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

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x0000F21C File Offset: 0x0000D41C
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x0000F251 File Offset: 0x0000D451
		public Transform worldUpObject
		{
			get
			{
				IntPtr intPtr = LookAtConstraint.get_worldUpObjectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				LookAtConstraint.set_worldUpObjectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x0000F26C File Offset: 0x0000D46C
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x0000F27E File Offset: 0x0000D47E
		public bool useUpObject
		{
			get
			{
				return LookAtConstraint.get_useUpObjectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LookAtConstraint.set_useUpObjectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x0000F294 File Offset: 0x0000D494
		public int sourceCount
		{
			get
			{
				return LookAtConstraint.GetSourceCountInternal(this);
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0000F2AC File Offset: 0x0000D4AC
		public static int GetSourceCountInternal(LookAtConstraint self)
		{
			return LookAtConstraint.GetSourceCountInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0000F2C1 File Offset: 0x0000D4C1
		public void RemoveSource(int index)
		{
			this.ValidateSourceIndex(index);
			this.RemoveSourceInternal(index);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0000F2D4 File Offset: 0x0000D4D4
		public void RemoveSourceInternal(int index)
		{
			LookAtConstraint.RemoveSourceInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0000F2EC File Offset: 0x0000D4EC
		public void ValidateSourceIndex(int index)
		{
			bool flag = this.sourceCount == 0;
			if (flag)
			{
				throw new InvalidOperationException("The LookAtConstraint component has no sources.");
			}
			bool flag2 = index < 0 || index >= this.sourceCount;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Constraint source index {0} is out of bounds (0-{1}).", index, this.sourceCount));
			}
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0000F351 File Offset: 0x0000D551
		public void get_rotationAtRest_Injected(out Vector3 ret)
		{
			LookAtConstraint.get_rotationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0000F367 File Offset: 0x0000D567
		public void set_rotationAtRest_Injected(ref Vector3 value)
		{
			LookAtConstraint.set_rotationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0000F37D File Offset: 0x0000D57D
		public void get_rotationOffset_Injected(out Vector3 ret)
		{
			LookAtConstraint.get_rotationOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0000F393 File Offset: 0x0000D593
		public void set_rotationOffset_Injected(ref Vector3 value)
		{
			LookAtConstraint.set_rotationOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400039B RID: 923
		private static readonly LookAtConstraint.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<LookAtConstraint.Internal_CreateDelegate>("UnityEngine.Animations.LookAtConstraint::Internal_Create");

		// Token: 0x0400039C RID: 924
		private static readonly LookAtConstraint.get_weightDelegate get_weightDelegateField = IL2CPP.ResolveICall<LookAtConstraint.get_weightDelegate>("UnityEngine.Animations.LookAtConstraint::get_weight");

		// Token: 0x0400039D RID: 925
		private static readonly LookAtConstraint.set_weightDelegate set_weightDelegateField = IL2CPP.ResolveICall<LookAtConstraint.set_weightDelegate>("UnityEngine.Animations.LookAtConstraint::set_weight");

		// Token: 0x0400039E RID: 926
		private static readonly LookAtConstraint.get_rollDelegate get_rollDelegateField = IL2CPP.ResolveICall<LookAtConstraint.get_rollDelegate>("UnityEngine.Animations.LookAtConstraint::get_roll");

		// Token: 0x0400039F RID: 927
		private static readonly LookAtConstraint.set_rollDelegate set_rollDelegateField = IL2CPP.ResolveICall<LookAtConstraint.set_rollDelegate>("UnityEngine.Animations.LookAtConstraint::set_roll");

		// Token: 0x040003A0 RID: 928
		private static readonly LookAtConstraint.get_constraintActiveDelegate get_constraintActiveDelegateField = IL2CPP.ResolveICall<LookAtConstraint.get_constraintActiveDelegate>("UnityEngine.Animations.LookAtConstraint::get_constraintActive");

		// Token: 0x040003A1 RID: 929
		private static readonly LookAtConstraint.set_constraintActiveDelegate set_constraintActiveDelegateField = IL2CPP.ResolveICall<LookAtConstraint.set_constraintActiveDelegate>("UnityEngine.Animations.LookAtConstraint::set_constraintActive");

		// Token: 0x040003A2 RID: 930
		private static readonly LookAtConstraint.get_lockedDelegate get_lockedDelegateField = IL2CPP.ResolveICall<LookAtConstraint.get_lockedDelegate>("UnityEngine.Animations.LookAtConstraint::get_locked");

		// Token: 0x040003A3 RID: 931
		private static readonly LookAtConstraint.set_lockedDelegate set_lockedDelegateField = IL2CPP.ResolveICall<LookAtConstraint.set_lockedDelegate>("UnityEngine.Animations.LookAtConstraint::set_locked");

		// Token: 0x040003A4 RID: 932
		private static readonly LookAtConstraint.get_worldUpObjectDelegate get_worldUpObjectDelegateField = IL2CPP.ResolveICall<LookAtConstraint.get_worldUpObjectDelegate>("UnityEngine.Animations.LookAtConstraint::get_worldUpObject");

		// Token: 0x040003A5 RID: 933
		private static readonly LookAtConstraint.set_worldUpObjectDelegate set_worldUpObjectDelegateField = IL2CPP.ResolveICall<LookAtConstraint.set_worldUpObjectDelegate>("UnityEngine.Animations.LookAtConstraint::set_worldUpObject");

		// Token: 0x040003A6 RID: 934
		private static readonly LookAtConstraint.get_useUpObjectDelegate get_useUpObjectDelegateField = IL2CPP.ResolveICall<LookAtConstraint.get_useUpObjectDelegate>("UnityEngine.Animations.LookAtConstraint::get_useUpObject");

		// Token: 0x040003A7 RID: 935
		private static readonly LookAtConstraint.set_useUpObjectDelegate set_useUpObjectDelegateField = IL2CPP.ResolveICall<LookAtConstraint.set_useUpObjectDelegate>("UnityEngine.Animations.LookAtConstraint::set_useUpObject");

		// Token: 0x040003A8 RID: 936
		private static readonly LookAtConstraint.GetSourceCountInternalDelegate GetSourceCountInternalDelegateField = IL2CPP.ResolveICall<LookAtConstraint.GetSourceCountInternalDelegate>("UnityEngine.Animations.LookAtConstraint::GetSourceCountInternal");

		// Token: 0x040003A9 RID: 937
		private static readonly LookAtConstraint.RemoveSourceInternalDelegate RemoveSourceInternalDelegateField = IL2CPP.ResolveICall<LookAtConstraint.RemoveSourceInternalDelegate>("UnityEngine.Animations.LookAtConstraint::RemoveSourceInternal");

		// Token: 0x040003AA RID: 938
		private static readonly LookAtConstraint.get_rotationAtRest_InjectedDelegate get_rotationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<LookAtConstraint.get_rotationAtRest_InjectedDelegate>("UnityEngine.Animations.LookAtConstraint::get_rotationAtRest_Injected");

		// Token: 0x040003AB RID: 939
		private static readonly LookAtConstraint.set_rotationAtRest_InjectedDelegate set_rotationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<LookAtConstraint.set_rotationAtRest_InjectedDelegate>("UnityEngine.Animations.LookAtConstraint::set_rotationAtRest_Injected");

		// Token: 0x040003AC RID: 940
		private static readonly LookAtConstraint.get_rotationOffset_InjectedDelegate get_rotationOffset_InjectedDelegateField = IL2CPP.ResolveICall<LookAtConstraint.get_rotationOffset_InjectedDelegate>("UnityEngine.Animations.LookAtConstraint::get_rotationOffset_Injected");

		// Token: 0x040003AD RID: 941
		private static readonly LookAtConstraint.set_rotationOffset_InjectedDelegate set_rotationOffset_InjectedDelegateField = IL2CPP.ResolveICall<LookAtConstraint.set_rotationOffset_InjectedDelegate>("UnityEngine.Animations.LookAtConstraint::set_rotationOffset_Injected");

		// Token: 0x020001E8 RID: 488
		// (Invoke) Token: 0x06000837 RID: 2103
		private delegate void Internal_CreateDelegate(IntPtr self);

		// Token: 0x020001E9 RID: 489
		// (Invoke) Token: 0x06000839 RID: 2105
		private delegate float get_weightDelegate(IntPtr @this);

		// Token: 0x020001EA RID: 490
		// (Invoke) Token: 0x0600083B RID: 2107
		private delegate void set_weightDelegate(IntPtr @this, float value);

		// Token: 0x020001EB RID: 491
		// (Invoke) Token: 0x0600083D RID: 2109
		private delegate float get_rollDelegate(IntPtr @this);

		// Token: 0x020001EC RID: 492
		// (Invoke) Token: 0x0600083F RID: 2111
		private delegate void set_rollDelegate(IntPtr @this, float value);

		// Token: 0x020001ED RID: 493
		// (Invoke) Token: 0x06000841 RID: 2113
		private delegate bool get_constraintActiveDelegate(IntPtr @this);

		// Token: 0x020001EE RID: 494
		// (Invoke) Token: 0x06000843 RID: 2115
		private delegate void set_constraintActiveDelegate(IntPtr @this, bool value);

		// Token: 0x020001EF RID: 495
		// (Invoke) Token: 0x06000845 RID: 2117
		private delegate bool get_lockedDelegate(IntPtr @this);

		// Token: 0x020001F0 RID: 496
		// (Invoke) Token: 0x06000847 RID: 2119
		private delegate void set_lockedDelegate(IntPtr @this, bool value);

		// Token: 0x020001F1 RID: 497
		// (Invoke) Token: 0x06000849 RID: 2121
		private delegate IntPtr get_worldUpObjectDelegate(IntPtr @this);

		// Token: 0x020001F2 RID: 498
		// (Invoke) Token: 0x0600084B RID: 2123
		private delegate void set_worldUpObjectDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001F3 RID: 499
		// (Invoke) Token: 0x0600084D RID: 2125
		private delegate bool get_useUpObjectDelegate(IntPtr @this);

		// Token: 0x020001F4 RID: 500
		// (Invoke) Token: 0x0600084F RID: 2127
		private delegate void set_useUpObjectDelegate(IntPtr @this, bool value);

		// Token: 0x020001F5 RID: 501
		// (Invoke) Token: 0x06000851 RID: 2129
		private delegate int GetSourceCountInternalDelegate(IntPtr self);

		// Token: 0x020001F6 RID: 502
		// (Invoke) Token: 0x06000853 RID: 2131
		private delegate void RemoveSourceInternalDelegate(IntPtr @this, int index);

		// Token: 0x020001F7 RID: 503
		// (Invoke) Token: 0x06000855 RID: 2133
		private delegate void get_rotationAtRest_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001F8 RID: 504
		// (Invoke) Token: 0x06000857 RID: 2135
		private delegate void set_rotationAtRest_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001F9 RID: 505
		// (Invoke) Token: 0x06000859 RID: 2137
		private delegate void get_rotationOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001FA RID: 506
		// (Invoke) Token: 0x0600085B RID: 2139
		private delegate void set_rotationOffset_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
