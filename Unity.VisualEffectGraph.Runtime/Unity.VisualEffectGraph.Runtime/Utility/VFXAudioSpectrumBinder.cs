using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000020 RID: 32
	public class VFXAudioSpectrumBinder : VFXBinderBase
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000A2F4 File Offset: 0x000084F4
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000A340 File Offset: 0x00008540
		public unsafe string CountProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXAudioSpectrumBinder.NativeMethodInfoPtr_get_CountProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138455, XrefRangeEnd = 1138457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXAudioSpectrumBinder.NativeMethodInfoPtr_set_CountProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000A39C File Offset: 0x0000859C
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000A3E8 File Offset: 0x000085E8
		public unsafe string TextureProperty
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 591646, RefRangeEnd = 591651, XrefRangeStart = 591646, XrefRangeEnd = 591651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXAudioSpectrumBinder.NativeMethodInfoPtr_get_TextureProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138457, XrefRangeEnd = 1138459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXAudioSpectrumBinder.NativeMethodInfoPtr_set_TextureProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000A444 File Offset: 0x00008644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138459, XrefRangeEnd = 1138466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXAudioSpectrumBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000A4B8 File Offset: 0x000086B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1138501, RefRangeEnd = 1138502, XrefRangeStart = 1138466, XrefRangeEnd = 1138501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXAudioSpectrumBinder.NativeMethodInfoPtr_UpdateTexture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000A4FC File Offset: 0x000086FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138502, XrefRangeEnd = 1138506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXAudioSpectrumBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000A560 File Offset: 0x00008760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138506, XrefRangeEnd = 1138513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXAudioSpectrumBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000A5B8 File Offset: 0x000087B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138513, XrefRangeEnd = 1138522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXAudioSpectrumBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXAudioSpectrumBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000A604 File Offset: 0x00008804
		// Note: this type is marked as 'beforefieldinit'.
		static VFXAudioSpectrumBinder()
		{
			Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXAudioSpectrumBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr);
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_CountProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "m_CountProperty");
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_TextureProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "m_TextureProperty");
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_FFTWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "FFTWindow");
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_Samples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "Samples");
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "Mode");
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_AudioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "AudioSource");
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_Texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "m_Texture");
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_AudioCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "m_AudioCache");
			VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_ColorCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, "m_ColorCache");
			VFXAudioSpectrumBinder.NativeMethodInfoPtr_get_CountProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663441);
			VFXAudioSpectrumBinder.NativeMethodInfoPtr_set_CountProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663442);
			VFXAudioSpectrumBinder.NativeMethodInfoPtr_get_TextureProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663443);
			VFXAudioSpectrumBinder.NativeMethodInfoPtr_set_TextureProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663444);
			VFXAudioSpectrumBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663445);
			VFXAudioSpectrumBinder.NativeMethodInfoPtr_UpdateTexture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663446);
			VFXAudioSpectrumBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663447);
			VFXAudioSpectrumBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663448);
			VFXAudioSpectrumBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXAudioSpectrumBinder>.NativeClassPtr, 100663449);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXAudioSpectrumBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000A7A8 File Offset: 0x000089A8
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000A7DC File Offset: 0x000089DC
		public unsafe ExposedProperty m_CountProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_CountProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_CountProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000A804 File Offset: 0x00008A04
		// (set) Token: 0x0600022D RID: 557 RVA: 0x0000A838 File Offset: 0x00008A38
		public unsafe ExposedProperty m_TextureProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_TextureProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_TextureProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000A860 File Offset: 0x00008A60
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000A888 File Offset: 0x00008A88
		public unsafe FFTWindow FFTWindow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_FFTWindow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_FFTWindow)) = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000A8AC File Offset: 0x00008AAC
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000A8D4 File Offset: 0x00008AD4
		public unsafe uint Samples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_Samples);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_Samples)) = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000A8F8 File Offset: 0x00008AF8
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000A920 File Offset: 0x00008B20
		public unsafe VFXAudioSpectrumBinder.AudioSourceMode Mode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_Mode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_Mode)) = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000A944 File Offset: 0x00008B44
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0000A978 File Offset: 0x00008B78
		public unsafe AudioSource AudioSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_AudioSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_AudioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000A9A0 File Offset: 0x00008BA0
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000A9D4 File Offset: 0x00008BD4
		public unsafe Texture2D m_Texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_Texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_Texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000A9FC File Offset: 0x00008BFC
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000AA30 File Offset: 0x00008C30
		public unsafe Il2CppStructArray<float> m_AudioCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_AudioCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_AudioCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000AA58 File Offset: 0x00008C58
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000AA8C File Offset: 0x00008C8C
		public unsafe Il2CppStructArray<Color> m_ColorCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_ColorCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXAudioSpectrumBinder.NativeFieldInfoPtr_m_ColorCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeFieldInfoPtr_m_CountProperty;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeFieldInfoPtr_m_TextureProperty;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeFieldInfoPtr_FFTWindow;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeFieldInfoPtr_Samples;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_Mode;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr_AudioSource;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeFieldInfoPtr_m_Texture;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeFieldInfoPtr_m_AudioCache;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorCache;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_get_CountProperty_Public_get_String_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_set_CountProperty_Public_set_Void_String_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_get_TextureProperty_Public_get_String_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_set_TextureProperty_Public_set_Void_String_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Private_Void_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000021 RID: 33
		public enum AudioSourceMode
		{
			// Token: 0x0400016E RID: 366
			AudioSource,
			// Token: 0x0400016F RID: 367
			AudioListener
		}
	}
}
