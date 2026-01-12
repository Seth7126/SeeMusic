using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Text
{
	// Token: 0x02000351 RID: 849
	[Serializable]
	public class EncoderFallback : Object
	{
		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x000E3974 File Offset: 0x000E1B74
		public unsafe static EncoderFallback ReplacementFallback
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1303198, RefRangeEnd = 1303202, XrefRangeStart = 1303187, XrefRangeEnd = 1303198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderFallback.NativeMethodInfoPtr_get_ReplacementFallback_Public_Static_get_EncoderFallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EncoderFallback>(intPtr3) : null;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060027D1 RID: 10193 RVA: 0x000E39BC File Offset: 0x000E1BBC
		public unsafe static EncoderFallback ExceptionFallback
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1303211, RefRangeEnd = 1303213, XrefRangeStart = 1303202, XrefRangeEnd = 1303211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderFallback.NativeMethodInfoPtr_get_ExceptionFallback_Public_Static_get_EncoderFallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EncoderFallback>(intPtr3) : null;
			}
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x000E3A04 File Offset: 0x000E1C04
		[CallerCount(0)]
		public unsafe virtual EncoderFallbackBuffer CreateFallbackBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EncoderFallback.NativeMethodInfoPtr_CreateFallbackBuffer_Public_Abstract_Virtual_New_EncoderFallbackBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EncoderFallbackBuffer>(intPtr3) : null;
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060027D3 RID: 10195 RVA: 0x000E3A68 File Offset: 0x000E1C68
		public unsafe virtual int MaxCharCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EncoderFallback.NativeMethodInfoPtr_get_MaxCharCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x000E3AC4 File Offset: 0x000E1CC4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncoderFallback()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderFallback.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x000E3B10 File Offset: 0x000E1D10
		// Note: this type is marked as 'beforefieldinit'.
		static EncoderFallback()
		{
			Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Text", "EncoderFallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr);
			EncoderFallback.NativeFieldInfoPtr_s_replacementFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr, "s_replacementFallback");
			EncoderFallback.NativeFieldInfoPtr_s_exceptionFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr, "s_exceptionFallback");
			EncoderFallback.NativeMethodInfoPtr_get_ReplacementFallback_Public_Static_get_EncoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr, 100669045);
			EncoderFallback.NativeMethodInfoPtr_get_ExceptionFallback_Public_Static_get_EncoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr, 100669046);
			EncoderFallback.NativeMethodInfoPtr_CreateFallbackBuffer_Public_Abstract_Virtual_New_EncoderFallbackBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr, 100669047);
			EncoderFallback.NativeMethodInfoPtr_get_MaxCharCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr, 100669048);
			EncoderFallback.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallback>.NativeClassPtr, 100669049);
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x0000215C File Offset: 0x0000035C
		public EncoderFallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060027D7 RID: 10199 RVA: 0x000E3BCC File Offset: 0x000E1DCC
		// (set) Token: 0x060027D8 RID: 10200 RVA: 0x000E3BF7 File Offset: 0x000E1DF7
		public unsafe static EncoderFallback s_replacementFallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncoderFallback.NativeFieldInfoPtr_s_replacementFallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderFallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncoderFallback.NativeFieldInfoPtr_s_replacementFallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060027D9 RID: 10201 RVA: 0x000E3C0C File Offset: 0x000E1E0C
		// (set) Token: 0x060027DA RID: 10202 RVA: 0x000E3C37 File Offset: 0x000E1E37
		public unsafe static EncoderFallback s_exceptionFallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncoderFallback.NativeFieldInfoPtr_s_exceptionFallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderFallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncoderFallback.NativeFieldInfoPtr_s_exceptionFallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400240D RID: 9229
		private static readonly IntPtr NativeFieldInfoPtr_s_replacementFallback;

		// Token: 0x0400240E RID: 9230
		private static readonly IntPtr NativeFieldInfoPtr_s_exceptionFallback;

		// Token: 0x0400240F RID: 9231
		private static readonly IntPtr NativeMethodInfoPtr_get_ReplacementFallback_Public_Static_get_EncoderFallback_0;

		// Token: 0x04002410 RID: 9232
		private static readonly IntPtr NativeMethodInfoPtr_get_ExceptionFallback_Public_Static_get_EncoderFallback_0;

		// Token: 0x04002411 RID: 9233
		private static readonly IntPtr NativeMethodInfoPtr_CreateFallbackBuffer_Public_Abstract_Virtual_New_EncoderFallbackBuffer_0;

		// Token: 0x04002412 RID: 9234
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxCharCount_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04002413 RID: 9235
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
