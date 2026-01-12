using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000117 RID: 279
	public static class MathF : Object
	{
		// Token: 0x06000E8F RID: 3727 RVA: 0x000576D0 File Offset: 0x000558D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236025, XrefRangeEnd = 1236028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Abs(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MathF.NativeMethodInfoPtr_Abs_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00057724 File Offset: 0x00055924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236028, XrefRangeEnd = 1236029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Floor(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MathF.NativeMethodInfoPtr_Floor_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00057778 File Offset: 0x00055978
		[CallerCount(0)]
		public unsafe static float Sqrt(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MathF.NativeMethodInfoPtr_Sqrt_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x000577CC File Offset: 0x000559CC
		// Note: this type is marked as 'beforefieldinit'.
		static MathF()
		{
			Il2CppClassPointerStore<MathF>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MathF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MathF>.NativeClassPtr);
			MathF.NativeFieldInfoPtr_roundPower10Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MathF>.NativeClassPtr, "roundPower10Single");
			MathF.NativeFieldInfoPtr_singleRoundLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MathF>.NativeClassPtr, "singleRoundLimit");
			MathF.NativeMethodInfoPtr_Abs_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MathF>.NativeClassPtr, 100665527);
			MathF.NativeMethodInfoPtr_Floor_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MathF>.NativeClassPtr, 100665528);
			MathF.NativeMethodInfoPtr_Sqrt_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MathF>.NativeClassPtr, 100665529);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x0000215C File Offset: 0x0000035C
		public MathF(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x00057860 File Offset: 0x00055A60
		// (set) Token: 0x06000E95 RID: 3733 RVA: 0x0005788B File Offset: 0x00055A8B
		public unsafe static Il2CppStructArray<float> roundPower10Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MathF.NativeFieldInfoPtr_roundPower10Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MathF.NativeFieldInfoPtr_roundPower10Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x000578A0 File Offset: 0x00055AA0
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x000578BE File Offset: 0x00055ABE
		public unsafe static float singleRoundLimit
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(MathF.NativeFieldInfoPtr_singleRoundLimit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MathF.NativeFieldInfoPtr_singleRoundLimit, (void*)(&value));
			}
		}

		// Token: 0x04000D8B RID: 3467
		private static readonly IntPtr NativeFieldInfoPtr_roundPower10Single;

		// Token: 0x04000D8C RID: 3468
		private static readonly IntPtr NativeFieldInfoPtr_singleRoundLimit;

		// Token: 0x04000D8D RID: 3469
		private static readonly IntPtr NativeMethodInfoPtr_Abs_Public_Static_Single_Single_0;

		// Token: 0x04000D8E RID: 3470
		private static readonly IntPtr NativeMethodInfoPtr_Floor_Public_Static_Single_Single_0;

		// Token: 0x04000D8F RID: 3471
		private static readonly IntPtr NativeMethodInfoPtr_Sqrt_Public_Static_Single_Single_0;
	}
}
