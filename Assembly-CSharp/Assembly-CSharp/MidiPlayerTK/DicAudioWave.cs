using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000040 RID: 64
	public class DicAudioWave : Object
	{
		// Token: 0x06000C55 RID: 3157 RVA: 0x0004C0F8 File Offset: 0x0004A2F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 43339, RefRangeEnd = 43341, XrefRangeStart = 43328, XrefRangeEnd = 43339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioWave.NativeMethodInfoPtr_Init_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0004C12C File Offset: 0x0004A32C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 43354, RefRangeEnd = 43355, XrefRangeStart = 43341, XrefRangeEnd = 43354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Add(HiSample smpl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(smpl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioWave.NativeMethodInfoPtr_Add_Public_Static_Void_HiSample_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0004C178 File Offset: 0x0004A378
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 43361, RefRangeEnd = 43362, XrefRangeStart = 43355, XrefRangeEnd = 43361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Exist(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioWave.NativeMethodInfoPtr_Exist_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0004C1D0 File Offset: 0x0004A3D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43362, XrefRangeEnd = 43367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HiSample Get(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioWave.NativeMethodInfoPtr_Get_Public_Static_HiSample_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HiSample>(intPtr3) : null;
			}
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0004C230 File Offset: 0x0004A430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43367, XrefRangeEnd = 43372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HiSample GetWave(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioWave.NativeMethodInfoPtr_GetWave_Public_Static_HiSample_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HiSample>(intPtr3) : null;
			}
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0004C290 File Offset: 0x0004A490
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DicAudioWave()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioWave.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0004C2DC File Offset: 0x0004A4DC
		// Note: this type is marked as 'beforefieldinit'.
		static DicAudioWave()
		{
			Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "DicAudioWave");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr);
			DicAudioWave.NativeFieldInfoPtr_dicWave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr, "dicWave");
			DicAudioWave.NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr, 100665578);
			DicAudioWave.NativeMethodInfoPtr_Add_Public_Static_Void_HiSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr, 100665579);
			DicAudioWave.NativeMethodInfoPtr_Exist_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr, 100665580);
			DicAudioWave.NativeMethodInfoPtr_Get_Public_Static_HiSample_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr, 100665581);
			DicAudioWave.NativeMethodInfoPtr_GetWave_Public_Static_HiSample_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr, 100665582);
			DicAudioWave.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioWave>.NativeClassPtr, 100665583);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00003C40 File Offset: 0x00001E40
		public DicAudioWave(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x0004C398 File Offset: 0x0004A598
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x0004C3C3 File Offset: 0x0004A5C3
		public unsafe static Dictionary<string, HiSample> dicWave
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DicAudioWave.NativeFieldInfoPtr_dicWave, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, HiSample>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DicAudioWave.NativeFieldInfoPtr_dicWave, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeFieldInfoPtr_dicWave;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Void_HiSample_0;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeMethodInfoPtr_Exist_Public_Static_Boolean_String_0;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_HiSample_String_0;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeMethodInfoPtr_GetWave_Public_Static_HiSample_String_0;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
