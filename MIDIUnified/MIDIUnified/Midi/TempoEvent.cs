using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x0200010E RID: 270
	public class TempoEvent : MetaEvent
	{
		// Token: 0x060011E1 RID: 4577 RVA: 0x000514EC File Offset: 0x0004F6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956501, XrefRangeEnd = 956502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TempoEvent(BinaryReader br, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TempoEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00051564 File Offset: 0x0004F764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956502, XrefRangeEnd = 956503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TempoEvent(int microsecondsPerQuarterNote, long absoluteTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microsecondsPerQuarterNote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref absoluteTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TempoEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x000515D4 File Offset: 0x0004F7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956503, XrefRangeEnd = 956512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TempoEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x0005162C File Offset: 0x0004F82C
		public unsafe int MicrosecondsPerQuarterNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TempoEvent.NativeMethodInfoPtr_get_MicrosecondsPerQuarterNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0005167C File Offset: 0x0004F87C
		public unsafe double Tempo
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 230489, RefRangeEnd = 230506, XrefRangeStart = 230489, XrefRangeEnd = 230506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TempoEvent.NativeMethodInfoPtr_get_Tempo_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x000516CC File Offset: 0x0004F8CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956512, XrefRangeEnd = 956515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Export(ref long absoluteTime, BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TempoEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00051744 File Offset: 0x0004F944
		// Note: this type is marked as 'beforefieldinit'.
		static TempoEvent()
		{
			Il2CppClassPointerStore<TempoEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "TempoEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr);
			TempoEvent.NativeFieldInfoPtr_microsecondsPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr, "microsecondsPerQuarterNote");
			TempoEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr, 100665201);
			TempoEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr, 100665202);
			TempoEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr, 100665203);
			TempoEvent.NativeMethodInfoPtr_get_MicrosecondsPerQuarterNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr, 100665204);
			TempoEvent.NativeMethodInfoPtr_get_Tempo_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr, 100665205);
			TempoEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TempoEvent>.NativeClassPtr, 100665206);
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
		public TempoEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x00051800 File Offset: 0x0004FA00
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x00051828 File Offset: 0x0004FA28
		public unsafe int microsecondsPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TempoEvent.NativeFieldInfoPtr_microsecondsPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TempoEvent.NativeFieldInfoPtr_microsecondsPerQuarterNote)) = value;
			}
		}

		// Token: 0x04000E4C RID: 3660
		private static readonly IntPtr NativeFieldInfoPtr_microsecondsPerQuarterNote;

		// Token: 0x04000E4D RID: 3661
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0;

		// Token: 0x04000E4E RID: 3662
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0;

		// Token: 0x04000E4F RID: 3663
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E50 RID: 3664
		private static readonly IntPtr NativeMethodInfoPtr_get_MicrosecondsPerQuarterNote_Public_get_Int32_0;

		// Token: 0x04000E51 RID: 3665
		private static readonly IntPtr NativeMethodInfoPtr_get_Tempo_Public_get_Double_0;

		// Token: 0x04000E52 RID: 3666
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
