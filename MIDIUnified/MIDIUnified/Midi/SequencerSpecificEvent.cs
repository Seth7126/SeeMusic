using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x0200010B RID: 267
	public class SequencerSpecificEvent : MetaEvent
	{
		// Token: 0x060011BB RID: 4539 RVA: 0x0005096C File Offset: 0x0004EB6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956397, XrefRangeEnd = 956400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SequencerSpecificEvent(BinaryReader br, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequencerSpecificEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x000509E4 File Offset: 0x0004EBE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956400, XrefRangeEnd = 956403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SequencerSpecificEvent(Il2CppStructArray<byte> data, long absoluteTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref absoluteTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequencerSpecificEvent.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x00050A5C File Offset: 0x0004EC5C
		// (set) Token: 0x060011BE RID: 4542 RVA: 0x00050AB4 File Offset: 0x0004ECB4
		public unsafe Il2CppStructArray<byte> Data
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequencerSpecificEvent.NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956403, XrefRangeEnd = 956404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequencerSpecificEvent.NativeMethodInfoPtr_set_Data_Public_set_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x00050B10 File Offset: 0x0004ED10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956404, XrefRangeEnd = 956424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SequencerSpecificEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00050B68 File Offset: 0x0004ED68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956424, XrefRangeEnd = 956427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SequencerSpecificEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00050BE0 File Offset: 0x0004EDE0
		// Note: this type is marked as 'beforefieldinit'.
		static SequencerSpecificEvent()
		{
			Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "SequencerSpecificEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr);
			SequencerSpecificEvent.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr, "data");
			SequencerSpecificEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr, 100665183);
			SequencerSpecificEvent.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr, 100665184);
			SequencerSpecificEvent.NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr, 100665185);
			SequencerSpecificEvent.NativeMethodInfoPtr_set_Data_Public_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr, 100665186);
			SequencerSpecificEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr, 100665187);
			SequencerSpecificEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequencerSpecificEvent>.NativeClassPtr, 100665188);
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
		public SequencerSpecificEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x00050C9C File Offset: 0x0004EE9C
		// (set) Token: 0x060011C4 RID: 4548 RVA: 0x00050CD0 File Offset: 0x0004EED0
		public new unsafe Il2CppStructArray<byte> data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequencerSpecificEvent.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequencerSpecificEvent.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E33 RID: 3635
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04000E34 RID: 3636
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0;

		// Token: 0x04000E35 RID: 3637
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int64_0;

		// Token: 0x04000E36 RID: 3638
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000E37 RID: 3639
		private static readonly IntPtr NativeMethodInfoPtr_set_Data_Public_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000E38 RID: 3640
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E39 RID: 3641
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
