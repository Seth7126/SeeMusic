using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x020001BB RID: 443
	public class HumanTrait
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x0000EA58 File Offset: 0x0000CC58
		public static int MuscleCount
		{
			get
			{
				return HumanTrait.get_MuscleCountDelegateField();
			}
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0000EB43 File Offset: 0x0000CD43
		public static int GetBoneIndexFromMono(int humanId)
		{
			return HumanTrait.GetBoneIndexFromMonoDelegateField(humanId);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0000EB53 File Offset: 0x0000CD53
		public static int GetBoneIndexToMono(int boneIndex)
		{
			return HumanTrait.GetBoneIndexToMonoDelegateField(boneIndex);
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0000EB64 File Offset: 0x0000CD64
		public static Il2CppStringArray MuscleName
		{
			get
			{
				IntPtr intPtr = HumanTrait.get_MuscleNameDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x0000EB93 File Offset: 0x0000CD93
		public static int BoneCount
		{
			get
			{
				return HumanTrait.get_BoneCountDelegateField();
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0000EBA0 File Offset: 0x0000CDA0
		public static Il2CppStringArray BoneName
		{
			get
			{
				IntPtr intPtr = HumanTrait.get_BoneNameDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0000EBD0 File Offset: 0x0000CDD0
		public static int MuscleFromBone(int i, int dofIndex)
		{
			return HumanTrait.Internal_MuscleFromBone(HumanTrait.GetBoneIndexFromMono(i), dofIndex);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0000EBEE File Offset: 0x0000CDEE
		public static int Internal_MuscleFromBone(int i, int dofIndex)
		{
			return HumanTrait.Internal_MuscleFromBoneDelegateField(i, dofIndex);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0000EC04 File Offset: 0x0000CE04
		public static int BoneFromMuscle(int i)
		{
			return HumanTrait.GetBoneIndexToMono(HumanTrait.Internal_BoneFromMuscle(i));
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0000EC21 File Offset: 0x0000CE21
		public static int Internal_BoneFromMuscle(int i)
		{
			return HumanTrait.Internal_BoneFromMuscleDelegateField(i);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0000EC34 File Offset: 0x0000CE34
		public static bool RequiredBone(int i)
		{
			return HumanTrait.Internal_RequiredBone(HumanTrait.GetBoneIndexFromMono(i));
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0000EC51 File Offset: 0x0000CE51
		public static bool Internal_RequiredBone(int i)
		{
			return HumanTrait.Internal_RequiredBoneDelegateField(i);
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0000EC61 File Offset: 0x0000CE61
		public static int RequiredBoneCount
		{
			get
			{
				return HumanTrait.get_RequiredBoneCountDelegateField();
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0000EC6D File Offset: 0x0000CE6D
		public static float GetMuscleDefaultMin(int i)
		{
			return HumanTrait.GetMuscleDefaultMinDelegateField(i);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0000EC7D File Offset: 0x0000CE7D
		public static float GetMuscleDefaultMax(int i)
		{
			return HumanTrait.GetMuscleDefaultMaxDelegateField(i);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0000EC90 File Offset: 0x0000CE90
		public static float GetBoneDefaultHierarchyMass(int i)
		{
			return HumanTrait.Internal_GetBoneHierarchyMass(HumanTrait.GetBoneIndexFromMono(i));
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0000ECB0 File Offset: 0x0000CEB0
		public static int GetParentBone(int i)
		{
			int num = HumanTrait.Internal_GetParent(HumanTrait.GetBoneIndexFromMono(i));
			return (num != -1) ? HumanTrait.GetBoneIndexToMono(num) : (-1);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0000ECDB File Offset: 0x0000CEDB
		public static float Internal_GetBoneHierarchyMass(int i)
		{
			return HumanTrait.Internal_GetBoneHierarchyMassDelegateField(i);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0000ECEB File Offset: 0x0000CEEB
		public static int Internal_GetParent(int i)
		{
			return HumanTrait.Internal_GetParentDelegateField(i);
		}

		// Token: 0x04000352 RID: 850
		private static readonly HumanTrait.get_MuscleCountDelegate get_MuscleCountDelegateField = IL2CPP.ResolveICall<HumanTrait.get_MuscleCountDelegate>("UnityEngine.HumanTrait::get_MuscleCount");

		// Token: 0x04000353 RID: 851
		private static readonly HumanTrait.GetBoneIndexFromMonoDelegate GetBoneIndexFromMonoDelegateField = IL2CPP.ResolveICall<HumanTrait.GetBoneIndexFromMonoDelegate>("UnityEngine.HumanTrait::GetBoneIndexFromMono");

		// Token: 0x04000354 RID: 852
		private static readonly HumanTrait.GetBoneIndexToMonoDelegate GetBoneIndexToMonoDelegateField = IL2CPP.ResolveICall<HumanTrait.GetBoneIndexToMonoDelegate>("UnityEngine.HumanTrait::GetBoneIndexToMono");

		// Token: 0x04000355 RID: 853
		private static readonly HumanTrait.get_MuscleNameDelegate get_MuscleNameDelegateField = IL2CPP.ResolveICall<HumanTrait.get_MuscleNameDelegate>("UnityEngine.HumanTrait::get_MuscleName");

		// Token: 0x04000356 RID: 854
		private static readonly HumanTrait.get_BoneCountDelegate get_BoneCountDelegateField = IL2CPP.ResolveICall<HumanTrait.get_BoneCountDelegate>("UnityEngine.HumanTrait::get_BoneCount");

		// Token: 0x04000357 RID: 855
		private static readonly HumanTrait.get_BoneNameDelegate get_BoneNameDelegateField = IL2CPP.ResolveICall<HumanTrait.get_BoneNameDelegate>("UnityEngine.HumanTrait::get_BoneName");

		// Token: 0x04000358 RID: 856
		private static readonly HumanTrait.Internal_MuscleFromBoneDelegate Internal_MuscleFromBoneDelegateField = IL2CPP.ResolveICall<HumanTrait.Internal_MuscleFromBoneDelegate>("UnityEngine.HumanTrait::Internal_MuscleFromBone");

		// Token: 0x04000359 RID: 857
		private static readonly HumanTrait.Internal_BoneFromMuscleDelegate Internal_BoneFromMuscleDelegateField = IL2CPP.ResolveICall<HumanTrait.Internal_BoneFromMuscleDelegate>("UnityEngine.HumanTrait::Internal_BoneFromMuscle");

		// Token: 0x0400035A RID: 858
		private static readonly HumanTrait.Internal_RequiredBoneDelegate Internal_RequiredBoneDelegateField = IL2CPP.ResolveICall<HumanTrait.Internal_RequiredBoneDelegate>("UnityEngine.HumanTrait::Internal_RequiredBone");

		// Token: 0x0400035B RID: 859
		private static readonly HumanTrait.get_RequiredBoneCountDelegate get_RequiredBoneCountDelegateField = IL2CPP.ResolveICall<HumanTrait.get_RequiredBoneCountDelegate>("UnityEngine.HumanTrait::get_RequiredBoneCount");

		// Token: 0x0400035C RID: 860
		private static readonly HumanTrait.GetMuscleDefaultMinDelegate GetMuscleDefaultMinDelegateField = IL2CPP.ResolveICall<HumanTrait.GetMuscleDefaultMinDelegate>("UnityEngine.HumanTrait::GetMuscleDefaultMin");

		// Token: 0x0400035D RID: 861
		private static readonly HumanTrait.GetMuscleDefaultMaxDelegate GetMuscleDefaultMaxDelegateField = IL2CPP.ResolveICall<HumanTrait.GetMuscleDefaultMaxDelegate>("UnityEngine.HumanTrait::GetMuscleDefaultMax");

		// Token: 0x0400035E RID: 862
		private static readonly HumanTrait.Internal_GetBoneHierarchyMassDelegate Internal_GetBoneHierarchyMassDelegateField = IL2CPP.ResolveICall<HumanTrait.Internal_GetBoneHierarchyMassDelegate>("UnityEngine.HumanTrait::Internal_GetBoneHierarchyMass");

		// Token: 0x0400035F RID: 863
		private static readonly HumanTrait.Internal_GetParentDelegate Internal_GetParentDelegateField = IL2CPP.ResolveICall<HumanTrait.Internal_GetParentDelegate>("UnityEngine.HumanTrait::Internal_GetParent");

		// Token: 0x020001BC RID: 444
		// (Invoke) Token: 0x060007C3 RID: 1987
		private delegate int get_MuscleCountDelegate();

		// Token: 0x020001BD RID: 445
		// (Invoke) Token: 0x060007C5 RID: 1989
		private delegate int GetBoneIndexFromMonoDelegate(int humanId);

		// Token: 0x020001BE RID: 446
		// (Invoke) Token: 0x060007C7 RID: 1991
		private delegate int GetBoneIndexToMonoDelegate(int boneIndex);

		// Token: 0x020001BF RID: 447
		// (Invoke) Token: 0x060007C9 RID: 1993
		private delegate IntPtr get_MuscleNameDelegate();

		// Token: 0x020001C0 RID: 448
		// (Invoke) Token: 0x060007CB RID: 1995
		private delegate int get_BoneCountDelegate();

		// Token: 0x020001C1 RID: 449
		// (Invoke) Token: 0x060007CD RID: 1997
		private delegate IntPtr get_BoneNameDelegate();

		// Token: 0x020001C2 RID: 450
		// (Invoke) Token: 0x060007CF RID: 1999
		private delegate int Internal_MuscleFromBoneDelegate(int i, int dofIndex);

		// Token: 0x020001C3 RID: 451
		// (Invoke) Token: 0x060007D1 RID: 2001
		private delegate int Internal_BoneFromMuscleDelegate(int i);

		// Token: 0x020001C4 RID: 452
		// (Invoke) Token: 0x060007D3 RID: 2003
		private delegate bool Internal_RequiredBoneDelegate(int i);

		// Token: 0x020001C5 RID: 453
		// (Invoke) Token: 0x060007D5 RID: 2005
		private delegate int get_RequiredBoneCountDelegate();

		// Token: 0x020001C6 RID: 454
		// (Invoke) Token: 0x060007D7 RID: 2007
		private delegate float GetMuscleDefaultMinDelegate(int i);

		// Token: 0x020001C7 RID: 455
		// (Invoke) Token: 0x060007D9 RID: 2009
		private delegate float GetMuscleDefaultMaxDelegate(int i);

		// Token: 0x020001C8 RID: 456
		// (Invoke) Token: 0x060007DB RID: 2011
		private delegate float Internal_GetBoneHierarchyMassDelegate(int i);

		// Token: 0x020001C9 RID: 457
		// (Invoke) Token: 0x060007DD RID: 2013
		private delegate int Internal_GetParentDelegate(int i);
	}
}
