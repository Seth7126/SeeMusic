using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x0200025D RID: 605
	public sealed class ParentConstraint : Behaviour
	{
		// Token: 0x06000A07 RID: 2567 RVA: 0x000111C0 File Offset: 0x0000F3C0
		public static void Internal_Create(ParentConstraint self)
		{
			ParentConstraint.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0001135C File Offset: 0x0000F55C
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x0001136E File Offset: 0x0000F56E
		public float weight
		{
			get
			{
				return ParentConstraint.get_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParentConstraint.set_weightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x00011384 File Offset: 0x0000F584
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x00011396 File Offset: 0x0000F596
		public bool constraintActive
		{
			get
			{
				return ParentConstraint.get_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParentConstraint.set_constraintActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x000113AC File Offset: 0x0000F5AC
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x000113BE File Offset: 0x0000F5BE
		public bool locked
		{
			get
			{
				return ParentConstraint.get_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParentConstraint.set_lockedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x000113D4 File Offset: 0x0000F5D4
		public int sourceCount
		{
			get
			{
				return ParentConstraint.GetSourceCountInternal(this);
			}
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000113EC File Offset: 0x0000F5EC
		public static int GetSourceCountInternal(ParentConstraint self)
		{
			return ParentConstraint.GetSourceCountInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00011404 File Offset: 0x0000F604
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0001141A File Offset: 0x0000F61A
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

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00011424 File Offset: 0x0000F624
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0001143A File Offset: 0x0000F63A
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

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x00011444 File Offset: 0x0000F644
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x00011479 File Offset: 0x0000F679
		public Il2CppStructArray<Vector3> translationOffsets
		{
			get
			{
				IntPtr intPtr = ParentConstraint.get_translationOffsetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				ParentConstraint.set_translationOffsetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x00011494 File Offset: 0x0000F694
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x000114C9 File Offset: 0x0000F6C9
		public Il2CppStructArray<Vector3> rotationOffsets
		{
			get
			{
				IntPtr intPtr = ParentConstraint.get_rotationOffsetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				ParentConstraint.set_rotationOffsetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x000114E4 File Offset: 0x0000F6E4
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x000114F6 File Offset: 0x0000F6F6
		public Axis translationAxis
		{
			get
			{
				return ParentConstraint.get_translationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParentConstraint.set_translationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0001150C File Offset: 0x0000F70C
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0001151E File Offset: 0x0000F71E
		public Axis rotationAxis
		{
			get
			{
				return ParentConstraint.get_rotationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParentConstraint.set_rotationAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00011534 File Offset: 0x0000F734
		public Vector3 GetTranslationOffset(int index)
		{
			this.ValidateSourceIndex(index);
			return this.GetTranslationOffsetInternal(index);
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00011555 File Offset: 0x0000F755
		public void SetTranslationOffset(int index, Vector3 value)
		{
			this.ValidateSourceIndex(index);
			this.SetTranslationOffsetInternal(index, value);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0001156C File Offset: 0x0000F76C
		public Vector3 GetTranslationOffsetInternal(int index)
		{
			Vector3 vector;
			this.GetTranslationOffsetInternal_Injected(index, out vector);
			return vector;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00011583 File Offset: 0x0000F783
		public void SetTranslationOffsetInternal(int index, Vector3 value)
		{
			this.SetTranslationOffsetInternal_Injected(index, ref value);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00011590 File Offset: 0x0000F790
		public Vector3 GetRotationOffset(int index)
		{
			this.ValidateSourceIndex(index);
			return this.GetRotationOffsetInternal(index);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000115B1 File Offset: 0x0000F7B1
		public void SetRotationOffset(int index, Vector3 value)
		{
			this.ValidateSourceIndex(index);
			this.SetRotationOffsetInternal(index, value);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000115C8 File Offset: 0x0000F7C8
		public Vector3 GetRotationOffsetInternal(int index)
		{
			Vector3 vector;
			this.GetRotationOffsetInternal_Injected(index, out vector);
			return vector;
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000115DF File Offset: 0x0000F7DF
		public void SetRotationOffsetInternal(int index, Vector3 value)
		{
			this.SetRotationOffsetInternal_Injected(index, ref value);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000115EC File Offset: 0x0000F7EC
		public void ValidateSourceIndex(int index)
		{
			bool flag = this.sourceCount == 0;
			if (flag)
			{
				throw new InvalidOperationException("The ParentConstraint component has no sources.");
			}
			bool flag2 = index < 0 || index >= this.sourceCount;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Constraint source index {0} is out of bounds (0-{1}).", index, this.sourceCount));
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00011651 File Offset: 0x0000F851
		public void RemoveSource(int index)
		{
			this.ValidateSourceIndex(index);
			this.RemoveSourceInternal(index);
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00011664 File Offset: 0x0000F864
		public void RemoveSourceInternal(int index)
		{
			ParentConstraint.RemoveSourceInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0001167A File Offset: 0x0000F87A
		public void get_translationAtRest_Injected(out Vector3 ret)
		{
			ParentConstraint.get_translationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00011690 File Offset: 0x0000F890
		public void set_translationAtRest_Injected(ref Vector3 value)
		{
			ParentConstraint.set_translationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x000116A6 File Offset: 0x0000F8A6
		public void get_rotationAtRest_Injected(out Vector3 ret)
		{
			ParentConstraint.get_rotationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x000116BC File Offset: 0x0000F8BC
		public void set_rotationAtRest_Injected(ref Vector3 value)
		{
			ParentConstraint.set_rotationAtRest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x000116D2 File Offset: 0x0000F8D2
		public void GetTranslationOffsetInternal_Injected(int index, out Vector3 ret)
		{
			ParentConstraint.GetTranslationOffsetInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, out ret);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x000116EC File Offset: 0x0000F8EC
		public void SetTranslationOffsetInternal_Injected(int index, ref Vector3 value)
		{
			ParentConstraint.SetTranslationOffsetInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, ref value);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00011706 File Offset: 0x0000F906
		public void GetRotationOffsetInternal_Injected(int index, out Vector3 ret)
		{
			ParentConstraint.GetRotationOffsetInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, out ret);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00011720 File Offset: 0x0000F920
		public void SetRotationOffsetInternal_Injected(int index, ref Vector3 value)
		{
			ParentConstraint.SetRotationOffsetInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, ref value);
		}

		// Token: 0x04000423 RID: 1059
		private static readonly ParentConstraint.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<ParentConstraint.Internal_CreateDelegate>("UnityEngine.Animations.ParentConstraint::Internal_Create");

		// Token: 0x04000424 RID: 1060
		private static readonly ParentConstraint.get_weightDelegate get_weightDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_weightDelegate>("UnityEngine.Animations.ParentConstraint::get_weight");

		// Token: 0x04000425 RID: 1061
		private static readonly ParentConstraint.set_weightDelegate set_weightDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_weightDelegate>("UnityEngine.Animations.ParentConstraint::set_weight");

		// Token: 0x04000426 RID: 1062
		private static readonly ParentConstraint.get_constraintActiveDelegate get_constraintActiveDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_constraintActiveDelegate>("UnityEngine.Animations.ParentConstraint::get_constraintActive");

		// Token: 0x04000427 RID: 1063
		private static readonly ParentConstraint.set_constraintActiveDelegate set_constraintActiveDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_constraintActiveDelegate>("UnityEngine.Animations.ParentConstraint::set_constraintActive");

		// Token: 0x04000428 RID: 1064
		private static readonly ParentConstraint.get_lockedDelegate get_lockedDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_lockedDelegate>("UnityEngine.Animations.ParentConstraint::get_locked");

		// Token: 0x04000429 RID: 1065
		private static readonly ParentConstraint.set_lockedDelegate set_lockedDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_lockedDelegate>("UnityEngine.Animations.ParentConstraint::set_locked");

		// Token: 0x0400042A RID: 1066
		private static readonly ParentConstraint.GetSourceCountInternalDelegate GetSourceCountInternalDelegateField = IL2CPP.ResolveICall<ParentConstraint.GetSourceCountInternalDelegate>("UnityEngine.Animations.ParentConstraint::GetSourceCountInternal");

		// Token: 0x0400042B RID: 1067
		private static readonly ParentConstraint.get_translationOffsetsDelegate get_translationOffsetsDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_translationOffsetsDelegate>("UnityEngine.Animations.ParentConstraint::get_translationOffsets");

		// Token: 0x0400042C RID: 1068
		private static readonly ParentConstraint.set_translationOffsetsDelegate set_translationOffsetsDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_translationOffsetsDelegate>("UnityEngine.Animations.ParentConstraint::set_translationOffsets");

		// Token: 0x0400042D RID: 1069
		private static readonly ParentConstraint.get_rotationOffsetsDelegate get_rotationOffsetsDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_rotationOffsetsDelegate>("UnityEngine.Animations.ParentConstraint::get_rotationOffsets");

		// Token: 0x0400042E RID: 1070
		private static readonly ParentConstraint.set_rotationOffsetsDelegate set_rotationOffsetsDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_rotationOffsetsDelegate>("UnityEngine.Animations.ParentConstraint::set_rotationOffsets");

		// Token: 0x0400042F RID: 1071
		private static readonly ParentConstraint.get_translationAxisDelegate get_translationAxisDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_translationAxisDelegate>("UnityEngine.Animations.ParentConstraint::get_translationAxis");

		// Token: 0x04000430 RID: 1072
		private static readonly ParentConstraint.set_translationAxisDelegate set_translationAxisDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_translationAxisDelegate>("UnityEngine.Animations.ParentConstraint::set_translationAxis");

		// Token: 0x04000431 RID: 1073
		private static readonly ParentConstraint.get_rotationAxisDelegate get_rotationAxisDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_rotationAxisDelegate>("UnityEngine.Animations.ParentConstraint::get_rotationAxis");

		// Token: 0x04000432 RID: 1074
		private static readonly ParentConstraint.set_rotationAxisDelegate set_rotationAxisDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_rotationAxisDelegate>("UnityEngine.Animations.ParentConstraint::set_rotationAxis");

		// Token: 0x04000433 RID: 1075
		private static readonly ParentConstraint.RemoveSourceInternalDelegate RemoveSourceInternalDelegateField = IL2CPP.ResolveICall<ParentConstraint.RemoveSourceInternalDelegate>("UnityEngine.Animations.ParentConstraint::RemoveSourceInternal");

		// Token: 0x04000434 RID: 1076
		private static readonly ParentConstraint.get_translationAtRest_InjectedDelegate get_translationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_translationAtRest_InjectedDelegate>("UnityEngine.Animations.ParentConstraint::get_translationAtRest_Injected");

		// Token: 0x04000435 RID: 1077
		private static readonly ParentConstraint.set_translationAtRest_InjectedDelegate set_translationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_translationAtRest_InjectedDelegate>("UnityEngine.Animations.ParentConstraint::set_translationAtRest_Injected");

		// Token: 0x04000436 RID: 1078
		private static readonly ParentConstraint.get_rotationAtRest_InjectedDelegate get_rotationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<ParentConstraint.get_rotationAtRest_InjectedDelegate>("UnityEngine.Animations.ParentConstraint::get_rotationAtRest_Injected");

		// Token: 0x04000437 RID: 1079
		private static readonly ParentConstraint.set_rotationAtRest_InjectedDelegate set_rotationAtRest_InjectedDelegateField = IL2CPP.ResolveICall<ParentConstraint.set_rotationAtRest_InjectedDelegate>("UnityEngine.Animations.ParentConstraint::set_rotationAtRest_Injected");

		// Token: 0x04000438 RID: 1080
		private static readonly ParentConstraint.GetTranslationOffsetInternal_InjectedDelegate GetTranslationOffsetInternal_InjectedDelegateField = IL2CPP.ResolveICall<ParentConstraint.GetTranslationOffsetInternal_InjectedDelegate>("UnityEngine.Animations.ParentConstraint::GetTranslationOffsetInternal_Injected");

		// Token: 0x04000439 RID: 1081
		private static readonly ParentConstraint.SetTranslationOffsetInternal_InjectedDelegate SetTranslationOffsetInternal_InjectedDelegateField = IL2CPP.ResolveICall<ParentConstraint.SetTranslationOffsetInternal_InjectedDelegate>("UnityEngine.Animations.ParentConstraint::SetTranslationOffsetInternal_Injected");

		// Token: 0x0400043A RID: 1082
		private static readonly ParentConstraint.GetRotationOffsetInternal_InjectedDelegate GetRotationOffsetInternal_InjectedDelegateField = IL2CPP.ResolveICall<ParentConstraint.GetRotationOffsetInternal_InjectedDelegate>("UnityEngine.Animations.ParentConstraint::GetRotationOffsetInternal_Injected");

		// Token: 0x0400043B RID: 1083
		private static readonly ParentConstraint.SetRotationOffsetInternal_InjectedDelegate SetRotationOffsetInternal_InjectedDelegateField = IL2CPP.ResolveICall<ParentConstraint.SetRotationOffsetInternal_InjectedDelegate>("UnityEngine.Animations.ParentConstraint::SetRotationOffsetInternal_Injected");

		// Token: 0x0200025E RID: 606
		// (Invoke) Token: 0x06000A31 RID: 2609
		private delegate void Internal_CreateDelegate(IntPtr self);

		// Token: 0x0200025F RID: 607
		// (Invoke) Token: 0x06000A33 RID: 2611
		private delegate float get_weightDelegate(IntPtr @this);

		// Token: 0x02000260 RID: 608
		// (Invoke) Token: 0x06000A35 RID: 2613
		private delegate void set_weightDelegate(IntPtr @this, float value);

		// Token: 0x02000261 RID: 609
		// (Invoke) Token: 0x06000A37 RID: 2615
		private delegate bool get_constraintActiveDelegate(IntPtr @this);

		// Token: 0x02000262 RID: 610
		// (Invoke) Token: 0x06000A39 RID: 2617
		private delegate void set_constraintActiveDelegate(IntPtr @this, bool value);

		// Token: 0x02000263 RID: 611
		// (Invoke) Token: 0x06000A3B RID: 2619
		private delegate bool get_lockedDelegate(IntPtr @this);

		// Token: 0x02000264 RID: 612
		// (Invoke) Token: 0x06000A3D RID: 2621
		private delegate void set_lockedDelegate(IntPtr @this, bool value);

		// Token: 0x02000265 RID: 613
		// (Invoke) Token: 0x06000A3F RID: 2623
		private delegate int GetSourceCountInternalDelegate(IntPtr self);

		// Token: 0x02000266 RID: 614
		// (Invoke) Token: 0x06000A41 RID: 2625
		private delegate IntPtr get_translationOffsetsDelegate(IntPtr @this);

		// Token: 0x02000267 RID: 615
		// (Invoke) Token: 0x06000A43 RID: 2627
		private delegate void set_translationOffsetsDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000268 RID: 616
		// (Invoke) Token: 0x06000A45 RID: 2629
		private delegate IntPtr get_rotationOffsetsDelegate(IntPtr @this);

		// Token: 0x02000269 RID: 617
		// (Invoke) Token: 0x06000A47 RID: 2631
		private delegate void set_rotationOffsetsDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200026A RID: 618
		// (Invoke) Token: 0x06000A49 RID: 2633
		private delegate Axis get_translationAxisDelegate(IntPtr @this);

		// Token: 0x0200026B RID: 619
		// (Invoke) Token: 0x06000A4B RID: 2635
		private delegate void set_translationAxisDelegate(IntPtr @this, Axis value);

		// Token: 0x0200026C RID: 620
		// (Invoke) Token: 0x06000A4D RID: 2637
		private delegate Axis get_rotationAxisDelegate(IntPtr @this);

		// Token: 0x0200026D RID: 621
		// (Invoke) Token: 0x06000A4F RID: 2639
		private delegate void set_rotationAxisDelegate(IntPtr @this, Axis value);

		// Token: 0x0200026E RID: 622
		// (Invoke) Token: 0x06000A51 RID: 2641
		private delegate void RemoveSourceInternalDelegate(IntPtr @this, int index);

		// Token: 0x0200026F RID: 623
		// (Invoke) Token: 0x06000A53 RID: 2643
		private delegate void get_translationAtRest_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000270 RID: 624
		// (Invoke) Token: 0x06000A55 RID: 2645
		private delegate void set_translationAtRest_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000271 RID: 625
		// (Invoke) Token: 0x06000A57 RID: 2647
		private delegate void get_rotationAtRest_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000272 RID: 626
		// (Invoke) Token: 0x06000A59 RID: 2649
		private delegate void set_rotationAtRest_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000273 RID: 627
		// (Invoke) Token: 0x06000A5B RID: 2651
		private delegate void GetTranslationOffsetInternal_InjectedDelegate(IntPtr @this, int index, [Out] IntPtr ret);

		// Token: 0x02000274 RID: 628
		// (Invoke) Token: 0x06000A5D RID: 2653
		private delegate void SetTranslationOffsetInternal_InjectedDelegate(IntPtr @this, int index, IntPtr value);

		// Token: 0x02000275 RID: 629
		// (Invoke) Token: 0x06000A5F RID: 2655
		private delegate void GetRotationOffsetInternal_InjectedDelegate(IntPtr @this, int index, [Out] IntPtr ret);

		// Token: 0x02000276 RID: 630
		// (Invoke) Token: 0x06000A61 RID: 2657
		private delegate void SetRotationOffsetInternal_InjectedDelegate(IntPtr @this, int index, IntPtr value);
	}
}
