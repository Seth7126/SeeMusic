using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000109 RID: 265
	public class PatchChangeEvent : MidiEvent
	{
		// Token: 0x060011A2 RID: 4514 RVA: 0x0005010C File Offset: 0x0004E30C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955459, XrefRangeEnd = 955463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPatchName(int patchNumber)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref patchNumber;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchChangeEvent.NativeMethodInfoPtr_GetPatchName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0005015C File Offset: 0x0004E35C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955463, XrefRangeEnd = 955464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PatchChangeEvent(BinaryReader br)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x000501C0 File Offset: 0x0004E3C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955464, XrefRangeEnd = 955465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PatchChangeEvent(long absoluteTime, int channel, int patchNumber)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref patchNumber;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x00050244 File Offset: 0x0004E444
		// (set) Token: 0x060011A6 RID: 4518 RVA: 0x00050294 File Offset: 0x0004E494
		public unsafe int Patch
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchChangeEvent.NativeMethodInfoPtr_get_Patch_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchChangeEvent.NativeMethodInfoPtr_set_Patch_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x000502E8 File Offset: 0x0004E4E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955465, XrefRangeEnd = 956384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PatchChangeEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00050340 File Offset: 0x0004E540
		[CallerCount(0)]
		public unsafe override int GetAsShortMessage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PatchChangeEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0005039C File Offset: 0x0004E59C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PatchChangeEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00050414 File Offset: 0x0004E614
		// Note: this type is marked as 'beforefieldinit'.
		static PatchChangeEvent()
		{
			Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "PatchChangeEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr);
			PatchChangeEvent.NativeFieldInfoPtr_patch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, "patch");
			PatchChangeEvent.NativeFieldInfoPtr_patchNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, "patchNames");
			PatchChangeEvent.NativeMethodInfoPtr_GetPatchName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, 100665167);
			PatchChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, 100665168);
			PatchChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, 100665169);
			PatchChangeEvent.NativeMethodInfoPtr_get_Patch_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, 100665170);
			PatchChangeEvent.NativeMethodInfoPtr_set_Patch_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, 100665171);
			PatchChangeEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, 100665172);
			PatchChangeEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, 100665173);
			PatchChangeEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchChangeEvent>.NativeClassPtr, 100665174);
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0004CB00 File Offset: 0x0004AD00
		public PatchChangeEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x0005050C File Offset: 0x0004E70C
		// (set) Token: 0x060011AD RID: 4525 RVA: 0x00050534 File Offset: 0x0004E734
		public unsafe byte patch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchChangeEvent.NativeFieldInfoPtr_patch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchChangeEvent.NativeFieldInfoPtr_patch)) = value;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x00050558 File Offset: 0x0004E758
		// (set) Token: 0x060011AF RID: 4527 RVA: 0x00050583 File Offset: 0x0004E783
		public unsafe static Il2CppStringArray patchNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PatchChangeEvent.NativeFieldInfoPtr_patchNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PatchChangeEvent.NativeFieldInfoPtr_patchNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E21 RID: 3617
		private static readonly IntPtr NativeFieldInfoPtr_patch;

		// Token: 0x04000E22 RID: 3618
		private static readonly IntPtr NativeFieldInfoPtr_patchNames;

		// Token: 0x04000E23 RID: 3619
		private static readonly IntPtr NativeMethodInfoPtr_GetPatchName_Public_Static_String_Int32_0;

		// Token: 0x04000E24 RID: 3620
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000E25 RID: 3621
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0;

		// Token: 0x04000E26 RID: 3622
		private static readonly IntPtr NativeMethodInfoPtr_get_Patch_Public_get_Int32_0;

		// Token: 0x04000E27 RID: 3623
		private static readonly IntPtr NativeMethodInfoPtr_set_Patch_Public_set_Void_Int32_0;

		// Token: 0x04000E28 RID: 3624
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E29 RID: 3625
		private static readonly IntPtr NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0;

		// Token: 0x04000E2A RID: 3626
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
