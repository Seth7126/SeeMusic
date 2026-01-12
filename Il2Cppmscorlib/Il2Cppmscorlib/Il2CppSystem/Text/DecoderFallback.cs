using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Text
{
	// Token: 0x02000346 RID: 838
	[Serializable]
	public class DecoderFallback : Object
	{
		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06002735 RID: 10037 RVA: 0x000E0224 File Offset: 0x000DE424
		public unsafe static DecoderFallback ReplacementFallback
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1302742, RefRangeEnd = 1302747, XrefRangeStart = 1302731, XrefRangeEnd = 1302742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoderFallback.NativeMethodInfoPtr_get_ReplacementFallback_Public_Static_get_DecoderFallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecoderFallback>(intPtr3) : null;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x000E026C File Offset: 0x000DE46C
		public unsafe static DecoderFallback ExceptionFallback
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1302756, RefRangeEnd = 1302758, XrefRangeStart = 1302747, XrefRangeEnd = 1302756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoderFallback.NativeMethodInfoPtr_get_ExceptionFallback_Public_Static_get_DecoderFallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecoderFallback>(intPtr3) : null;
			}
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x000E02B4 File Offset: 0x000DE4B4
		[CallerCount(0)]
		public unsafe virtual DecoderFallbackBuffer CreateFallbackBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecoderFallback.NativeMethodInfoPtr_CreateFallbackBuffer_Public_Abstract_Virtual_New_DecoderFallbackBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecoderFallbackBuffer>(intPtr3) : null;
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06002738 RID: 10040 RVA: 0x000E0318 File Offset: 0x000DE518
		public unsafe virtual int MaxCharCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecoderFallback.NativeMethodInfoPtr_get_MaxCharCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x000E0374 File Offset: 0x000DE574
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecoderFallback()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoderFallback.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x000E03C0 File Offset: 0x000DE5C0
		// Note: this type is marked as 'beforefieldinit'.
		static DecoderFallback()
		{
			Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Text", "DecoderFallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr);
			DecoderFallback.NativeFieldInfoPtr_s_replacementFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr, "s_replacementFallback");
			DecoderFallback.NativeFieldInfoPtr_s_exceptionFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr, "s_exceptionFallback");
			DecoderFallback.NativeMethodInfoPtr_get_ReplacementFallback_Public_Static_get_DecoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr, 100668962);
			DecoderFallback.NativeMethodInfoPtr_get_ExceptionFallback_Public_Static_get_DecoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr, 100668963);
			DecoderFallback.NativeMethodInfoPtr_CreateFallbackBuffer_Public_Abstract_Virtual_New_DecoderFallbackBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr, 100668964);
			DecoderFallback.NativeMethodInfoPtr_get_MaxCharCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr, 100668965);
			DecoderFallback.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoderFallback>.NativeClassPtr, 100668966);
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x0000215C File Offset: 0x0000035C
		public DecoderFallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x000E047C File Offset: 0x000DE67C
		// (set) Token: 0x0600273D RID: 10045 RVA: 0x000E04A7 File Offset: 0x000DE6A7
		public unsafe static DecoderFallback s_replacementFallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecoderFallback.NativeFieldInfoPtr_s_replacementFallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoderFallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecoderFallback.NativeFieldInfoPtr_s_replacementFallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x000E04BC File Offset: 0x000DE6BC
		// (set) Token: 0x0600273F RID: 10047 RVA: 0x000E04E7 File Offset: 0x000DE6E7
		public unsafe static DecoderFallback s_exceptionFallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecoderFallback.NativeFieldInfoPtr_s_exceptionFallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoderFallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecoderFallback.NativeFieldInfoPtr_s_exceptionFallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040023A1 RID: 9121
		private static readonly IntPtr NativeFieldInfoPtr_s_replacementFallback;

		// Token: 0x040023A2 RID: 9122
		private static readonly IntPtr NativeFieldInfoPtr_s_exceptionFallback;

		// Token: 0x040023A3 RID: 9123
		private static readonly IntPtr NativeMethodInfoPtr_get_ReplacementFallback_Public_Static_get_DecoderFallback_0;

		// Token: 0x040023A4 RID: 9124
		private static readonly IntPtr NativeMethodInfoPtr_get_ExceptionFallback_Public_Static_get_DecoderFallback_0;

		// Token: 0x040023A5 RID: 9125
		private static readonly IntPtr NativeMethodInfoPtr_CreateFallbackBuffer_Public_Abstract_Virtual_New_DecoderFallbackBuffer_0;

		// Token: 0x040023A6 RID: 9126
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxCharCount_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x040023A7 RID: 9127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
