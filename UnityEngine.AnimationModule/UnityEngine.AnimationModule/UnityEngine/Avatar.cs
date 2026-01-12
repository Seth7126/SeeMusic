using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000CA RID: 202
	public class Avatar : Object
	{
		// Token: 0x0600034C RID: 844 RVA: 0x000070C4 File Offset: 0x000052C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166864, XrefRangeEnd = 1166868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Avatar()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Avatar>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Avatar.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00007110 File Offset: 0x00005310
		public unsafe HumanDescription humanDescription
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1166870, RefRangeEnd = 1166871, XrefRangeStart = 1166868, XrefRangeEnd = 1166870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Avatar.NativeMethodInfoPtr_get_humanDescription_Public_get_HumanDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new HumanDescription(intPtr);
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000715C File Offset: 0x0000535C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166871, XrefRangeEnd = 1166873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_humanDescription_Injected(out HumanDescription ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Avatar.NativeMethodInfoPtr_get_humanDescription_Injected_Private_Void_byref_HumanDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				ret = ((intPtr4 == 0) ? null : new HumanDescription(intPtr4));
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000071CC File Offset: 0x000053CC
		// Note: this type is marked as 'beforefieldinit'.
		static Avatar()
		{
			Il2CppClassPointerStore<Avatar>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "Avatar");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Avatar>.NativeClassPtr);
			Avatar.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Avatar>.NativeClassPtr, 100663346);
			Avatar.NativeMethodInfoPtr_get_humanDescription_Public_get_HumanDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Avatar>.NativeClassPtr, 100663347);
			Avatar.NativeMethodInfoPtr_get_humanDescription_Injected_Private_Void_byref_HumanDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Avatar>.NativeClassPtr, 100663348);
			Avatar.get_isValidDelegateField = IL2CPP.ResolveICall<Avatar.get_isValidDelegate>("UnityEngine.Avatar::get_isValid");
			Avatar.get_isHumanDelegateField = IL2CPP.ResolveICall<Avatar.get_isHumanDelegate>("UnityEngine.Avatar::get_isHuman");
			Avatar.SetMuscleMinMaxDelegateField = IL2CPP.ResolveICall<Avatar.SetMuscleMinMaxDelegate>("UnityEngine.Avatar::SetMuscleMinMax");
			Avatar.SetParameterDelegateField = IL2CPP.ResolveICall<Avatar.SetParameterDelegate>("UnityEngine.Avatar::SetParameter");
			Avatar.Internal_GetAxisLengthDelegateField = IL2CPP.ResolveICall<Avatar.Internal_GetAxisLengthDelegate>("UnityEngine.Avatar::Internal_GetAxisLength");
			Avatar.Internal_GetPreRotation_InjectedDelegateField = IL2CPP.ResolveICall<Avatar.Internal_GetPreRotation_InjectedDelegate>("UnityEngine.Avatar::Internal_GetPreRotation_Injected");
			Avatar.Internal_GetPostRotation_InjectedDelegateField = IL2CPP.ResolveICall<Avatar.Internal_GetPostRotation_InjectedDelegate>("UnityEngine.Avatar::Internal_GetPostRotation_Injected");
			Avatar.Internal_GetZYPostQ_InjectedDelegateField = IL2CPP.ResolveICall<Avatar.Internal_GetZYPostQ_InjectedDelegate>("UnityEngine.Avatar::Internal_GetZYPostQ_Injected");
			Avatar.Internal_GetZYRoll_InjectedDelegateField = IL2CPP.ResolveICall<Avatar.Internal_GetZYRoll_InjectedDelegate>("UnityEngine.Avatar::Internal_GetZYRoll_Injected");
			Avatar.Internal_GetLimitSign_InjectedDelegateField = IL2CPP.ResolveICall<Avatar.Internal_GetLimitSign_InjectedDelegate>("UnityEngine.Avatar::Internal_GetLimitSign_Injected");
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000072CE File Offset: 0x000054CE
		public Avatar(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000351 RID: 849 RVA: 0x000072D7 File Offset: 0x000054D7
		public bool isValid
		{
			get
			{
				return Avatar.get_isValidDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000352 RID: 850 RVA: 0x000072E9 File Offset: 0x000054E9
		public bool isHuman
		{
			get
			{
				return Avatar.get_isHumanDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x000072FB File Offset: 0x000054FB
		public void SetMuscleMinMax(int muscleId, float min, float max)
		{
			Avatar.SetMuscleMinMaxDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), muscleId, min, max);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00007319 File Offset: 0x00005519
		public void SetParameter(int parameterId, float value)
		{
			Avatar.SetParameterDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), parameterId, value);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00007334 File Offset: 0x00005534
		public float GetAxisLength(int humanId)
		{
			return this.Internal_GetAxisLength(HumanTrait.GetBoneIndexFromMono(humanId));
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00007354 File Offset: 0x00005554
		public Quaternion GetPreRotation(int humanId)
		{
			return this.Internal_GetPreRotation(HumanTrait.GetBoneIndexFromMono(humanId));
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00007374 File Offset: 0x00005574
		public Quaternion GetPostRotation(int humanId)
		{
			return this.Internal_GetPostRotation(HumanTrait.GetBoneIndexFromMono(humanId));
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00007394 File Offset: 0x00005594
		public Quaternion GetZYPostQ(int humanId, Quaternion parentQ, Quaternion q)
		{
			return this.Internal_GetZYPostQ(HumanTrait.GetBoneIndexFromMono(humanId), parentQ, q);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x000073B4 File Offset: 0x000055B4
		public Quaternion GetZYRoll(int humanId, Vector3 uvw)
		{
			return this.Internal_GetZYRoll(HumanTrait.GetBoneIndexFromMono(humanId), uvw);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000073D4 File Offset: 0x000055D4
		public Vector3 GetLimitSign(int humanId)
		{
			return this.Internal_GetLimitSign(HumanTrait.GetBoneIndexFromMono(humanId));
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000073F2 File Offset: 0x000055F2
		public float Internal_GetAxisLength(int humanId)
		{
			return Avatar.Internal_GetAxisLengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), humanId);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00007408 File Offset: 0x00005608
		public Quaternion Internal_GetPreRotation(int humanId)
		{
			Quaternion quaternion;
			this.Internal_GetPreRotation_Injected(humanId, out quaternion);
			return quaternion;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00007420 File Offset: 0x00005620
		public Quaternion Internal_GetPostRotation(int humanId)
		{
			Quaternion quaternion;
			this.Internal_GetPostRotation_Injected(humanId, out quaternion);
			return quaternion;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00007438 File Offset: 0x00005638
		public Quaternion Internal_GetZYPostQ(int humanId, Quaternion parentQ, Quaternion q)
		{
			Quaternion quaternion;
			this.Internal_GetZYPostQ_Injected(humanId, ref parentQ, ref q, out quaternion);
			return quaternion;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00007454 File Offset: 0x00005654
		public Quaternion Internal_GetZYRoll(int humanId, Vector3 uvw)
		{
			Quaternion quaternion;
			this.Internal_GetZYRoll_Injected(humanId, ref uvw, out quaternion);
			return quaternion;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00007470 File Offset: 0x00005670
		public Vector3 Internal_GetLimitSign(int humanId)
		{
			Vector3 vector;
			this.Internal_GetLimitSign_Injected(humanId, out vector);
			return vector;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00007487 File Offset: 0x00005687
		public void Internal_GetPreRotation_Injected(int humanId, out Quaternion ret)
		{
			Avatar.Internal_GetPreRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), humanId, out ret);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000074A1 File Offset: 0x000056A1
		public void Internal_GetPostRotation_Injected(int humanId, out Quaternion ret)
		{
			Avatar.Internal_GetPostRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), humanId, out ret);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000074BB File Offset: 0x000056BB
		public void Internal_GetZYPostQ_Injected(int humanId, ref Quaternion parentQ, ref Quaternion q, out Quaternion ret)
		{
			Avatar.Internal_GetZYPostQ_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), humanId, ref parentQ, ref q, out ret);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000074DD File Offset: 0x000056DD
		public void Internal_GetZYRoll_Injected(int humanId, ref Vector3 uvw, out Quaternion ret)
		{
			Avatar.Internal_GetZYRoll_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), humanId, ref uvw, out ret);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x000074FB File Offset: 0x000056FB
		public void Internal_GetLimitSign_Injected(int humanId, out Vector3 ret)
		{
			Avatar.Internal_GetLimitSign_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), humanId, out ret);
		}

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_get_humanDescription_Public_get_HumanDescription_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_get_humanDescription_Injected_Private_Void_byref_HumanDescription_0;

		// Token: 0x0400012B RID: 299
		private static readonly Avatar.get_isValidDelegate get_isValidDelegateField;

		// Token: 0x0400012C RID: 300
		private static readonly Avatar.get_isHumanDelegate get_isHumanDelegateField;

		// Token: 0x0400012D RID: 301
		private static readonly Avatar.SetMuscleMinMaxDelegate SetMuscleMinMaxDelegateField;

		// Token: 0x0400012E RID: 302
		private static readonly Avatar.SetParameterDelegate SetParameterDelegateField;

		// Token: 0x0400012F RID: 303
		private static readonly Avatar.Internal_GetAxisLengthDelegate Internal_GetAxisLengthDelegateField;

		// Token: 0x04000130 RID: 304
		private static readonly Avatar.Internal_GetPreRotation_InjectedDelegate Internal_GetPreRotation_InjectedDelegateField;

		// Token: 0x04000131 RID: 305
		private static readonly Avatar.Internal_GetPostRotation_InjectedDelegate Internal_GetPostRotation_InjectedDelegateField;

		// Token: 0x04000132 RID: 306
		private static readonly Avatar.Internal_GetZYPostQ_InjectedDelegate Internal_GetZYPostQ_InjectedDelegateField;

		// Token: 0x04000133 RID: 307
		private static readonly Avatar.Internal_GetZYRoll_InjectedDelegate Internal_GetZYRoll_InjectedDelegateField;

		// Token: 0x04000134 RID: 308
		private static readonly Avatar.Internal_GetLimitSign_InjectedDelegate Internal_GetLimitSign_InjectedDelegateField;

		// Token: 0x020000CB RID: 203
		// (Invoke) Token: 0x06000367 RID: 871
		private delegate bool get_isValidDelegate(IntPtr @this);

		// Token: 0x020000CC RID: 204
		// (Invoke) Token: 0x06000369 RID: 873
		private delegate bool get_isHumanDelegate(IntPtr @this);

		// Token: 0x020000CD RID: 205
		// (Invoke) Token: 0x0600036B RID: 875
		private delegate void SetMuscleMinMaxDelegate(IntPtr @this, int muscleId, float min, float max);

		// Token: 0x020000CE RID: 206
		// (Invoke) Token: 0x0600036D RID: 877
		private delegate void SetParameterDelegate(IntPtr @this, int parameterId, float value);

		// Token: 0x020000CF RID: 207
		// (Invoke) Token: 0x0600036F RID: 879
		private delegate float Internal_GetAxisLengthDelegate(IntPtr @this, int humanId);

		// Token: 0x020000D0 RID: 208
		// (Invoke) Token: 0x06000371 RID: 881
		private delegate void Internal_GetPreRotation_InjectedDelegate(IntPtr @this, int humanId, [Out] IntPtr ret);

		// Token: 0x020000D1 RID: 209
		// (Invoke) Token: 0x06000373 RID: 883
		private delegate void Internal_GetPostRotation_InjectedDelegate(IntPtr @this, int humanId, [Out] IntPtr ret);

		// Token: 0x020000D2 RID: 210
		// (Invoke) Token: 0x06000375 RID: 885
		private delegate void Internal_GetZYPostQ_InjectedDelegate(IntPtr @this, int humanId, IntPtr parentQ, IntPtr q, [Out] IntPtr ret);

		// Token: 0x020000D3 RID: 211
		// (Invoke) Token: 0x06000377 RID: 887
		private delegate void Internal_GetZYRoll_InjectedDelegate(IntPtr @this, int humanId, IntPtr uvw, [Out] IntPtr ret);

		// Token: 0x020000D4 RID: 212
		// (Invoke) Token: 0x06000379 RID: 889
		private delegate void Internal_GetLimitSign_InjectedDelegate(IntPtr @this, int humanId, [Out] IntPtr ret);
	}
}
