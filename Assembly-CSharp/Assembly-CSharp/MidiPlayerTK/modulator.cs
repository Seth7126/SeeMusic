using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x0200037E RID: 894
	public class modulator : Object
	{
		// Token: 0x06009D30 RID: 40240 RVA: 0x0033F4CC File Offset: 0x0033D6CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 354292, RefRangeEnd = 354293, XrefRangeStart = 354280, XrefRangeEnd = 354292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe modulator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<modulator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(modulator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009D31 RID: 40241 RVA: 0x0033F518 File Offset: 0x0033D718
		// Note: this type is marked as 'beforefieldinit'.
		static modulator()
		{
			Il2CppClassPointerStore<modulator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "modulator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<modulator>.NativeClassPtr);
			modulator.NativeFieldInfoPtr_line_out = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<modulator>.NativeClassPtr, "line_out");
			modulator.NativeFieldInfoPtr_sinus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<modulator>.NativeClassPtr, "sinus");
			modulator.NativeFieldInfoPtr_triang = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<modulator>.NativeClassPtr, "triang");
			modulator.NativeFieldInfoPtr_frac_pos_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<modulator>.NativeClassPtr, "frac_pos_mod");
			modulator.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<modulator>.NativeClassPtr, "buffer");
			modulator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<modulator>.NativeClassPtr, 100687801);
		}

		// Token: 0x06009D32 RID: 40242 RVA: 0x00003C40 File Offset: 0x00001E40
		public modulator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001F31 RID: 7985
		// (get) Token: 0x06009D33 RID: 40243 RVA: 0x0033F5C0 File Offset: 0x0033D7C0
		// (set) Token: 0x06009D34 RID: 40244 RVA: 0x0033F5E8 File Offset: 0x0033D7E8
		public unsafe int line_out
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_line_out);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_line_out)) = value;
			}
		}

		// Token: 0x17001F32 RID: 7986
		// (get) Token: 0x06009D35 RID: 40245 RVA: 0x0033F60C File Offset: 0x0033D80C
		// (set) Token: 0x06009D36 RID: 40246 RVA: 0x0033F640 File Offset: 0x0033D840
		public unsafe sinus_modulator sinus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_sinus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<sinus_modulator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_sinus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F33 RID: 7987
		// (get) Token: 0x06009D37 RID: 40247 RVA: 0x0033F668 File Offset: 0x0033D868
		// (set) Token: 0x06009D38 RID: 40248 RVA: 0x0033F69C File Offset: 0x0033D89C
		public unsafe triang_modulator triang
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_triang);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<triang_modulator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_triang), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F34 RID: 7988
		// (get) Token: 0x06009D39 RID: 40249 RVA: 0x0033F6C4 File Offset: 0x0033D8C4
		// (set) Token: 0x06009D3A RID: 40250 RVA: 0x0033F6EC File Offset: 0x0033D8EC
		public unsafe float frac_pos_mod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_frac_pos_mod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_frac_pos_mod)) = value;
			}
		}

		// Token: 0x17001F35 RID: 7989
		// (get) Token: 0x06009D3B RID: 40251 RVA: 0x0033F710 File Offset: 0x0033D910
		// (set) Token: 0x06009D3C RID: 40252 RVA: 0x0033F738 File Offset: 0x0033D938
		public unsafe float buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_buffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(modulator.NativeFieldInfoPtr_buffer)) = value;
			}
		}

		// Token: 0x04007EC2 RID: 32450
		private static readonly IntPtr NativeFieldInfoPtr_line_out;

		// Token: 0x04007EC3 RID: 32451
		private static readonly IntPtr NativeFieldInfoPtr_sinus;

		// Token: 0x04007EC4 RID: 32452
		private static readonly IntPtr NativeFieldInfoPtr_triang;

		// Token: 0x04007EC5 RID: 32453
		private static readonly IntPtr NativeFieldInfoPtr_frac_pos_mod;

		// Token: 0x04007EC6 RID: 32454
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x04007EC7 RID: 32455
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
