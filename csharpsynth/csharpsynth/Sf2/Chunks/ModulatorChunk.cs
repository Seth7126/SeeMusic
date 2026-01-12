using System;
using AudioSynthesis.Util.Riff;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x02000031 RID: 49
	public class ModulatorChunk : Chunk
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000A8A8 File Offset: 0x00008AA8
		public unsafe Il2CppReferenceArray<Modulator> Modulators
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModulatorChunk.NativeMethodInfoPtr_get_Modulators_Public_get_Il2CppReferenceArray_1_Modulator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Modulator>>(intPtr3) : null;
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000A900 File Offset: 0x00008B00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1125159, RefRangeEnd = 1125161, XrefRangeStart = 1125133, XrefRangeEnd = 1125159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ModulatorChunk(string id, int size, BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModulatorChunk>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModulatorChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000A990 File Offset: 0x00008B90
		// Note: this type is marked as 'beforefieldinit'.
		static ModulatorChunk()
		{
			Il2CppClassPointerStore<ModulatorChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2.Chunks", "ModulatorChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModulatorChunk>.NativeClassPtr);
			ModulatorChunk.NativeFieldInfoPtr_modulators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModulatorChunk>.NativeClassPtr, "modulators");
			ModulatorChunk.NativeMethodInfoPtr_get_Modulators_Public_get_Il2CppReferenceArray_1_Modulator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModulatorChunk>.NativeClassPtr, 100663465);
			ModulatorChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModulatorChunk>.NativeClassPtr, 100663466);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000353C File Offset: 0x0000173C
		public ModulatorChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000A9FC File Offset: 0x00008BFC
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000AA30 File Offset: 0x00008C30
		public unsafe Il2CppReferenceArray<Modulator> modulators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorChunk.NativeFieldInfoPtr_modulators);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Modulator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorChunk.NativeFieldInfoPtr_modulators), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeFieldInfoPtr_modulators;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_get_Modulators_Public_get_Il2CppReferenceArray_1_Modulator_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0;
	}
}
