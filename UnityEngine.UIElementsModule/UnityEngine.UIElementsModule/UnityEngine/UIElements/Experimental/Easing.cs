using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x02000378 RID: 888
	public static class Easing : Object
	{
		// Token: 0x06002FCA RID: 12234 RVA: 0x000E0330 File Offset: 0x000DE530
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 328383, RefRangeEnd = 328387, XrefRangeStart = 328383, XrefRangeEnd = 328387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Linear(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_Linear_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x000E0384 File Offset: 0x000DE584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676644, RefRangeEnd = 676645, XrefRangeStart = 676643, XrefRangeEnd = 676644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InSine(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InSine_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x000E03D8 File Offset: 0x000DE5D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676646, RefRangeEnd = 676647, XrefRangeStart = 676645, XrefRangeEnd = 676646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OutSine(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_OutSine_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x000E042C File Offset: 0x000DE62C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676648, RefRangeEnd = 676649, XrefRangeStart = 676647, XrefRangeEnd = 676648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InOutSine(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InOutSine_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x000E0480 File Offset: 0x000DE680
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676649, RefRangeEnd = 676650, XrefRangeStart = 676649, XrefRangeEnd = 676649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InQuad(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InQuad_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x000E04D4 File Offset: 0x000DE6D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676650, RefRangeEnd = 676651, XrefRangeStart = 676650, XrefRangeEnd = 676650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OutQuad(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_OutQuad_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x000E0528 File Offset: 0x000DE728
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676651, RefRangeEnd = 676652, XrefRangeStart = 676651, XrefRangeEnd = 676651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InOutQuad(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InOutQuad_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x000E057C File Offset: 0x000DE77C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676653, RefRangeEnd = 676654, XrefRangeStart = 676652, XrefRangeEnd = 676653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InCubic(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InCubic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x000E05D0 File Offset: 0x000DE7D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676655, RefRangeEnd = 676656, XrefRangeStart = 676654, XrefRangeEnd = 676655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OutCubic(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_OutCubic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x000E0624 File Offset: 0x000DE824
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676657, RefRangeEnd = 676658, XrefRangeStart = 676656, XrefRangeEnd = 676657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InOutCubic(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InOutCubic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x000E0678 File Offset: 0x000DE878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676658, XrefRangeEnd = 676659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InPower(float t, int power)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InPower_Public_Static_Single_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x000E06E0 File Offset: 0x000DE8E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676659, XrefRangeEnd = 676660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OutPower(float t, int power)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_OutPower_Public_Static_Single_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x000E0748 File Offset: 0x000DE948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676660, XrefRangeEnd = 676661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InOutPower(float t, int power)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InOutPower_Public_Static_Single_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x000E07B0 File Offset: 0x000DE9B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676661, RefRangeEnd = 676662, XrefRangeStart = 676661, XrefRangeEnd = 676661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InBounce(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InBounce_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x000E0804 File Offset: 0x000DEA04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676662, RefRangeEnd = 676663, XrefRangeStart = 676662, XrefRangeEnd = 676662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OutBounce(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_OutBounce_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x000E0858 File Offset: 0x000DEA58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676663, RefRangeEnd = 676664, XrefRangeStart = 676663, XrefRangeEnd = 676663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InOutBounce(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InOutBounce_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x000E08AC File Offset: 0x000DEAAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676666, RefRangeEnd = 676667, XrefRangeStart = 676664, XrefRangeEnd = 676666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InElastic(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InElastic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x000E0900 File Offset: 0x000DEB00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676667, RefRangeEnd = 676668, XrefRangeStart = 676667, XrefRangeEnd = 676667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OutElastic(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_OutElastic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x000E0954 File Offset: 0x000DEB54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676673, RefRangeEnd = 676674, XrefRangeStart = 676668, XrefRangeEnd = 676673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InOutElastic(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InOutElastic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x000E09A8 File Offset: 0x000DEBA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676674, RefRangeEnd = 676675, XrefRangeStart = 676674, XrefRangeEnd = 676674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InBack(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InBack_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x000E09FC File Offset: 0x000DEBFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676675, RefRangeEnd = 676676, XrefRangeStart = 676675, XrefRangeEnd = 676675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OutBack(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_OutBack_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x000E0A50 File Offset: 0x000DEC50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676676, RefRangeEnd = 676677, XrefRangeStart = 676676, XrefRangeEnd = 676676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InOutBack(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InOutBack_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x000E0AA4 File Offset: 0x000DECA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676677, RefRangeEnd = 676678, XrefRangeStart = 676677, XrefRangeEnd = 676677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InCirc(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InCirc_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x000E0AF8 File Offset: 0x000DECF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676678, RefRangeEnd = 676679, XrefRangeStart = 676678, XrefRangeEnd = 676678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OutCirc(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_OutCirc_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x000E0B4C File Offset: 0x000DED4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676679, RefRangeEnd = 676680, XrefRangeStart = 676679, XrefRangeEnd = 676679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float InOutCirc(float t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Easing.NativeMethodInfoPtr_InOutCirc_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x000E0BA0 File Offset: 0x000DEDA0
		// Note: this type is marked as 'beforefieldinit'.
		static Easing()
		{
			Il2CppClassPointerStore<Easing>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.Experimental", "Easing");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Easing>.NativeClassPtr);
			Easing.NativeMethodInfoPtr_Linear_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668693);
			Easing.NativeMethodInfoPtr_InSine_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668694);
			Easing.NativeMethodInfoPtr_OutSine_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668695);
			Easing.NativeMethodInfoPtr_InOutSine_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668696);
			Easing.NativeMethodInfoPtr_InQuad_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668697);
			Easing.NativeMethodInfoPtr_OutQuad_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668698);
			Easing.NativeMethodInfoPtr_InOutQuad_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668699);
			Easing.NativeMethodInfoPtr_InCubic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668700);
			Easing.NativeMethodInfoPtr_OutCubic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668701);
			Easing.NativeMethodInfoPtr_InOutCubic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668702);
			Easing.NativeMethodInfoPtr_InPower_Public_Static_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668703);
			Easing.NativeMethodInfoPtr_OutPower_Public_Static_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668704);
			Easing.NativeMethodInfoPtr_InOutPower_Public_Static_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668705);
			Easing.NativeMethodInfoPtr_InBounce_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668706);
			Easing.NativeMethodInfoPtr_OutBounce_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668707);
			Easing.NativeMethodInfoPtr_InOutBounce_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668708);
			Easing.NativeMethodInfoPtr_InElastic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668709);
			Easing.NativeMethodInfoPtr_OutElastic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668710);
			Easing.NativeMethodInfoPtr_InOutElastic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668711);
			Easing.NativeMethodInfoPtr_InBack_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668712);
			Easing.NativeMethodInfoPtr_OutBack_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668713);
			Easing.NativeMethodInfoPtr_InOutBack_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668714);
			Easing.NativeMethodInfoPtr_InCirc_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668715);
			Easing.NativeMethodInfoPtr_OutCirc_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668716);
			Easing.NativeMethodInfoPtr_InOutCirc_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Easing>.NativeClassPtr, 100668717);
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x000022B4 File Offset: 0x000004B4
		public Easing(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x000E0DC4 File Offset: 0x000DEFC4
		public static float Step(float t)
		{
			return (float)((t < 0.5f) ? 0 : 1);
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x000E0DE4 File Offset: 0x000DEFE4
		public static float InBack(float t, float s)
		{
			return t * t * ((s + 1f) * t - s);
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x000E0E08 File Offset: 0x000DF008
		public static float OutBack(float t, float s)
		{
			return 1f - Easing.InBack(1f - t, s);
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x000E0E30 File Offset: 0x000DF030
		public static float InOutBack(float t, float s)
		{
			bool flag = t < 0.5f;
			float num;
			if (flag)
			{
				num = Easing.InBack(t * 2f, s) * 0.5f;
			}
			else
			{
				num = Easing.OutBack((t - 0.5f) * 2f, s) * 0.5f + 0.5f;
			}
			return num;
		}

		// Token: 0x04002225 RID: 8741
		private static readonly IntPtr NativeMethodInfoPtr_Linear_Public_Static_Single_Single_0;

		// Token: 0x04002226 RID: 8742
		private static readonly IntPtr NativeMethodInfoPtr_InSine_Public_Static_Single_Single_0;

		// Token: 0x04002227 RID: 8743
		private static readonly IntPtr NativeMethodInfoPtr_OutSine_Public_Static_Single_Single_0;

		// Token: 0x04002228 RID: 8744
		private static readonly IntPtr NativeMethodInfoPtr_InOutSine_Public_Static_Single_Single_0;

		// Token: 0x04002229 RID: 8745
		private static readonly IntPtr NativeMethodInfoPtr_InQuad_Public_Static_Single_Single_0;

		// Token: 0x0400222A RID: 8746
		private static readonly IntPtr NativeMethodInfoPtr_OutQuad_Public_Static_Single_Single_0;

		// Token: 0x0400222B RID: 8747
		private static readonly IntPtr NativeMethodInfoPtr_InOutQuad_Public_Static_Single_Single_0;

		// Token: 0x0400222C RID: 8748
		private static readonly IntPtr NativeMethodInfoPtr_InCubic_Public_Static_Single_Single_0;

		// Token: 0x0400222D RID: 8749
		private static readonly IntPtr NativeMethodInfoPtr_OutCubic_Public_Static_Single_Single_0;

		// Token: 0x0400222E RID: 8750
		private static readonly IntPtr NativeMethodInfoPtr_InOutCubic_Public_Static_Single_Single_0;

		// Token: 0x0400222F RID: 8751
		private static readonly IntPtr NativeMethodInfoPtr_InPower_Public_Static_Single_Single_Int32_0;

		// Token: 0x04002230 RID: 8752
		private static readonly IntPtr NativeMethodInfoPtr_OutPower_Public_Static_Single_Single_Int32_0;

		// Token: 0x04002231 RID: 8753
		private static readonly IntPtr NativeMethodInfoPtr_InOutPower_Public_Static_Single_Single_Int32_0;

		// Token: 0x04002232 RID: 8754
		private static readonly IntPtr NativeMethodInfoPtr_InBounce_Public_Static_Single_Single_0;

		// Token: 0x04002233 RID: 8755
		private static readonly IntPtr NativeMethodInfoPtr_OutBounce_Public_Static_Single_Single_0;

		// Token: 0x04002234 RID: 8756
		private static readonly IntPtr NativeMethodInfoPtr_InOutBounce_Public_Static_Single_Single_0;

		// Token: 0x04002235 RID: 8757
		private static readonly IntPtr NativeMethodInfoPtr_InElastic_Public_Static_Single_Single_0;

		// Token: 0x04002236 RID: 8758
		private static readonly IntPtr NativeMethodInfoPtr_OutElastic_Public_Static_Single_Single_0;

		// Token: 0x04002237 RID: 8759
		private static readonly IntPtr NativeMethodInfoPtr_InOutElastic_Public_Static_Single_Single_0;

		// Token: 0x04002238 RID: 8760
		private static readonly IntPtr NativeMethodInfoPtr_InBack_Public_Static_Single_Single_0;

		// Token: 0x04002239 RID: 8761
		private static readonly IntPtr NativeMethodInfoPtr_OutBack_Public_Static_Single_Single_0;

		// Token: 0x0400223A RID: 8762
		private static readonly IntPtr NativeMethodInfoPtr_InOutBack_Public_Static_Single_Single_0;

		// Token: 0x0400223B RID: 8763
		private static readonly IntPtr NativeMethodInfoPtr_InCirc_Public_Static_Single_Single_0;

		// Token: 0x0400223C RID: 8764
		private static readonly IntPtr NativeMethodInfoPtr_OutCirc_Public_Static_Single_Single_0;

		// Token: 0x0400223D RID: 8765
		private static readonly IntPtr NativeMethodInfoPtr_InOutCirc_Public_Static_Single_Single_0;
	}
}
