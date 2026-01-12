using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.Animations
{
	// Token: 0x02000259 RID: 601
	public struct MuscleHandle
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x000110ED File Offset: 0x0000F2ED
		// (set) Token: 0x060009F7 RID: 2551 RVA: 0x000110F5 File Offset: 0x0000F2F5
		public HumanPartDof humanPartDof
		{
			get
			{
				return this.<humanPartDof>k__BackingField;
			}
			set
			{
				this.<humanPartDof>k__BackingField = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x000110FE File Offset: 0x0000F2FE
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x00011106 File Offset: 0x0000F306
		public int dof
		{
			get
			{
				return this.<dof>k__BackingField;
			}
			set
			{
				this.<dof>k__BackingField = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x00011110 File Offset: 0x0000F310
		public string name
		{
			get
			{
				return this.GetName();
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x00011128 File Offset: 0x0000F328
		public static int muscleHandleCount
		{
			get
			{
				return MuscleHandle.GetMuscleHandleCount();
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0001113F File Offset: 0x0000F33F
		public static void GetMuscleHandles([Out] Il2CppStructArray<MuscleHandle> muscleHandles)
		{
			MuscleHandle.GetMuscleHandlesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(muscleHandles));
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00011183 File Offset: 0x0000F383
		public string GetName()
		{
			return MuscleHandle.GetName_Injected(ref this);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0001118B File Offset: 0x0000F38B
		public static int GetMuscleHandleCount()
		{
			return MuscleHandle.GetMuscleHandleCountDelegateField();
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00011198 File Offset: 0x0000F398
		public static string GetName_Injected(ref MuscleHandle _unity_self)
		{
			IntPtr intPtr = MuscleHandle.GetName_InjectedDelegateField(ref _unity_self);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0400041E RID: 1054
		public HumanPartDof <humanPartDof>k__BackingField;

		// Token: 0x0400041F RID: 1055
		public int <dof>k__BackingField;

		// Token: 0x04000420 RID: 1056
		private static readonly MuscleHandle.GetMuscleHandlesDelegate GetMuscleHandlesDelegateField = IL2CPP.ResolveICall<MuscleHandle.GetMuscleHandlesDelegate>("UnityEngine.Animations.MuscleHandle::GetMuscleHandles");

		// Token: 0x04000421 RID: 1057
		private static readonly MuscleHandle.GetMuscleHandleCountDelegate GetMuscleHandleCountDelegateField = IL2CPP.ResolveICall<MuscleHandle.GetMuscleHandleCountDelegate>("UnityEngine.Animations.MuscleHandle::GetMuscleHandleCount");

		// Token: 0x04000422 RID: 1058
		private static readonly MuscleHandle.GetName_InjectedDelegate GetName_InjectedDelegateField = IL2CPP.ResolveICall<MuscleHandle.GetName_InjectedDelegate>("UnityEngine.Animations.MuscleHandle::GetName_Injected");

		// Token: 0x0200025A RID: 602
		// (Invoke) Token: 0x06000A02 RID: 2562
		private delegate void GetMuscleHandlesDelegate([Out] IntPtr muscleHandles);

		// Token: 0x0200025B RID: 603
		// (Invoke) Token: 0x06000A04 RID: 2564
		private delegate int GetMuscleHandleCountDelegate();

		// Token: 0x0200025C RID: 604
		// (Invoke) Token: 0x06000A06 RID: 2566
		private delegate IntPtr GetName_InjectedDelegate(IntPtr _unity_self);
	}
}
