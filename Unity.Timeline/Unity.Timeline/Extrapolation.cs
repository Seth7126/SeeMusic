using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x02000043 RID: 67
	public static class Extrapolation : Object
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x00014F2C File Offset: 0x0001312C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1136392, RefRangeEnd = 1136394, XrefRangeStart = 1136344, XrefRangeEnd = 1136392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CalculateExtrapolationTimes(this TrackAsset asset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Extrapolation.NativeMethodInfoPtr_CalculateExtrapolationTimes_Internal_Static_Void_TrackAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00014F78 File Offset: 0x00013178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136394, XrefRangeEnd = 1136416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<TimelineClip> SortClipsByStartTime(Il2CppReferenceArray<TimelineClip> clips)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clips);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Extrapolation.NativeMethodInfoPtr_SortClipsByStartTime_Private_Static_Il2CppReferenceArray_1_TimelineClip_Il2CppReferenceArray_1_TimelineClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TimelineClip>>(intPtr3) : null;
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00014FD8 File Offset: 0x000131D8
		// Note: this type is marked as 'beforefieldinit'.
		static Extrapolation()
		{
			Il2CppClassPointerStore<Extrapolation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "Extrapolation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Extrapolation>.NativeClassPtr);
			Extrapolation.NativeFieldInfoPtr_kMinExtrapolationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Extrapolation>.NativeClassPtr, "kMinExtrapolationTime");
			Extrapolation.NativeMethodInfoPtr_CalculateExtrapolationTimes_Internal_Static_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extrapolation>.NativeClassPtr, 100663817);
			Extrapolation.NativeMethodInfoPtr_SortClipsByStartTime_Private_Static_Il2CppReferenceArray_1_TimelineClip_Il2CppReferenceArray_1_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extrapolation>.NativeClassPtr, 100663818);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000225C File Offset: 0x0000045C
		public Extrapolation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00015044 File Offset: 0x00013244
		// (set) Token: 0x060003CC RID: 972 RVA: 0x00015062 File Offset: 0x00013262
		public unsafe static double kMinExtrapolationTime
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Extrapolation.NativeFieldInfoPtr_kMinExtrapolationTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Extrapolation.NativeFieldInfoPtr_kMinExtrapolationTime, (void*)(&value));
			}
		}

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_kMinExtrapolationTime;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_CalculateExtrapolationTimes_Internal_Static_Void_TrackAsset_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_SortClipsByStartTime_Private_Static_Il2CppReferenceArray_1_TimelineClip_Il2CppReferenceArray_1_TimelineClip_0;

		// Token: 0x02000044 RID: 68
		[ObfuscatedName("UnityEngine.Timeline.Extrapolation/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique : Object
		{
			// Token: 0x060003CD RID: 973 RVA: 0x00015074 File Offset: 0x00013274
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003CE RID: 974 RVA: 0x000150C0 File Offset: 0x000132C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _SortClipsByStartTime_b__2_0(TimelineClip clip1, TimelineClip clip2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeMethodInfoPtr__SortClipsByStartTime_b__2_0_Internal_Int32_TimelineClip_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003CF RID: 975 RVA: 0x00015140 File Offset: 0x00013340
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique()
			{
				Il2CppClassPointerStore<Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Extrapolation>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr);
				Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr, "<>9");
				Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr, "<>9__2_0");
				Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr, 100663821);
				Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeMethodInfoPtr__SortClipsByStartTime_b__2_0_Internal_Int32_TimelineClip_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr, 100663822);
			}

			// Token: 0x060003D0 RID: 976 RVA: 0x0000225C File Offset: 0x0000045C
			public ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000144 RID: 324
			// (get) Token: 0x060003D1 RID: 977 RVA: 0x000151BC File Offset: 0x000133BC
			// (set) Token: 0x060003D2 RID: 978 RVA: 0x000151E7 File Offset: 0x000133E7
			public unsafe static Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000145 RID: 325
			// (get) Token: 0x060003D3 RID: 979 RVA: 0x000151FC File Offset: 0x000133FC
			// (set) Token: 0x060003D4 RID: 980 RVA: 0x00015227 File Offset: 0x00013427
			public unsafe static Comparison<TimelineClip> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<TimelineClip>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Extrapolation.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002FA RID: 762
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002FB RID: 763
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040002FC RID: 764
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002FD RID: 765
			private static readonly IntPtr NativeMethodInfoPtr__SortClipsByStartTime_b__2_0_Internal_Int32_TimelineClip_TimelineClip_0;
		}
	}
}
