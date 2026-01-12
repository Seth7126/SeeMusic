using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000DA RID: 218
	public sealed class AvatarMask : Object
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x00008140 File Offset: 0x00006340
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166875, RefRangeEnd = 1166876, XrefRangeStart = 1166873, XrefRangeEnd = 1166875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetHumanoidBodyPartActive(AvatarMaskBodyPart index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AvatarMask.NativeMethodInfoPtr_GetHumanoidBodyPartActive_Public_Boolean_AvatarMaskBodyPart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x000081A4 File Offset: 0x000063A4
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0000846E File Offset: 0x0000666E
		public unsafe int transformCount
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1166878, RefRangeEnd = 1166880, XrefRangeStart = 1166876, XrefRangeEnd = 1166878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AvatarMask.NativeMethodInfoPtr_get_transformCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				AvatarMask.set_transformCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000081F4 File Offset: 0x000063F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1166882, RefRangeEnd = 1166884, XrefRangeStart = 1166880, XrefRangeEnd = 1166882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTransformPath(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AvatarMask.NativeMethodInfoPtr_GetTransformPath_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00008254 File Offset: 0x00006454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166884, XrefRangeEnd = 1166886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetTransformWeight(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AvatarMask.NativeMethodInfoPtr_GetTransformWeight_Private_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x000082B8 File Offset: 0x000064B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1166888, RefRangeEnd = 1166890, XrefRangeStart = 1166886, XrefRangeEnd = 1166888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetTransformActive(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AvatarMask.NativeMethodInfoPtr_GetTransformActive_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000831C File Offset: 0x0000651C
		// Note: this type is marked as 'beforefieldinit'.
		static AvatarMask()
		{
			Il2CppClassPointerStore<AvatarMask>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "AvatarMask");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AvatarMask>.NativeClassPtr);
			AvatarMask.NativeMethodInfoPtr_GetHumanoidBodyPartActive_Public_Boolean_AvatarMaskBodyPart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AvatarMask>.NativeClassPtr, 100663349);
			AvatarMask.NativeMethodInfoPtr_get_transformCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AvatarMask>.NativeClassPtr, 100663350);
			AvatarMask.NativeMethodInfoPtr_GetTransformPath_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AvatarMask>.NativeClassPtr, 100663351);
			AvatarMask.NativeMethodInfoPtr_GetTransformWeight_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AvatarMask>.NativeClassPtr, 100663352);
			AvatarMask.NativeMethodInfoPtr_GetTransformActive_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AvatarMask>.NativeClassPtr, 100663353);
			AvatarMask.Internal_CreateDelegateField = IL2CPP.ResolveICall<AvatarMask.Internal_CreateDelegate>("UnityEngine.AvatarMask::Internal_Create");
			AvatarMask.SetHumanoidBodyPartActiveDelegateField = IL2CPP.ResolveICall<AvatarMask.SetHumanoidBodyPartActiveDelegate>("UnityEngine.AvatarMask::SetHumanoidBodyPartActive");
			AvatarMask.set_transformCountDelegateField = IL2CPP.ResolveICall<AvatarMask.set_transformCountDelegate>("UnityEngine.AvatarMask::set_transformCount");
			AvatarMask.AddTransformPathDelegateField = IL2CPP.ResolveICall<AvatarMask.AddTransformPathDelegate>("UnityEngine.AvatarMask::AddTransformPath");
			AvatarMask.RemoveTransformPathDelegateField = IL2CPP.ResolveICall<AvatarMask.RemoveTransformPathDelegate>("UnityEngine.AvatarMask::RemoveTransformPath");
			AvatarMask.SetTransformPathDelegateField = IL2CPP.ResolveICall<AvatarMask.SetTransformPathDelegate>("UnityEngine.AvatarMask::SetTransformPath");
			AvatarMask.SetTransformWeightDelegateField = IL2CPP.ResolveICall<AvatarMask.SetTransformWeightDelegate>("UnityEngine.AvatarMask::SetTransformWeight");
			AvatarMask.get_hasFeetIKDelegateField = IL2CPP.ResolveICall<AvatarMask.get_hasFeetIKDelegate>("UnityEngine.AvatarMask::get_hasFeetIK");
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000072CE File Offset: 0x000054CE
		public AvatarMask(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00008428 File Offset: 0x00006628
		public static void Internal_Create(AvatarMask self)
		{
			AvatarMask.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00008440 File Offset: 0x00006640
		public int humanoidBodyPartCount
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00008454 File Offset: 0x00006654
		public void SetHumanoidBodyPartActive(AvatarMaskBodyPart index, bool value)
		{
			AvatarMask.SetHumanoidBodyPartActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, value);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00008484 File Offset: 0x00006684
		public void AddTransformPath(Transform transform)
		{
			this.AddTransformPath(transform, true);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00008490 File Offset: 0x00006690
		public void AddTransformPath(Transform transform, bool recursive)
		{
			AvatarMask.AddTransformPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(transform), recursive);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000084AF File Offset: 0x000066AF
		public void RemoveTransformPath(Transform transform)
		{
			this.RemoveTransformPath(transform, true);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000084BB File Offset: 0x000066BB
		public void RemoveTransformPath(Transform transform, bool recursive)
		{
			AvatarMask.RemoveTransformPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(transform), recursive);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000084DA File Offset: 0x000066DA
		public void SetTransformPath(int index, string path)
		{
			AvatarMask.SetTransformPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, IL2CPP.ManagedStringToIl2Cpp(path));
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x000084F9 File Offset: 0x000066F9
		public void SetTransformWeight(int index, float weight)
		{
			AvatarMask.SetTransformWeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, weight);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00008513 File Offset: 0x00006713
		public void SetTransformActive(int index, bool value)
		{
			this.SetTransformWeight(index, value ? 1f : 0f);
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000852D File Offset: 0x0000672D
		public bool hasFeetIK
		{
			get
			{
				return AvatarMask.get_hasFeetIKDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00008540 File Offset: 0x00006740
		public void Copy(AvatarMask other)
		{
			for (AvatarMaskBodyPart avatarMaskBodyPart = AvatarMaskBodyPart.Root; avatarMaskBodyPart < AvatarMaskBodyPart.LastBodyPart; avatarMaskBodyPart++)
			{
				this.SetHumanoidBodyPartActive(avatarMaskBodyPart, other.GetHumanoidBodyPartActive(avatarMaskBodyPart));
			}
			this.transformCount = other.transformCount;
			for (int i = 0; i < other.transformCount; i++)
			{
				this.SetTransformPath(i, other.GetTransformPath(i));
				this.SetTransformActive(i, other.GetTransformActive(i));
			}
		}

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_GetHumanoidBodyPartActive_Public_Boolean_AvatarMaskBodyPart_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_get_transformCount_Public_get_Int32_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_GetTransformPath_Public_String_Int32_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_GetTransformWeight_Private_Single_Int32_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_GetTransformActive_Public_Boolean_Int32_0;

		// Token: 0x04000169 RID: 361
		private static readonly AvatarMask.Internal_CreateDelegate Internal_CreateDelegateField;

		// Token: 0x0400016A RID: 362
		private static readonly AvatarMask.SetHumanoidBodyPartActiveDelegate SetHumanoidBodyPartActiveDelegateField;

		// Token: 0x0400016B RID: 363
		private static readonly AvatarMask.set_transformCountDelegate set_transformCountDelegateField;

		// Token: 0x0400016C RID: 364
		private static readonly AvatarMask.AddTransformPathDelegate AddTransformPathDelegateField;

		// Token: 0x0400016D RID: 365
		private static readonly AvatarMask.RemoveTransformPathDelegate RemoveTransformPathDelegateField;

		// Token: 0x0400016E RID: 366
		private static readonly AvatarMask.SetTransformPathDelegate SetTransformPathDelegateField;

		// Token: 0x0400016F RID: 367
		private static readonly AvatarMask.SetTransformWeightDelegate SetTransformWeightDelegateField;

		// Token: 0x04000170 RID: 368
		private static readonly AvatarMask.get_hasFeetIKDelegate get_hasFeetIKDelegateField;

		// Token: 0x020000DB RID: 219
		// (Invoke) Token: 0x060003E6 RID: 998
		private delegate void Internal_CreateDelegate(IntPtr self);

		// Token: 0x020000DC RID: 220
		// (Invoke) Token: 0x060003E8 RID: 1000
		private delegate void SetHumanoidBodyPartActiveDelegate(IntPtr @this, AvatarMaskBodyPart index, bool value);

		// Token: 0x020000DD RID: 221
		// (Invoke) Token: 0x060003EA RID: 1002
		private delegate void set_transformCountDelegate(IntPtr @this, int value);

		// Token: 0x020000DE RID: 222
		// (Invoke) Token: 0x060003EC RID: 1004
		private delegate void AddTransformPathDelegate(IntPtr @this, IntPtr transform, bool recursive);

		// Token: 0x020000DF RID: 223
		// (Invoke) Token: 0x060003EE RID: 1006
		private delegate void RemoveTransformPathDelegate(IntPtr @this, IntPtr transform, bool recursive);

		// Token: 0x020000E0 RID: 224
		// (Invoke) Token: 0x060003F0 RID: 1008
		private delegate void SetTransformPathDelegate(IntPtr @this, int index, IntPtr path);

		// Token: 0x020000E1 RID: 225
		// (Invoke) Token: 0x060003F2 RID: 1010
		private delegate void SetTransformWeightDelegate(IntPtr @this, int index, float weight);

		// Token: 0x020000E2 RID: 226
		// (Invoke) Token: 0x060003F4 RID: 1012
		private delegate bool get_hasFeetIKDelegate(IntPtr @this);
	}
}
