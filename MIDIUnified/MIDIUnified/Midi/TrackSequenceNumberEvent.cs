using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000111 RID: 273
	public class TrackSequenceNumberEvent : MetaEvent
	{
		// Token: 0x06001209 RID: 4617 RVA: 0x00052274 File Offset: 0x00050474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956607, XrefRangeEnd = 956608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackSequenceNumberEvent(BinaryReader br, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackSequenceNumberEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackSequenceNumberEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x000522EC File Offset: 0x000504EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956608, XrefRangeEnd = 956615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackSequenceNumberEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00052344 File Offset: 0x00050544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956615, XrefRangeEnd = 956618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackSequenceNumberEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000523BC File Offset: 0x000505BC
		// Note: this type is marked as 'beforefieldinit'.
		static TrackSequenceNumberEvent()
		{
			Il2CppClassPointerStore<TrackSequenceNumberEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "TrackSequenceNumberEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackSequenceNumberEvent>.NativeClassPtr);
			TrackSequenceNumberEvent.NativeFieldInfoPtr_sequenceNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackSequenceNumberEvent>.NativeClassPtr, "sequenceNumber");
			TrackSequenceNumberEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackSequenceNumberEvent>.NativeClassPtr, 100665223);
			TrackSequenceNumberEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackSequenceNumberEvent>.NativeClassPtr, 100665224);
			TrackSequenceNumberEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackSequenceNumberEvent>.NativeClassPtr, 100665225);
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
		public TrackSequenceNumberEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x0005243C File Offset: 0x0005063C
		// (set) Token: 0x0600120F RID: 4623 RVA: 0x00052464 File Offset: 0x00050664
		public unsafe ushort sequenceNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackSequenceNumberEvent.NativeFieldInfoPtr_sequenceNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackSequenceNumberEvent.NativeFieldInfoPtr_sequenceNumber)) = value;
			}
		}

		// Token: 0x04000E68 RID: 3688
		private static readonly IntPtr NativeFieldInfoPtr_sequenceNumber;

		// Token: 0x04000E69 RID: 3689
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0;

		// Token: 0x04000E6A RID: 3690
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E6B RID: 3691
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
