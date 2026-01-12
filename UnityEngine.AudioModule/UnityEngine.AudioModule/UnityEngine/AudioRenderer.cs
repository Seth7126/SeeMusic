using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using UnityEngine.Audio;

namespace UnityEngine
{
	// Token: 0x0200006F RID: 111
	public class AudioRenderer : Object
	{
		// Token: 0x060001CE RID: 462 RVA: 0x00006834 File Offset: 0x00004A34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171991, RefRangeEnd = 1171992, XrefRangeStart = 1171989, XrefRangeEnd = 1171991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Start()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioRenderer.NativeMethodInfoPtr_Start_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00006878 File Offset: 0x00004A78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171994, RefRangeEnd = 1171995, XrefRangeStart = 1171992, XrefRangeEnd = 1171994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Stop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioRenderer.NativeMethodInfoPtr_Stop_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000068BC File Offset: 0x00004ABC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1171997, RefRangeEnd = 1171999, XrefRangeStart = 1171995, XrefRangeEnd = 1171997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSampleCountForCaptureFrame()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioRenderer.NativeMethodInfoPtr_GetSampleCountForCaptureFrame_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00006900 File Offset: 0x00004B00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172004, RefRangeEnd = 1172006, XrefRangeStart = 1171999, XrefRangeEnd = 1172004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Render(NativeArray<float> buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioRenderer.NativeMethodInfoPtr_Render_Public_Static_Boolean_NativeArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00006958 File Offset: 0x00004B58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171991, RefRangeEnd = 1171992, XrefRangeStart = 1171991, XrefRangeEnd = 1171992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_AudioRenderer_Start()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioRenderer.NativeMethodInfoPtr_Internal_AudioRenderer_Start_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000699C File Offset: 0x00004B9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171994, RefRangeEnd = 1171995, XrefRangeStart = 1171994, XrefRangeEnd = 1171995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_AudioRenderer_Stop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioRenderer.NativeMethodInfoPtr_Internal_AudioRenderer_Stop_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000069E0 File Offset: 0x00004BE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1171997, RefRangeEnd = 1171999, XrefRangeStart = 1171997, XrefRangeEnd = 1171999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_AudioRenderer_GetSampleCountForCaptureFrame()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioRenderer.NativeMethodInfoPtr_Internal_AudioRenderer_GetSampleCountForCaptureFrame_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00006A24 File Offset: 0x00004C24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172006, XrefRangeEnd = 1172008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_AudioRenderer_Render(void* ptr, int length)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioRenderer.NativeMethodInfoPtr_Internal_AudioRenderer_Render_Internal_Static_Boolean_ptr_Void_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00006A90 File Offset: 0x00004C90
		// Note: this type is marked as 'beforefieldinit'.
		static AudioRenderer()
		{
			Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr);
			AudioRenderer.NativeMethodInfoPtr_Start_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr, 100663412);
			AudioRenderer.NativeMethodInfoPtr_Stop_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr, 100663413);
			AudioRenderer.NativeMethodInfoPtr_GetSampleCountForCaptureFrame_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr, 100663414);
			AudioRenderer.NativeMethodInfoPtr_Render_Public_Static_Boolean_NativeArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr, 100663415);
			AudioRenderer.NativeMethodInfoPtr_Internal_AudioRenderer_Start_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr, 100663416);
			AudioRenderer.NativeMethodInfoPtr_Internal_AudioRenderer_Stop_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr, 100663417);
			AudioRenderer.NativeMethodInfoPtr_Internal_AudioRenderer_GetSampleCountForCaptureFrame_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr, 100663418);
			AudioRenderer.NativeMethodInfoPtr_Internal_AudioRenderer_Render_Internal_Static_Boolean_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioRenderer>.NativeClassPtr, 100663419);
			AudioRenderer.Internal_AudioRenderer_AddMixerGroupSinkDelegateField = IL2CPP.ResolveICall<AudioRenderer.Internal_AudioRenderer_AddMixerGroupSinkDelegate>("UnityEngine.AudioRenderer::Internal_AudioRenderer_AddMixerGroupSink");
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000027B8 File Offset: 0x000009B8
		public AudioRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00006B6F File Offset: 0x00004D6F
		public static bool AddMixerGroupSink(AudioMixerGroup mixerGroup, NativeArray<float> buffer, bool excludeFromMix)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00006B7C File Offset: 0x00004D7C
		public unsafe static bool Internal_AudioRenderer_AddMixerGroupSink(AudioMixerGroup mixerGroup, void* ptr, int length, bool excludeFromMix)
		{
			return AudioRenderer.Internal_AudioRenderer_AddMixerGroupSinkDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mixerGroup), IL2CPP.Il2CppObjectBaseToPtr(ptr), length, excludeFromMix);
		}

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Boolean_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Boolean_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_GetSampleCountForCaptureFrame_Public_Static_Int32_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_Render_Public_Static_Boolean_NativeArray_1_Single_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_Internal_AudioRenderer_Start_Internal_Static_Boolean_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_Internal_AudioRenderer_Stop_Internal_Static_Boolean_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_Internal_AudioRenderer_GetSampleCountForCaptureFrame_Internal_Static_Int32_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_Internal_AudioRenderer_Render_Internal_Static_Boolean_ptr_Void_Int32_0;

		// Token: 0x0400011B RID: 283
		private static readonly AudioRenderer.Internal_AudioRenderer_AddMixerGroupSinkDelegate Internal_AudioRenderer_AddMixerGroupSinkDelegateField;

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x060001DB RID: 475
		private delegate bool Internal_AudioRenderer_AddMixerGroupSinkDelegate(IntPtr mixerGroup, IntPtr ptr, int length, bool excludeFromMix);
	}
}
