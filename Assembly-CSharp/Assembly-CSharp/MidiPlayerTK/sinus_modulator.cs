using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x02000290 RID: 656
	public class sinus_modulator : Object
	{
		// Token: 0x0600769A RID: 30362 RVA: 0x00275AEC File Offset: 0x00273CEC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe sinus_modulator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<sinus_modulator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(sinus_modulator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600769B RID: 30363 RVA: 0x00275B38 File Offset: 0x00273D38
		// Note: this type is marked as 'beforefieldinit'.
		static sinus_modulator()
		{
			Il2CppClassPointerStore<sinus_modulator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "sinus_modulator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<sinus_modulator>.NativeClassPtr);
			sinus_modulator.NativeFieldInfoPtr_a1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<sinus_modulator>.NativeClassPtr, "a1");
			sinus_modulator.NativeFieldInfoPtr_buffer1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<sinus_modulator>.NativeClassPtr, "buffer1");
			sinus_modulator.NativeFieldInfoPtr_buffer2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<sinus_modulator>.NativeClassPtr, "buffer2");
			sinus_modulator.NativeFieldInfoPtr_reset_buffer2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<sinus_modulator>.NativeClassPtr, "reset_buffer2");
			sinus_modulator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<sinus_modulator>.NativeClassPtr, 100681947);
		}

		// Token: 0x0600769C RID: 30364 RVA: 0x00003C40 File Offset: 0x00001E40
		public sinus_modulator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700178A RID: 6026
		// (get) Token: 0x0600769D RID: 30365 RVA: 0x00275BCC File Offset: 0x00273DCC
		// (set) Token: 0x0600769E RID: 30366 RVA: 0x00275BF4 File Offset: 0x00273DF4
		public unsafe float a1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(sinus_modulator.NativeFieldInfoPtr_a1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(sinus_modulator.NativeFieldInfoPtr_a1)) = value;
			}
		}

		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x0600769F RID: 30367 RVA: 0x00275C18 File Offset: 0x00273E18
		// (set) Token: 0x060076A0 RID: 30368 RVA: 0x00275C40 File Offset: 0x00273E40
		public unsafe float buffer1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(sinus_modulator.NativeFieldInfoPtr_buffer1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(sinus_modulator.NativeFieldInfoPtr_buffer1)) = value;
			}
		}

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x060076A1 RID: 30369 RVA: 0x00275C64 File Offset: 0x00273E64
		// (set) Token: 0x060076A2 RID: 30370 RVA: 0x00275C8C File Offset: 0x00273E8C
		public unsafe float buffer2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(sinus_modulator.NativeFieldInfoPtr_buffer2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(sinus_modulator.NativeFieldInfoPtr_buffer2)) = value;
			}
		}

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x060076A3 RID: 30371 RVA: 0x00275CB0 File Offset: 0x00273EB0
		// (set) Token: 0x060076A4 RID: 30372 RVA: 0x00275CD8 File Offset: 0x00273ED8
		public unsafe float reset_buffer2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(sinus_modulator.NativeFieldInfoPtr_reset_buffer2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(sinus_modulator.NativeFieldInfoPtr_reset_buffer2)) = value;
			}
		}

		// Token: 0x04005FC5 RID: 24517
		private static readonly IntPtr NativeFieldInfoPtr_a1;

		// Token: 0x04005FC6 RID: 24518
		private static readonly IntPtr NativeFieldInfoPtr_buffer1;

		// Token: 0x04005FC7 RID: 24519
		private static readonly IntPtr NativeFieldInfoPtr_buffer2;

		// Token: 0x04005FC8 RID: 24520
		private static readonly IntPtr NativeFieldInfoPtr_reset_buffer2;

		// Token: 0x04005FC9 RID: 24521
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
