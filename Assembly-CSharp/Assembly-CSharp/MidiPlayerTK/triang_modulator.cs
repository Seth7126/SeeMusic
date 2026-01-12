using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020002DA RID: 730
	public class triang_modulator : Object
	{
		// Token: 0x06008248 RID: 33352 RVA: 0x002B5E34 File Offset: 0x002B4034
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe triang_modulator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<triang_modulator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(triang_modulator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008249 RID: 33353 RVA: 0x002B5E80 File Offset: 0x002B4080
		// Note: this type is marked as 'beforefieldinit'.
		static triang_modulator()
		{
			Il2CppClassPointerStore<triang_modulator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "triang_modulator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<triang_modulator>.NativeClassPtr);
			triang_modulator.NativeFieldInfoPtr_freq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<triang_modulator>.NativeClassPtr, "freq");
			triang_modulator.NativeFieldInfoPtr_val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<triang_modulator>.NativeClassPtr, "val");
			triang_modulator.NativeFieldInfoPtr_inc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<triang_modulator>.NativeClassPtr, "inc");
			triang_modulator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<triang_modulator>.NativeClassPtr, 100684016);
		}

		// Token: 0x0600824A RID: 33354 RVA: 0x00003C40 File Offset: 0x00001E40
		public triang_modulator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x0600824B RID: 33355 RVA: 0x002B5F00 File Offset: 0x002B4100
		// (set) Token: 0x0600824C RID: 33356 RVA: 0x002B5F28 File Offset: 0x002B4128
		public unsafe float freq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(triang_modulator.NativeFieldInfoPtr_freq);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(triang_modulator.NativeFieldInfoPtr_freq)) = value;
			}
		}

		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x0600824D RID: 33357 RVA: 0x002B5F4C File Offset: 0x002B414C
		// (set) Token: 0x0600824E RID: 33358 RVA: 0x002B5F74 File Offset: 0x002B4174
		public unsafe float val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(triang_modulator.NativeFieldInfoPtr_val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(triang_modulator.NativeFieldInfoPtr_val)) = value;
			}
		}

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x0600824F RID: 33359 RVA: 0x002B5F98 File Offset: 0x002B4198
		// (set) Token: 0x06008250 RID: 33360 RVA: 0x002B5FC0 File Offset: 0x002B41C0
		public unsafe float inc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(triang_modulator.NativeFieldInfoPtr_inc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(triang_modulator.NativeFieldInfoPtr_inc)) = value;
			}
		}

		// Token: 0x040069E9 RID: 27113
		private static readonly IntPtr NativeFieldInfoPtr_freq;

		// Token: 0x040069EA RID: 27114
		private static readonly IntPtr NativeFieldInfoPtr_val;

		// Token: 0x040069EB RID: 27115
		private static readonly IntPtr NativeFieldInfoPtr_inc;

		// Token: 0x040069EC RID: 27116
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
